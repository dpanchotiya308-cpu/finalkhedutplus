using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Web.UI;
using KhedutPlus.Models;

namespace KhedutPlus.Shop
{
    public partial class About : System.Web.UI.Page
    {
        private const string ConnectionString = "Data Source=(localdb)\\MSSQLLocalDB;Initial Catalog=KhedutPlusDB;Integrated Security=True;Connect Timeout=15;";

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                LoadAboutContent();
            }
        }

        private void LoadAboutContent()
        {
            DataStore.LoadFromDatabase();

            // 1. Calculate live dynamic real-time counts
            int totalStores = DataStore.Stores.Count;
            int totalFarmers = DataStore.AdminFarmers.Count;
            int totalOrders = DataStore.ShopOrders.Count;
            int totalProducts = DataStore.ShopProducts.Count;

            litStat1Num.Text = totalStores.ToString("N0") + "+";
            litStat1Lbl.Text = "Registered Agro Stores";

            litStat2Num.Text = totalFarmers.ToString("N0") + "+";
            litStat2Lbl.Text = "Farmer Customers Reached";

            litStat3Num.Text = totalOrders.ToString("N0") + "+";
            litStat3Lbl.Text = "Monthly Stock Orders";

            litStat4Num.Text = totalProducts > 0 ? (totalProducts.ToString("N0") + "+") : "100%";
            litStat4Lbl.Text = "Certified Input Products";

            // 2. Load CMS content edited by Admin in Admin/About.aspx
            try
            {
                var dict = new Dictionary<string, string>();
                using (SqlConnection con = new SqlConnection(ConnectionString))
                {
                    con.Open();
                    using (SqlCommand cmd = new SqlCommand("SELECT ContentKey, ContentValue FROM SiteAboutContent", con))
                    using (SqlDataReader r = cmd.ExecuteReader())
                    {
                        while (r.Read())
                        {
                            dict[r["ContentKey"].ToString()] = r["ContentValue"].ToString();
                        }
                    }
                }

                if (dict.ContainsKey("HeaderBadge") && !string.IsNullOrWhiteSpace(dict["HeaderBadge"]))
                    litHeaderBadge.Text = dict["HeaderBadge"];

                if (dict.ContainsKey("MainHeading") && !string.IsNullOrWhiteSpace(dict["MainHeading"]))
                    litMainHeading.Text = dict["MainHeading"];

                if (dict.ContainsKey("MainDescription") && !string.IsNullOrWhiteSpace(dict["MainDescription"]))
                    litMainDescription.Text = dict["MainDescription"];

                if (dict.ContainsKey("ShopTitle") && !string.IsNullOrWhiteSpace(dict["ShopTitle"]))
                    litShopTitle.Text = dict["ShopTitle"];

                if (dict.ContainsKey("ShopDescription") && !string.IsNullOrWhiteSpace(dict["ShopDescription"]))
                    litShopDesc.Text = dict["ShopDescription"];

                if (dict.ContainsKey("FarmerTitle") && !string.IsNullOrWhiteSpace(dict["FarmerTitle"]))
                    litFarmerTitle.Text = dict["FarmerTitle"];

                if (dict.ContainsKey("FarmerDescription") && !string.IsNullOrWhiteSpace(dict["FarmerDescription"]))
                    litFarmerDesc.Text = dict["FarmerDescription"];

                if (dict.ContainsKey("HelplineTitle") && !string.IsNullOrWhiteSpace(dict["HelplineTitle"]))
                    litHelplineTitle.Text = dict["HelplineTitle"];

                if (dict.ContainsKey("HelplineDesc") && !string.IsNullOrWhiteSpace(dict["HelplineDesc"]))
                    litHelplineDesc.Text = dict["HelplineDesc"];

                if (dict.ContainsKey("HelplinePhone") && !string.IsNullOrWhiteSpace(dict["HelplinePhone"]))
                {
                    litHelplinePhone.Text = "📞 " + dict["HelplinePhone"];
                    lnkHelplinePhone.NavigateUrl = "tel:" + dict["HelplinePhone"].Replace(" ", "");
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("Shop/About LoadAboutContent error: " + ex.Message);
            }
        }
    }
}
