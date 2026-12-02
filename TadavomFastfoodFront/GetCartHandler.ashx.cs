using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using System.Web;
using System.Web.Script.Serialization;
using System.Web.SessionState;

namespace TadavomFastfoodFront
{
    public class GetCartHandler : IHttpHandler, IRequiresSessionState
    {
        public void ProcessRequest(HttpContext context)
        {
            context.Response.ContentType = "application/json";
            var serializer = new JavaScriptSerializer();

            try
            {
                var cart = context.Session["CartData"] as Dictionary<int, int>;
                if (cart == null || cart.Count == 0)
                {
                    context.Response.Write(serializer.Serialize(new { success = true, items = new List<object>(), totalCount = 0 }));
                    return;
                }

                var cartItems = new List<object>();
                int totalCount = 0;

                string connStr = ConfigurationManager.ConnectionStrings["TadavomConnectionString"]?.ConnectionString
                               ?? "Data Source=.;Initial Catalog=TadavomDB;Integrated Security=True";

                using (SqlConnection conn = new SqlConnection(connStr))
                {
                    conn.Open();
                    foreach (var item in cart)
                    {
                        if (item.Value <= 0) continue;

                        string query = "SELECT Id, Name, Price, ImageUrl, Description FROM Products WHERE Id = @Id";
                        using (SqlCommand cmd = new SqlCommand(query, conn))
                        {
                            cmd.Parameters.AddWithValue("@Id", item.Key);
                            using (SqlDataReader reader = cmd.ExecuteReader())
                            {
                                if (reader.Read())
                                {
                                    cartItems.Add(new
                                    {
                                        id = Convert.ToInt32(reader["Id"]),
                                        name = reader["Name"].ToString(),
                                        price = Convert.ToInt64(reader["Price"]),
                                        image = reader["ImageUrl"] != DBNull.Value ? reader["ImageUrl"].ToString() : "",
                                        description = reader["Description"] != DBNull.Value ? reader["Description"].ToString() : "",
                                        quantity = item.Value
                                    });
                                    totalCount += item.Value;
                                }
                            }
                        }
                    }
                }

                context.Response.Write(serializer.Serialize(new { success = true, items = cartItems, totalCount = totalCount }));
            }
            catch (Exception ex)
            {
                context.Response.Write(serializer.Serialize(new { success = false, message = ex.Message }));
            }
        }

        public bool IsReusable => false;
    }
}