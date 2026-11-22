using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Web.UI;
using System.Web.UI.WebControls;
using KhedutPlus.Models;

namespace KhedutPlus.Farmer
{
    public partial class AgroStoreDetails : System.Web.UI.Page
    {
        private readonly string connectionString = "Data Source=(localdb)\\MSSQLLocalDB;Initial Catalog=KhedutPlusDB;Integrated Security=True;Connect Timeout=15;";

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                DataStore.LoadFromDatabase();
                LoadStore();
            }
        }

        private void LoadStore()
        {
            string id = Request.QueryString["id"];
            if (string.IsNullOrWhiteSpace(id))
            {
                id = "kisan-agro";
            }

            string storeName = "";
            string ownerName = "Authorized Dealer";
            string licenseId = "N/A";
            string address = "";
            string phone = "";
            string timings = "8:00 AM - 8:30 PM";
            string district = "Gujarat";
            double rating = 4.8;
            int reviewsCount = 15;
            bool verified = true;
            string logoUrl = "/Images/stores/kisan_agro.jpg";
            List<string> servicesList = new List<string> { "Seeds", "Fertilizers", "Pesticides" };
            int storeOwnerId = 0;
            string actualStoreId = id;

            bool found = false;

            // 1. Try loading directly from SQL Database joining AgroStores and AgroStoreOwners
            try
            {
                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    con.Open();
                    string storeSql = @"
                        SELECT TOP 1 
                            s.Id, s.StoreOwnerId, s.Name, s.Address, s.District, s.Phone, s.Timings, s.Rating, s.ReviewsCount, s.Services, s.ImageUrl, s.BannerUrl, s.Verified, s.Tags,
                            o.OwnerName, o.LicenseId, o.ProfilePhoto, o.AvatarUrl
                        FROM AgroStores s
                        LEFT JOIN AgroStoreOwners o ON s.StoreOwnerId = o.Id
                        WHERE s.Id = @id OR CAST(s.StoreOwnerId AS NVARCHAR(20)) = @id OR s.Id = ('store-' + @id)";
                    using (SqlCommand cmd = new SqlCommand(storeSql, con))
                    {
                        cmd.Parameters.AddWithValue("@id", id);
                        using (SqlDataReader r = cmd.ExecuteReader())
                        {
                            if (r.Read())
                            {
                                found = true;
                                actualStoreId = r["Id"].ToString();
                                storeName = r["Name"] != DBNull.Value ? r["Name"].ToString() : "";
                                address = r["Address"] != DBNull.Value ? r["Address"].ToString() : "";
                                district = r["District"] != DBNull.Value ? r["District"].ToString() : "";
                                phone = r["Phone"] != DBNull.Value ? r["Phone"].ToString() : "";
                                timings = r["Timings"] != DBNull.Value ? r["Timings"].ToString() : "8:00 AM - 8:30 PM";
                                rating = r["Rating"] != DBNull.Value ? Convert.ToDouble(r["Rating"]) : 4.8;
                                reviewsCount = r["ReviewsCount"] != DBNull.Value ? Convert.ToInt32(r["ReviewsCount"]) : 12;
                                verified = r["Verified"] != DBNull.Value ? Convert.ToBoolean(r["Verified"]) : true;

                                if (r["StoreOwnerId"] != DBNull.Value)
                                    storeOwnerId = Convert.ToInt32(r["StoreOwnerId"]);

                                if (r["OwnerName"] != DBNull.Value && !string.IsNullOrWhiteSpace(r["OwnerName"].ToString()))
                                    ownerName = r["OwnerName"].ToString();

                                if (r["LicenseId"] != DBNull.Value && !string.IsNullOrWhiteSpace(r["LicenseId"].ToString()))
                                    licenseId = r["LicenseId"].ToString();

                                if (r["ImageUrl"] != DBNull.Value && !string.IsNullOrWhiteSpace(r["ImageUrl"].ToString()))
                                    logoUrl = r["ImageUrl"].ToString();
                                else if (r["ProfilePhoto"] != DBNull.Value && !string.IsNullOrWhiteSpace(r["ProfilePhoto"].ToString()))
                                    logoUrl = r["ProfilePhoto"].ToString();

                                if (r["Services"] != DBNull.Value && !string.IsNullOrWhiteSpace(r["Services"].ToString()))
                                {
                                    servicesList = r["Services"].ToString().Split(new char[] { ',' }, StringSplitOptions.RemoveEmptyEntries).Select(s => s.Trim()).ToList();
                                }
                            }
                        }
                    }
                }
            }
            catch
            {
                // SQL failed, fallback to memory
            }

            // Fallback to DataStore in memory if not loaded from SQL
            if (!found)
            {
                var store = DataStore.Stores.FirstOrDefault(s => s.Id.Equals(id, StringComparison.OrdinalIgnoreCase) || s.StoreOwnerId.ToString() == id);
                if (store != null)
                {
                    found = true;
                    actualStoreId = store.Id;
                    storeName = store.Name;
                    address = store.Address;
                    phone = store.Phone;
                    timings = store.Timings;
                    district = store.District;
                    rating = store.Rating;
                    reviewsCount = store.ReviewsCount;
                    verified = store.Verified;
                    storeOwnerId = store.StoreOwnerId;
                    logoUrl = !string.IsNullOrEmpty(store.ImageUrl) ? store.ImageUrl : "/Images/stores/kisan_agro.jpg";
                    if (store.Services != null && store.Services.Count > 0)
                        servicesList = store.Services;
                }
            }

            if (!found)
            {
                pnlNotFound.Visible = true;
                pnlStoreDetail.Visible = false;
                return;
            }

            pnlStoreDetail.Visible = true;
            pnlNotFound.Visible = false;

            // Page title & header
            lblPageTitle.Text = System.Web.HttpUtility.HtmlEncode(storeName);
            imgStoreLogo.ImageUrl = logoUrl;
            pnlVerified.Visible = verified;

            // Store info
            lblStoreName.Text = System.Web.HttpUtility.HtmlEncode(storeName);
            lblOwnerName.Text = System.Web.HttpUtility.HtmlEncode(ownerName);
            lblLicenseId.Text = System.Web.HttpUtility.HtmlEncode(licenseId);
            lblRating.Text = rating.ToString("0.0");
            lblReviews.Text = reviewsCount.ToString();
            lblAddress.Text = System.Web.HttpUtility.HtmlEncode(address);
            lblPhone.Text = System.Web.HttpUtility.HtmlEncode(phone);
            lblTimings.Text = System.Web.HttpUtility.HtmlEncode(timings);
            lblDistrict.Text = System.Web.HttpUtility.HtmlEncode(district);
            lblVerifiedStatus.Text = verified ? "✔ Verified Partner" : "Unverified";

            // Service tags
            var sb = new StringBuilder();
            var serviceEmojis = new Dictionary<string, string>
            {
                {"Seeds", "🌱"}, {"Fertilizers", "📦"}, {"Pesticides", "🧪"},
                {"Machinery", "🚜"}, {"Tools", "🔧"}, {"Irrigation", "💧"},
                {"Organic", "🍃"}, {"Bulk", "📦"}
            };
            foreach (var svc in servicesList)
            {
                string emoji = serviceEmojis.ContainsKey(svc) ? serviceEmojis[svc] : "🏪";
                sb.AppendFormat("<span class=\"service-tag\">{0} {1}</span> ", emoji, System.Web.HttpUtility.HtmlEncode(svc));
            }
            lblServiceTags.Text = sb.ToString();

            // Call link
            string cleanPhone = System.Text.RegularExpressions.Regex.Replace(phone, @"[^\d+]", "");
            lnkCall.NavigateUrl = "tel:" + cleanPhone;

            // Load Store Products dynamically from Database
            var products = new List<ShopProduct>();
            try
            {
                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    con.Open();
                    string altStoreId = "store-" + storeOwnerId;
                    string prodSql = @"
                        SELECT Id, StoreId, Sku, Name, Category, Type, NpkRatio, TargetPest, ToxicityLevel, ExpiryDate, Price, CostPrice, StockCurrent, StockMax, Status, ImageUrl, Description, CreatedAt, IsActive, StockLevel
                        FROM ShopProducts
                        WHERE (StoreId = @storeId OR StoreId = @altStoreId OR StoreId = @rawId) AND IsActive = 1
                        ORDER BY Id";
                    using (SqlCommand cmd = new SqlCommand(prodSql, con))
                    {
                        cmd.Parameters.AddWithValue("@storeId", actualStoreId);
                        cmd.Parameters.AddWithValue("@altStoreId", altStoreId);
                        cmd.Parameters.AddWithValue("@rawId", id);
                        using (SqlDataReader r = cmd.ExecuteReader())
                        {
                            while (r.Read())
                            {
                                products.Add(new ShopProduct
                                {
                                    StoreId = r["StoreId"].ToString(),
                                    Sku = r["Sku"] != DBNull.Value ? r["Sku"].ToString() : "",
                                    Name = r["Name"].ToString(),
                                    Category = r["Category"] != DBNull.Value ? r["Category"].ToString() : "",
                                    Type = r["Type"] != DBNull.Value ? r["Type"].ToString() : "",
                                    NpkRatio = r["NpkRatio"] != DBNull.Value ? r["NpkRatio"].ToString() : "",
                                    TargetPest = r["TargetPest"] != DBNull.Value ? r["TargetPest"].ToString() : "",
                                    ToxicityLevel = r["ToxicityLevel"] != DBNull.Value ? r["ToxicityLevel"].ToString() : "",
                                    ExpiryDate = r["ExpiryDate"] != DBNull.Value ? r["ExpiryDate"].ToString() : "",
                                    Price = r["Price"] != DBNull.Value ? Convert.ToDecimal(r["Price"]) : 0,
                                    StockCurrent = r["StockCurrent"] != DBNull.Value ? Convert.ToInt32(r["StockCurrent"]) : 0,
                                    StockMax = r["StockMax"] != DBNull.Value ? Convert.ToInt32(r["StockMax"]) : 100,
                                    Status = r["Status"] != DBNull.Value ? r["Status"].ToString() : "In Stock",
                                    ImageUrl = r["ImageUrl"] != DBNull.Value ? r["ImageUrl"].ToString() : "/Images/crops/wheat.jpg",
                                    Description = r["Description"] != DBNull.Value ? r["Description"].ToString() : "",
                                    StockLevel = r["StockLevel"] != DBNull.Value ? r["StockLevel"].ToString() : ""
                                });
                            }
                        }
                    }
                }
            }
            catch
            {
                // SQL failed, fallback to memory DataStore
            }

            if (products.Count == 0)
            {
                // Fallback to memory
                products = DataStore.ShopProducts.Where(p => p.StoreId == actualStoreId || (storeOwnerId > 0 && p.StoreId == "store-" + storeOwnerId)).ToList();
            }

            if (products.Count == 0)
            {
                // If this store has no dedicated products, show catalog products so the page is not empty
                products = DataStore.ShopProducts.Take(6).ToList();
            }

            if (products.Count > 0)
            {
                rptProducts.DataSource = products;
                rptProducts.DataBind();
                pnlProducts.Visible = true;
                pnlNoProducts.Visible = false;
            }
            else
            {
                pnlProducts.Visible = false;
                pnlNoProducts.Visible = true;
            }
        }

        protected string TruncateDesc(string desc, int maxLen)
        {
            if (string.IsNullOrEmpty(desc)) return "";
            return desc.Length > maxLen
                ? System.Web.HttpUtility.HtmlEncode(desc.Substring(0, maxLen)) + "…"
                : System.Web.HttpUtility.HtmlEncode(desc);
        }

        protected string GetStatusBg(string status)
        {
            if (status == "In Stock") return "#f0fdf4";
            if (status == "Low Stock") return "#fff7ed";
            return "#fef2f2";
        }

        protected string GetStatusColor(string status)
        {
            if (status == "In Stock") return "#166534";
            if (status == "Low Stock") return "#c2410c";
            return "#dc2626";
        }

        protected string RenderExtraInfo(string npk, string pest, string type)
        {
            if (!string.IsNullOrWhiteSpace(npk) && npk != "N/A")
                return string.Format("<span style=\"font-size:0.75rem;color:#64748b;\">NPK: {0}</span>", System.Web.HttpUtility.HtmlEncode(npk));
            if (!string.IsNullOrWhiteSpace(pest) && pest != "N/A")
                return string.Format("<span style=\"font-size:0.75rem;color:#64748b;\">For: {0}</span>", System.Web.HttpUtility.HtmlEncode(pest));
            if (!string.IsNullOrWhiteSpace(type) && type != "N/A")
                return string.Format("<span style=\"font-size:0.75rem;color:#64748b;\">Type: {0}</span>", System.Web.HttpUtility.HtmlEncode(type));
            return "";
        }
    }
}
