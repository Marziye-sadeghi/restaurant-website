using System;
using System.Configuration;
using System.Data.SqlClient;
using System.Web.UI;

namespace TadavomFastfoodFront.pages
{
    public partial class reservation : Page
    {
        private readonly string connectionString = ConfigurationManager.ConnectionStrings["TadavomDB"]?.ConnectionString
            ?? "Server=.;Database=TadavomDB;Trusted_Connection=True;";

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                if (Session["UserID"] != null)
                {
                    if (Session["UserName"] != null)
                        txtFullName.Text = Session["UserName"].ToString();

                    if (Session["UserMobile"] != null)
                        txtPhone.Text = Session["UserMobile"].ToString();
                }
            }
        }

        protected void btnSubmit_Click(object sender, EventArgs e)
        {
            string fullName = txtFullName.Text.Trim();
            string phone = txtPhone.Text.Trim();
            string guestsValue = ddlGuests.SelectedValue;
            string resDate = txtDate.Text.Trim();
            string resTime = hfSelectedTime.Value.Trim();
            string description = txtNotes.Text.Trim();

          
            if (string.IsNullOrEmpty(fullName) || string.IsNullOrEmpty(phone) ||
                string.IsNullOrEmpty(resDate) || string.IsNullOrEmpty(resTime))
            {
                ShowAlert("لطفاً تمامی فیلدهای ضروری (نام، شماره تماس، تاریخ و ساعت) را پر کنید.");
                return;
            }

          
            int guestCount = 2;
            if (guestsValue == "6+")
            {
                guestCount = 7;
            }
            else
            {
                int.TryParse(guestsValue, out guestCount);
            }

            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();

                    object userId = Session["UserID"];

                    if (userId == null)
                    {
                        string checkUserQuery = "SELECT UserID FROM Users WHERE PhoneNumber = @PhoneNumber";
                        using (SqlCommand cmdCheck = new SqlCommand(checkUserQuery, conn))
                        {
                            cmdCheck.Parameters.AddWithValue("@PhoneNumber", phone);
                            object existingUser = cmdCheck.ExecuteScalar();

                            if (existingUser != null)
                            {
                                userId = existingUser;
                            }
                            else
                            {
                                string createUserQuery = "INSERT INTO Users (FullName, PhoneNumber, CreatedAt) VALUES (@FullName, @PhoneNumber, @CreatedAt); SELECT SCOPE_IDENTITY();";
                                using (SqlCommand cmdCreate = new SqlCommand(createUserQuery, conn))
                                {
                                    cmdCreate.Parameters.AddWithValue("@FullName", fullName);
                                    cmdCreate.Parameters.AddWithValue("@PhoneNumber", phone);
                                    cmdCreate.Parameters.AddWithValue("@CreatedAt", DateTime.Now);
                                    userId = cmdCreate.ExecuteScalar();
                                }
                            }
                        }
                    }

                    object tableId = DBNull.Value;
                    string findTableQuery = "SELECT TOP 1 TableID FROM Tables WHERE Capacity >= @GuestCount ORDER BY Capacity ASC";
                    using (SqlCommand cmdTable = new SqlCommand(findTableQuery, conn))
                    {
                        cmdTable.Parameters.AddWithValue("@GuestCount", guestCount);
                        object foundTable = cmdTable.ExecuteScalar();
                        if (foundTable != null)
                        {
                            tableId = foundTable;
                        }
                    }

                    string insertReservationQuery = @"INSERT INTO TableReservations 
                        (UserID, TableID, GuestCount, ReservationDate, ReservationTime, Description, Status) 
                        VALUES (@UserID, @TableID, @GuestCount, @ReservationDate, @ReservationTime, @Description, @Status)";

                    using (SqlCommand insertCmd = new SqlCommand(insertReservationQuery, conn))
                    {
                        insertCmd.Parameters.AddWithValue("@UserID", userId ?? DBNull.Value);
                        insertCmd.Parameters.AddWithValue("@TableID", tableId);
                        insertCmd.Parameters.AddWithValue("@GuestCount", guestCount);
                        insertCmd.Parameters.AddWithValue("@ReservationDate", resDate);
                        insertCmd.Parameters.AddWithValue("@ReservationTime", resTime);
                        insertCmd.Parameters.AddWithValue("@Description", string.IsNullOrEmpty(description) ? (object)DBNull.Value : description);
                        insertCmd.Parameters.AddWithValue("@Status", "Pending"); 

                        int rows = insertCmd.ExecuteNonQuery();

                        if (rows > 0)
                        {
                            ShowAlert("درخواست رزرو میز شما با موفقیت ثبت شد! منتظر تماس ما باشید.");
                            ClearForm();
                        }
                        else
                        {
                            ShowAlert("خطا در ثبت رزرو. لطفاً مجدداً تلاش کنید.");
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                string errorMessage = ex.Message.Replace("'", "\\'").Replace("\r\n", " ");
                ShowAlert("خطا در ثبت رزرو: " + errorMessage);
            }
        }

        private void ShowAlert(string message)
        {
            string script = $"alert('{message}');";
            ClientScript.RegisterStartupScript(this.GetType(), "ServerAlert", script, true);
        }

        private void ClearForm()
        {
            if (Session["UserID"] == null)
            {
                txtFullName.Text = string.Empty;
                txtPhone.Text = string.Empty;
            }

            ddlGuests.SelectedIndex = 1;
            txtDate.Text = string.Empty;
            hfSelectedTime.Value = string.Empty;
            txtNotes.Text = string.Empty;
        }
    }
}