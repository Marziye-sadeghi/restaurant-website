
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace TadavomFastfoodFront.pages
{
    public partial class menu : Page
    {
        private const string CartSessionKey = "Cart";

        public string CategoryButtonsHtml { get; private set; }

        public int CartCount
        {
            get { return GetCartTotalCount(); }
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            try
            {
                CategoryButtonsHtml = BuildCategoryButtons();

                if (!IsPostBack)
                {
                    BindMenuProducts();
                }
            }
            catch (Exception ex)
            {
                CategoryButtonsHtml = string.Empty;
                ShowMessage("خطا در بارگذاری منو: " + ex.Message, true);
            }
        }

        protected void rptProducts_ItemCommand(object source, RepeaterCommandEventArgs e)
        {
            if (!string.Equals(e.CommandName, "AddToCart", StringComparison.OrdinalIgnoreCase))
            {
                return;
            }

            int productId;
            if (!int.TryParse(Convert.ToString(e.CommandArgument), out productId) || productId <= 0)
            {
                ShowMessage("شناسه محصول معتبر نیست.", true);
                return;
            }

            try
            {
                if (!ProductExists(productId))
                {
                    ShowMessage("محصول موردنظر در دیتابیس پیدا نشد.", true);
                    return;
                }

                Dictionary<int, int> cart = GetOrCreateCart();

                if (cart.ContainsKey(productId))
                {
                    cart[productId] += 1;
                }
                else
                {
                    cart.Add(productId, 1);
                }

                Session[CartSessionKey] = cart;
                ShowMessage("محصول به سبد خرید اضافه شد.", false);
            }
            catch (Exception ex)
            {
                ShowMessage("خطا در افزودن محصول: " + ex.Message, true);
            }
        }

        private void BindMenuProducts()
        {
            const string query = @"
                SELECT
                    ProductID,
                    CategoryID,
                    ProductName,
                    Price,
                    ISNULL(ImageURL, '') AS ImageURL
                FROM dbo.Products
                ORDER BY CategoryID, ProductID;";

            DataTable products = new DataTable();

            using (SqlConnection connection = new SqlConnection(GetConnectionString()))
            using (SqlCommand command = new SqlCommand(query, connection))
            using (SqlDataAdapter adapter = new SqlDataAdapter(command))
            {
                adapter.Fill(products);
            }

            rptProducts.DataSource = products;
            rptProducts.DataBind();
        }

        private string BuildCategoryButtons()
        {
            const string query = @"
                SELECT CategoryID, CategoryName
                FROM dbo.Categories
                ORDER BY CategoryName;";

            StringBuilder html = new StringBuilder();

            using (SqlConnection connection = new SqlConnection(GetConnectionString()))
            using (SqlCommand command = new SqlCommand(query, connection))
            {
                connection.Open();

                using (SqlDataReader reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        int categoryId = Convert.ToInt32(reader["CategoryID"]);
                        string categoryName = Convert.ToString(reader["CategoryName"]);

                        html.AppendFormat(
                            CultureInfo.InvariantCulture,
                            "<button type=\"button\" class=\"category-filter-btn bg-surface-container-low text-primary border border-primary/20 px-5 py-2 rounded-full transition-all\" data-category=\"{0}\">{1}</button>",
                            categoryId,
                            HttpUtility.HtmlEncode(categoryName));
                    }
                }
            }

            return html.ToString();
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
                command.Parameters.Add("@ProductID", SqlDbType.Int).Value = productId;
                connection.Open();
                return Convert.ToInt32(command.ExecuteScalar()) > 0;
            }
        }

        private Dictionary<int, int> GetOrCreateCart()
        {
            Dictionary<int, int> cart = Session[CartSessionKey] as Dictionary<int, int>;

            if (cart == null)
            {
                cart = new Dictionary<int, int>();
                Session[CartSessionKey] = cart;
            }

            return cart;
        }

        private int GetCartTotalCount()
        {
            Dictionary<int, int> cart = Session[CartSessionKey] as Dictionary<int, int>;

            return cart == null
                ? 0
                : cart.Values.Where(quantity => quantity > 0).Sum();
        }

        private static string GetConnectionString()
        {
            ConnectionStringSettings setting =
                ConfigurationManager.ConnectionStrings["TadavomDB"];

            if (setting == null || string.IsNullOrWhiteSpace(setting.ConnectionString))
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

            return price.ToString("N0", CultureInfo.GetCultureInfo("fa-IR"));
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

        private void ShowMessage(string message, bool isError)
        {
            lblCartMessage.Text = HttpUtility.HtmlEncode(message);
            lblCartMessage.CssClass = isError
                ? "block text-center mb-4 text-sm text-red-600"
                : "block text-center mb-4 text-sm text-green-600";
            lblCartMessage.Visible = true;
        }
    }
}
