using System;
using System.Collections.Generic;
using System.IO;
using System.Web;
using System.Web.Script.Serialization;
using System.Web.SessionState;

namespace TadavomFastfoodFront
{
    public class AddToCartHandler : IHttpHandler, IRequiresSessionState
    {
        public void ProcessRequest(HttpContext context)
        {
            context.Response.ContentType = "application/json";
            var serializer = new JavaScriptSerializer();

            try
            {
                string jsonString;
                using (var reader = new StreamReader(context.Request.InputStream))
                {
                    jsonString = reader.ReadToEnd();
                }

                var data = serializer.Deserialize<CartRequest>(jsonString);
                if (data == null || data.itemId <= 0)
                {
                    context.Response.Write(serializer.Serialize(new { success = false, message = "شناسه نامعتبر است" }));
                    return;
                }

                var cart = context.Session["CartData"] as Dictionary<int, int> ?? new Dictionary<int, int>();

                if (cart.ContainsKey(data.itemId))
                {
                    cart[data.itemId] += data.quantity;
                }
                else
                {
                    cart[data.itemId] = data.quantity > 0 ? data.quantity : 1;
                }

                // اگر تعداد صفر یا منفی شد (برای حذف)
                if (cart[data.itemId] <= 0)
                {
                    cart.Remove(data.itemId);
                }

                context.Session["CartData"] = cart;

                int totalCount = 0;
                foreach (var count in cart.Values) totalCount += count;

                context.Response.Write(serializer.Serialize(new { success = true, count = totalCount }));
            }
            catch (Exception ex)
            {
                context.Response.Write(serializer.Serialize(new { success = false, message = ex.Message }));
            }
        }

        public bool IsReusable => false;
    }

    public class CartRequest
    {
        public int itemId { get; set; }
        public int quantity { get; set; }
    }
}