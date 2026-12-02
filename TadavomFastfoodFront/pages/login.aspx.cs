using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Text.RegularExpressions;
using System.Web;
using System.Web.UI;

namespace TadavomFastfoodFront.pages
{
    public partial class login : Page
    {
        private static readonly Regex MobileRegex =
            new Regex(@"^09\d{9}$", RegexOptions.Compiled);

        protected void Page_Load(object sender, EventArgs e)
        {
            if (IsPostBack)
            {
                return;
            }

            lblMessage.Visible = false;

            if (string.Equals(
                    Request.QueryString["reason"],
                    "checkout",
                    StringComparison.OrdinalIgnoreCase))
            {
                ShowInfo("برای ثبت نهایی سفارش، ابتدا وارد حساب کاربری شوید.");
            }
        }

        protected void submitBtn_Click(object sender, EventArgs e)
        {
            string action = (hfActionType.Value ?? "login").Trim().ToLowerInvariant();
            string mobileNumber = (mobile.Text ?? string.Empty).Trim();
            string passwordValue = (password.Text ?? string.Empty).Trim();

            if (!MobileRegex.IsMatch(mobileNumber))
            {
                ShowMessage(
                    "شماره موبایل معتبر نیست. شماره باید با 09 شروع شود و 11 رقم باشد.",
                    false);
                return;
            }

            if (string.IsNullOrWhiteSpace(passwordValue))
            {
                ShowMessage("رمز عبور را وارد کنید.", false);
                return;
            }

            if (action == "register")
            {
                string name = (fullName.Text ?? string.Empty).Trim();
                string confirmPasswordValue =
                    (confirmPassword.Text ?? string.Empty).Trim();

                if (string.IsNullOrWhiteSpace(name))
                {
                    ShowMessage("نام و نام خانوادگی را وارد کنید.", false);
                    return;
                }

                if (!string.Equals(
                        passwordValue,
                        confirmPasswordValue,
                        StringComparison.Ordinal))
                {
                    ShowMessage(
                        "رمز عبور و تکرار آن با یکدیگر مطابقت ندارند.",
                        false);
                    return;
                }

                RegisterUser(name, mobileNumber, passwordValue);
                return;
            }

            LoginUser(mobileNumber, passwordValue);
        }

        private void LoginUser(string mobileNumber, string passwordValue)
        {
            const string query = @"
                SELECT TOP (1)
                    UserID,
                    FullName
                FROM dbo.Users
                WHERE PhoneNumber = @PhoneNumber
                  AND Password = @Password;";

            try
            {
                int userId = 0;
                string userName = string.Empty;

                using (SqlConnection connection =
                    new SqlConnection(GetConnectionString()))
                using (SqlCommand command =
                    new SqlCommand(query, connection))
                {
                    command.Parameters.Add(
                        "@PhoneNumber",
                        SqlDbType.NVarChar,
                        20).Value = mobileNumber;

                    command.Parameters.Add(
                        "@Password",
                        SqlDbType.NVarChar,
                        100).Value = passwordValue;

                    connection.Open();

                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            userId = Convert.ToInt32(reader["UserID"]);
                            userName = Convert.ToString(reader["FullName"]);
                        }
                    }
                }

                if (userId <= 0)
                {
                    ShowMessage(
                        "شماره موبایل یا رمز عبور اشتباه است.",
                        false);
                    return;
                }

