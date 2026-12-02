using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace TadavomFastfoodFront.pages
{
    public partial class shoppingcart : Page
    {
        private const string CartSessionKey = "Cart";
        private const string PendingDeliveryMethodKey = "PendingDeliveryMethod";
        private const string PendingAddressKey = "PendingAddress";
        private const string PendingDeliveryTimeKey = "PendingDeliveryTime";
        private const string PendingPaymentMethodKey = "PendingPaymentMethod";
        private const string PendingCouponCodeKey = "PendingCouponCode";
        private const string PendingCheckoutRequestedKey = "PendingCheckoutRequested";
        private const decimal TaxRate = 0.09m;

        public int CartCount
        {
            get { return GetCartTotalCount(); }
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                RestorePendingCheckoutData();
                BindCart();

                bool pendingCheckout =
                    Session[PendingCheckoutRequestedKey] is bool &&
                    (bool)Session[PendingCheckoutRequestedKey];

                int currentUserId;
                if (pendingCheckout &&
                    TryGetCurrentUserId(out currentUserId) &&
                    UserExists(currentUserId))
                {
                    Session.Remove(PendingCheckoutRequestedKey);
                    btnCheckout_Click(btnCheckout, EventArgs.Empty);
                }
            }
        }

        protected void rptCartItems_ItemCommand(object source, RepeaterCommandEventArgs e)
        {
            int productId;
            if (!int.TryParse(Convert.ToString(e.CommandArgument), out productId) || productId <= 0)
            {
                ShowError("شناسه محصول معتبر نیست.");
                return;
            }

            try
            {
                Dictionary<int, int> cart = GetOrCreateCart();

                switch (e.CommandName)
                {
                    case "Increase":
                        if (!ProductExists(productId))
                        {
                            ShowError("محصول موردنظر در دیتابیس پیدا نشد.");
                            return;
                        }

                        cart[productId] = cart.ContainsKey(productId)
                            ? cart[productId] + 1
                            : 1;
                        break;

                    case "Decrease":
                        if (cart.ContainsKey(productId))
                        {
                            cart[productId] -= 1;

                            if (cart[productId] <= 0)
                            {
                                cart.Remove(productId);
                            }
                        }
                        break;

                    case "Remove":
                        cart.Remove(productId);
                        break;

                    default:
                        return;
                }

                Session[CartSessionKey] = cart;
                BindCart();
            }
            catch (Exception ex)
            {
                ShowError("خطا در تغییر سبد خرید: " + ex.Message);
            }
        }

        protected void SuggestedItem_Command(object sender, CommandEventArgs e)
        {
            int productId;
            if (!int.TryParse(Convert.ToString(e.CommandArgument), out productId) || productId <= 0)
            {
                ShowError("شناسه محصول پیشنهادی معتبر نیست.");
                return;
            }

            try
            {
                if (!ProductExists(productId))
                {
                    ShowError("محصول پیشنهادی در دیتابیس وجود ندارد.");
                    return;
                }

                Dictionary<int, int> cart = GetOrCreateCart();

                cart[productId] = cart.ContainsKey(productId)
                    ? cart[productId] + 1
                    : 1;

                Session[CartSessionKey] = cart;
                BindCart();
            }
            catch (Exception ex)
            {
                ShowError("خطا در افزودن محصول پیشنهادی: " + ex.Message);
            }
        }

        protected void btnCheckout_Click(object sender, EventArgs e)
        {
            HideMessages();

            Dictionary<int, int> cart = GetOrCreateCart()
                .Where(item => item.Key > 0 && item.Value > 0)
                .ToDictionary(item => item.Key, item => item.Value);

            if (cart.Count == 0)
            {
                ShowError("سبد خرید خالی است و سفارشی برای ثبت وجود ندارد.");
                BindCart();
                return;
            }

            int userId;
            if (!TryGetCurrentUserId(out userId) || !UserExists(userId))
            {
                ClearLoginSession();
                SavePendingCheckoutData();
                Session[PendingCheckoutRequestedKey] = true;
                RedirectToLoginForCheckout();
                return;
            }

            string deliveryMethod = ddlDeliveryMethod.SelectedValue.Trim();
            string address = txtAddress.Text.Trim();
            string paymentMethod = ddlPaymentMethod.SelectedValue.Trim();
            string couponCode = txtCouponCode.Text.Trim();

            if (string.IsNullOrWhiteSpace(deliveryMethod))
            {
                ShowError("روش تحویل را انتخاب کنید.");
                return;
            }

            if (deliveryMethod == "ارسال به آدرس" && string.IsNullOrWhiteSpace(address))
            {
                ShowError("برای ارسال سفارش، واردکردن آدرس الزامی است.");
                return;
            }

            if (deliveryMethod == "تحویل حضوری" && string.IsNullOrWhiteSpace(address))
            {
                address = "تحویل حضوری از رستوران";
            }

            if (string.IsNullOrWhiteSpace(paymentMethod))
            {
                ShowError("روش پرداخت را انتخاب کنید.");
                return;
            }

            int deliveryMinutes;
            if (!int.TryParse(ddlDeliveryTime.SelectedValue, out deliveryMinutes) ||
                deliveryMinutes < 15 ||
                deliveryMinutes > 240)
            {
                deliveryMinutes = 60;
            }

            DateTime deliveryTime = DateTime.Now.AddMinutes(deliveryMinutes);

            try
            {
                int orderId = SaveOrder(
                    userId,
                    deliveryMethod,
                    address,
                    deliveryTime,
                    couponCode,
                    paymentMethod,
                    cart);

                Session.Remove(CartSessionKey);
                ClearPendingCheckoutData();

                txtAddress.Text = string.Empty;
                txtCouponCode.Text = string.Empty;

                ShowSuccess(
                    "سفارش با موفقیت ثبت شد. شماره سفارش: " +
                    orderId.ToString(CultureInfo.GetCultureInfo("fa-IR")));

                BindCart();
            }
            catch (SqlException ex)
            {
                ShowError("خطای دیتابیس هنگام ثبت سفارش: " + ex.Message);
            }
            catch (Exception ex)
            {
                ShowError("ثبت سفارش انجام نشد: " + ex.Message);
            }
        }

        private int SaveOrder(
            int userId,
            string deliveryMethod,
            string address,
            DateTime deliveryTime,
            string couponCode,
            string paymentMethod,
            Dictionary<int, int> cart)
        {
            using (SqlConnection connection = new SqlConnection(GetConnectionString()))
            {
                connection.Open();

                using (SqlTransaction transaction =
                    connection.BeginTransaction(IsolationLevel.ReadCommitted))
                {
                    try
                    {
                        DataTable products = LoadProductsForCheckout(
                            connection,
                            transaction,
                            cart.Keys.ToList());

                        HashSet<int> foundProductIds = new HashSet<int>(
                            products.AsEnumerable()
                                .Select(row => row.Field<int>("ProductID")));

                        List<int> missingProductIds = cart.Keys
                            .Where(productId => !foundProductIds.Contains(productId))
                            .ToList();

                        if (missingProductIds.Count > 0)
                        {
                            throw new InvalidOperationException(
                                "یک یا چند محصول سبد خرید دیگر در دیتابیس وجود ندارند.");
                        }

                        decimal subtotal = 0m;

                        foreach (DataRow row in products.Rows)
                        {
                            int productId = Convert.ToInt32(row["ProductID"]);
                            decimal price = Convert.ToDecimal(row["Price"]);
                            subtotal += price * cart[productId];
                        }

                        decimal tax = Math.Round(
                            subtotal * TaxRate,
                            0,
                            MidpointRounding.AwayFromZero);

                        decimal totalPrice = subtotal + tax;

                        const string insertOrderQuery = @"
                            INSERT INTO dbo.Orders
                            (
                                UserID,
                                DeliveryMethod,
                                Address,
                                DeliveryTime,
                                CouponCode,
                                PaymentMethod,
                                TotalPrice,
                                IsPaid,
                                OrderDate
                            )
                            OUTPUT INSERTED.OrderID
                            VALUES
                            (
                                @UserID,
                                @DeliveryMethod,
                                @Address,
                                @DeliveryTime,
                                @CouponCode,
                                @PaymentMethod,
                                @TotalPrice,
                                @IsPaid,
                                GETDATE()
                            );";

                        int orderId;

                        using (SqlCommand orderCommand =
                            new SqlCommand(insertOrderQuery, connection, transaction))
                        {
                            orderCommand.Parameters.Add(
                                "@UserID",
                                SqlDbType.Int).Value = userId;

                            orderCommand.Parameters.Add(
                                "@DeliveryMethod",
                                SqlDbType.NVarChar,
                                50).Value = deliveryMethod;

                            orderCommand.Parameters.Add(
                                "@Address",
                                SqlDbType.NVarChar,
                                500).Value = address;

                            orderCommand.Parameters.Add(
                                "@DeliveryTime",
                                SqlDbType.DateTime).Value = deliveryTime;

                            // رشته خالی به‌جای NULL ذخیره می‌شود تا اگر ستون CouponCode
                            // در دیتابیس NOT NULL باشد نیز ثبت سفارش خطا ندهد.
                            orderCommand.Parameters.Add(
                                "@CouponCode",
                                SqlDbType.NVarChar,
                                50).Value = couponCode ?? string.Empty;

                            orderCommand.Parameters.Add(
                                "@PaymentMethod",
                                SqlDbType.NVarChar,
                                50).Value = paymentMethod;

                            SqlParameter totalPriceParameter =
                                orderCommand.Parameters.Add(
                                    "@TotalPrice",
                                    SqlDbType.Decimal);

                            totalPriceParameter.Precision = 18;
                            totalPriceParameter.Scale = 2;
                            totalPriceParameter.Value = totalPrice;

                            // چون در این پروژه درگاه بانکی متصل نیست،
                            // سفارش هنگام ثبت اولیه پرداخت‌نشده محسوب می‌شود.
                            orderCommand.Parameters.Add(
                                "@IsPaid",
                                SqlDbType.Bit).Value = false;

                            object result = orderCommand.ExecuteScalar();

                            if (result == null || result == DBNull.Value)
                            {
                                throw new InvalidOperationException(
                                    "OrderID سفارش جدید از دیتابیس دریافت نشد.");
                            }

                            orderId = Convert.ToInt32(result);
                        }

                        const string insertOrderItemQuery = @"
                            INSERT INTO dbo.OrderItems
                            (
                                OrderID,
                                ProductID,
                                Quantity
                            )
                            VALUES
                            (
                                @OrderID,
                                @ProductID,
                                @Quantity
                            );";

                        using (SqlCommand itemCommand =
                            new SqlCommand(insertOrderItemQuery, connection, transaction))
                        {
                            itemCommand.Parameters.Add(
                                "@OrderID",
                                SqlDbType.Int);

                            itemCommand.Parameters.Add(
                                "@ProductID",
                                SqlDbType.Int);

                            itemCommand.Parameters.Add(
                                "@Quantity",
                                SqlDbType.Int);

                            foreach (KeyValuePair<int, int> item in cart)
                            {
                                itemCommand.Parameters["@OrderID"].Value = orderId;
                                itemCommand.Parameters["@ProductID"].Value = item.Key;
                                itemCommand.Parameters["@Quantity"].Value = item.Value;
                                itemCommand.ExecuteNonQuery();
                            }
                        }

                        transaction.Commit();
                        return orderId;
                    }
                    catch
                    {
                        try
                        {
                            transaction.Rollback();
                        }
                        catch
                        {
                            // خطای Rollback نباید خطای اصلی را مخفی کند.
                        }

                        throw;
                    }
                }
            }
        }

        private DataTable LoadProductsForCheckout(
            SqlConnection connection,
            SqlTransaction transaction,
            IList<int> productIds)
        {
            if (productIds == null || productIds.Count == 0)
            {
                return new DataTable();
            }

            List<string> parameterNames = new List<string>();

            for (int index = 0; index < productIds.Count; index++)
            {
                parameterNames.Add("@CheckoutProductID" + index);
            }

            string query = @"
                SELECT ProductID, Price
                FROM dbo.Products
                WHERE ProductID IN (" + string.Join(",", parameterNames) + @");";

            DataTable products = new DataTable();

            using (SqlCommand command =
                new SqlCommand(query, connection, transaction))
            using (SqlDataAdapter adapter = new SqlDataAdapter(command))
            {
                for (int index = 0; index < productIds.Count; index++)
                {
                    command.Parameters.Add(
                        parameterNames[index],
                        SqlDbType.Int).Value = productIds[index];
                }

                adapter.Fill(products);
            }

            return products;
        }

        private void BindCart()
        {
            HideMessages(false);

            try
            {
                Dictionary<int, int> cart = GetOrCreateCart();

                List<int> productIds = cart
                    .Where(item => item.Value > 0)
                    .Select(item => item.Key)
                    .Distinct()
                    .ToList();

                if (productIds.Count == 0)
                {
                    BindEmptyCart();
                    return;
                }

                DataTable products = LoadProducts(productIds);
                HashSet<int> foundIds = new HashSet<int>();

                products.Columns.Add("Quantity", typeof(int));
                products.Columns.Add("ItemTotal", typeof(decimal));

                decimal subtotal = 0m;

                foreach (DataRow row in products.Rows)
                {
                    int productId = Convert.ToInt32(row["ProductID"]);
                    int quantity = cart[productId];
                    decimal price = Convert.ToDecimal(row["Price"]);
                    decimal itemTotal = price * quantity;

                    row["Quantity"] = quantity;
                    row["ItemTotal"] = itemTotal;

                    subtotal += itemTotal;
                    foundIds.Add(productId);
                }

                foreach (int deletedProductId in productIds
                    .Where(productId => !foundIds.Contains(productId))
                    .ToList())
                {
                    cart.Remove(deletedProductId);
                }

                Session[CartSessionKey] = cart;

                if (products.Rows.Count == 0)
                {
                    BindEmptyCart();
                    return;
                }

                rptCartItems.DataSource = products;
                rptCartItems.DataBind();
                rptCartItems.Visible = true;
                pnlEmptyCart.Visible = false;
                btnCheckout.Enabled = true;

                decimal tax = Math.Round(
                    subtotal * TaxRate,
                    0,
                    MidpointRounding.AwayFromZero);

                decimal total = subtotal + tax;

                lblSubtotalPrice.Text = FormatPrice(subtotal) + " تومان";
                lblTaxPrice.Text = FormatPrice(tax) + " تومان";
                lblTotalPrice.Text = FormatPrice(total) + " تومان";
            }
            catch (Exception ex)
            {
                BindEmptyCart();
                ShowError("خطا در بارگذاری سبد خرید: " + ex.Message);
            }
        }

        private DataTable LoadProducts(IList<int> productIds)
        {
            List<string> parameterNames = new List<string>();

            for (int index = 0; index < productIds.Count; index++)
            {
                parameterNames.Add("@ProductID" + index);
            }

            string query = @"
                SELECT
                    ProductID,
                    ProductName,
                    Price,
                    ISNULL(ImageURL, '') AS ImageURL
                FROM dbo.Products
                WHERE ProductID IN (" + string.Join(",", parameterNames) + @")
                ORDER BY ProductID;";

            DataTable products = new DataTable();

            using (SqlConnection connection = new SqlConnection(GetConnectionString()))
            using (SqlCommand command = new SqlCommand(query, connection))
            using (SqlDataAdapter adapter = new SqlDataAdapter(command))
            {
                for (int index = 0; index < productIds.Count; index++)
                {
                    command.Parameters.Add(
                        parameterNames[index],
                        SqlDbType.Int).Value = productIds[index];
                }

                adapter.Fill(products);
            }

            return products;
        }

        private void BindEmptyCart()
        {
            rptCartItems.DataSource = null;
            rptCartItems.DataBind();
            rptCartItems.Visible = false;
            pnlEmptyCart.Visible = true;
            btnCheckout.Enabled = false;

            lblSubtotalPrice.Text = "۰ تومان";
            lblTaxPrice.Text = "۰ تومان";
            lblTotalPrice.Text = "۰ تومان";
        }

        private static bool ProductExists(int productId)
        {
            const string query = @"
                SELECT COUNT(1)
                FROM dbo.Products
                WHERE ProductID = @ProductID;";

            using (SqlConnection connection = new SqlConnection(GetConnectionString()))
            using (SqlCommand command = new SqlCommand(query, connection))
            {
                command.Parameters.Add(
                    "@ProductID",
                    SqlDbType.Int).Value = productId;

                connection.Open();

                return Convert.ToInt32(command.ExecuteScalar()) > 0;
            }
        }

        private bool TryGetCurrentUserId(out int userId)
        {
            userId = 0;

            string[] possibleSessionKeys =
            {
                "UserID",
                "UserId",
                "userId",
                "LoggedInUserID",
                "LoggedInUserId"
            };

            foreach (string key in possibleSessionKeys)
            {
                object value = Session[key];

                int parsedUserId;
                if (value != null &&
                    int.TryParse(Convert.ToString(value), out parsedUserId) &&
                    parsedUserId > 0)
                {
                    userId = parsedUserId;
                    return true;
                }
            }

            return false;
        }

        private static bool UserExists(int userId)
        {
            const string query = @"
                SELECT COUNT(1)
                FROM dbo.Users
                WHERE UserID = @UserID;";

            using (SqlConnection connection =
                new SqlConnection(GetConnectionString()))
            using (SqlCommand command =
                new SqlCommand(query, connection))
            {
                command.Parameters.Add(
                    "@UserID",
                    SqlDbType.Int).Value = userId;

                connection.Open();

                return Convert.ToInt32(command.ExecuteScalar()) > 0;
            }
        }

        private void SavePendingCheckoutData()
        {
            Session[PendingDeliveryMethodKey] =
                ddlDeliveryMethod.SelectedValue;

            Session[PendingAddressKey] =
                (txtAddress.Text ?? string.Empty).Trim();

            Session[PendingDeliveryTimeKey] =
                ddlDeliveryTime.SelectedValue;

            Session[PendingPaymentMethodKey] =
                ddlPaymentMethod.SelectedValue;

            Session[PendingCouponCodeKey] =
                (txtCouponCode.Text ?? string.Empty).Trim();
        }

        private void RestorePendingCheckoutData()
        {
            SelectListValue(
                ddlDeliveryMethod,
                Convert.ToString(Session[PendingDeliveryMethodKey]));

            txtAddress.Text =
                Convert.ToString(Session[PendingAddressKey]);

            SelectListValue(
                ddlDeliveryTime,
                Convert.ToString(Session[PendingDeliveryTimeKey]));

            SelectListValue(
                ddlPaymentMethod,
                Convert.ToString(Session[PendingPaymentMethodKey]));

            txtCouponCode.Text =
                Convert.ToString(Session[PendingCouponCodeKey]);
        }

        private static void SelectListValue(
            ListControl listControl,
            string value)
        {
            if (listControl == null ||
                string.IsNullOrWhiteSpace(value))
            {
                return;
            }

            ListItem item = listControl.Items.FindByValue(value);

            if (item == null)
            {
                return;
            }

            listControl.ClearSelection();
            item.Selected = true;
        }

        private void ClearPendingCheckoutData()
        {
            Session.Remove(PendingDeliveryMethodKey);
            Session.Remove(PendingAddressKey);
            Session.Remove(PendingDeliveryTimeKey);
            Session.Remove(PendingPaymentMethodKey);
            Session.Remove(PendingCouponCodeKey);
            Session.Remove(PendingCheckoutRequestedKey);
        }

        private void ClearLoginSession()
        {
            Session.Remove("UserID");
            Session.Remove("UserId");
            Session.Remove("userId");
            Session.Remove("LoggedInUserID");
            Session.Remove("LoggedInUserId");
            Session.Remove("UserName");
            Session.Remove("UserMobile");
            Session.Remove("IsLoggedIn");
        }

        private void RedirectToLoginForCheckout()
        {
            string loginUrl = ResolveUrl(
                "~/pages/login.aspx" +
                "?returnUrl=shoppingcart.aspx" +
                "&reason=checkout");

            Response.Redirect(loginUrl, false);
            Context.ApplicationInstance.CompleteRequest();
        }

        private Dictionary<int, int> GetOrCreateCart()
        {
            Dictionary<int, int> cart =
                Session[CartSessionKey] as Dictionary<int, int>;

            if (cart == null)
            {
                cart = new Dictionary<int, int>();
                Session[CartSessionKey] = cart;
            }

            return cart;
        }

        private int GetCartTotalCount()
        {
            Dictionary<int, int> cart =
                Session[CartSessionKey] as Dictionary<int, int>;

            return cart == null
                ? 0
                : cart.Values
                    .Where(quantity => quantity > 0)
                    .Sum();
        }

        private static string GetConnectionString()
        {
            ConnectionStringSettings setting =
                ConfigurationManager.ConnectionStrings["TadavomDB"];

            if (setting == null ||
                string.IsNullOrWhiteSpace(setting.ConnectionString))
            {
                throw new ConfigurationErrorsException(
                    "Connection string 'TadavomDB' در Web.config تعریف نشده است.");
            }

            return setting.ConnectionString;
        }

        protected string FormatPrice(object value)
        {
            decimal price;

            if (!decimal.TryParse(
                    Convert.ToString(value, CultureInfo.InvariantCulture),
                    NumberStyles.Any,
                    CultureInfo.InvariantCulture,
                    out price))
            {
                return "۰";
            }

            return price.ToString(
                "N0",
                CultureInfo.GetCultureInfo("fa-IR"));
        }

        protected string FormatQuantity(object value)
        {
            int quantity;

            if (!int.TryParse(Convert.ToString(value), out quantity))
            {
                quantity = 0;
            }

            return quantity.ToString(
                "N0",
                CultureInfo.GetCultureInfo("fa-IR"));
        }

        protected string GetImageUrl(object value)
        {
            string imageUrl = Convert.ToString(value);

            if (string.IsNullOrWhiteSpace(imageUrl))
            {
                return ResolveUrl("~/images/default-food.jpg");
            }

            if (Uri.IsWellFormedUriString(imageUrl, UriKind.Absolute) ||
                imageUrl.StartsWith("//", StringComparison.Ordinal))
            {
                return imageUrl;
            }

            if (imageUrl.StartsWith("../", StringComparison.Ordinal))
            {
                imageUrl = "~/" + imageUrl.Substring(3);
            }
            else if (!imageUrl.StartsWith("~/", StringComparison.Ordinal) &&
                     !imageUrl.StartsWith("/", StringComparison.Ordinal))
            {
                imageUrl = "~/" + imageUrl.TrimStart('/');
            }

            return imageUrl.StartsWith("~/", StringComparison.Ordinal)
                ? ResolveUrl(imageUrl)
                : imageUrl;
        }

        private void HideMessages(bool hideSuccess = true)
        {
            lblCartError.Visible = false;

            if (hideSuccess)
            {
                lblOrderSuccess.Visible = false;
            }
        }

        private void ShowError(string message)
        {
            lblCartError.Text = HttpUtility.HtmlEncode(message);
            lblCartError.Visible = true;
            lblOrderSuccess.Visible = false;
        }

        private void ShowSuccess(string message)
        {
            lblOrderSuccess.Text = HttpUtility.HtmlEncode(message);
            lblOrderSuccess.Visible = true;
            lblCartError.Visible = false;
        }
    }
}