                SetLoginSession(userId, userName, mobileNumber);
                RedirectAfterLogin();
            }
            catch (SqlException ex)
            {
                System.Diagnostics.Debug.WriteLine(ex);
                ShowMessage(
                    "ورود انجام نشد. اتصال به دیتابیس یا ساختار جدول Users را بررسی کنید.",
                    false);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine(ex);
                ShowMessage("ورود انجام نشد. دوباره تلاش کنید.", false);
            }
        }

        private void RegisterUser(
            string name,
            string mobileNumber,
            string passwordValue)
        {
            const string checkQuery = @"
                SELECT COUNT(1)
                FROM dbo.Users
                WHERE PhoneNumber = @PhoneNumber;";

            const string insertQuery = @"
                INSERT INTO dbo.Users
                (
                    FullName,
                    PhoneNumber,
                    Password,
                    CreatedAt
                )
                OUTPUT INSERTED.UserID
                VALUES
                (
                    @FullName,
                    @PhoneNumber,
                    @Password,
                    GETDATE()
                );";

            try
            {
                int newUserId;

                using (SqlConnection connection =
                    new SqlConnection(GetConnectionString()))
                {
                    connection.Open();

                    using (SqlTransaction transaction =
                        connection.BeginTransaction(IsolationLevel.Serializable))
                    {
                        try
                        {
                            using (SqlCommand checkCommand =
                                new SqlCommand(
                                    checkQuery,
                                    connection,
                                    transaction))
                            {
                                checkCommand.Parameters.Add(
                                    "@PhoneNumber",
                                    SqlDbType.NVarChar,
                                    20).Value = mobileNumber;

                                int duplicateCount =
                                    Convert.ToInt32(checkCommand.ExecuteScalar());

                                if (duplicateCount > 0)
                                {
                                    transaction.Rollback();
                                    ShowMessage(
                                        "این شماره موبایل قبلاً ثبت شده است.",
                                        false);
                                    return;
                                }
                            }

                            using (SqlCommand insertCommand =
                                new SqlCommand(
                                    insertQuery,
                                    connection,
                                    transaction))
                            {
                                insertCommand.Parameters.Add(
                                    "@FullName",
                                    SqlDbType.NVarChar,
                                    100).Value = name;

                                insertCommand.Parameters.Add(
                                    "@PhoneNumber",
                                    SqlDbType.NVarChar,
                                    20).Value = mobileNumber;

                                insertCommand.Parameters.Add(
                                    "@Password",
                                    SqlDbType.NVarChar,
                                    100).Value = passwordValue;

                                object result = insertCommand.ExecuteScalar();

                                if (result == null || result == DBNull.Value)
                                {
                                    throw new InvalidOperationException(
                                        "شناسه کاربر جدید از دیتابیس دریافت نشد.");
                                }

                                newUserId = Convert.ToInt32(result);
                            }

                            transaction.Commit();
                        }
                        catch
                        {
                            try
                            {
                                transaction.Rollback();
                            }
                            catch
                            {
                            }

                            throw;
                        }
                    }
                }

                SetLoginSession(newUserId, name, mobileNumber);
                RedirectAfterLogin();
            }
            catch (SqlException ex)
            {
                System.Diagnostics.Debug.WriteLine(ex);
                ShowMessage(
                    "ثبت‌نام انجام نشد. ساختار جدول Users و اتصال دیتابیس را بررسی کنید.",
                    false);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine(ex);
                ShowMessage("ثبت‌نام انجام نشد. دوباره تلاش کنید.", false);
            }
        }

        private void SetLoginSession(
            int userId,
            string userName,
            string mobileNumber)
        {
            Session["UserID"] = userId;
            Session["UserName"] = userName ?? string.Empty;
            Session["UserMobile"] = mobileNumber ?? string.Empty;
            Session["IsLoggedIn"] = true;
            Session.Timeout = 60;
        }

        private void RedirectAfterLogin()
        {
            string targetUrl = GetSafeReturnUrl();

            Response.Redirect(targetUrl, false);
            Context.ApplicationInstance.CompleteRequest();
        }

        private string GetSafeReturnUrl()
        {
            string returnUrl =
                (Request.QueryString["returnUrl"] ?? string.Empty).Trim();

            if (string.Equals(
                    returnUrl,
                    "shoppingcart.aspx",
                    StringComparison.OrdinalIgnoreCase))
            {
                return ResolveUrl("~/pages/shoppingcart.aspx");
            }

            return ResolveUrl("~/pages/Homepage.aspx");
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

        private void ShowInfo(string message)
        {
            lblMessage.Text = HttpUtility.HtmlEncode(message);
            lblMessage.Visible = true;
            lblMessage.CssClass =
                "block mb-4 p-3 rounded text-center text-sm font-semibold " +
                "bg-yellow-50 text-yellow-800 border border-yellow-300";
        }

        private void ShowMessage(string message, bool isSuccess)
        {
            lblMessage.Text = HttpUtility.HtmlEncode(message);
            lblMessage.Visible = true;

            lblMessage.CssClass = isSuccess
                ? "block mb-4 p-3 rounded text-center text-sm font-semibold " +
                  "bg-green-100 text-green-700 border border-green-300"
                : "block mb-4 p-3 rounded text-center text-sm font-semibold " +
                  "bg-red-100 text-red-700 border border-red-300";
        }
    }
}
