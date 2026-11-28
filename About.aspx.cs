using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Web.UI;

namespace KhedutPlus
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

                if (dict.ContainsKey("HeaderBadge")) lblHeaderBadge.Text = dict["HeaderBadge"];
                if (dict.ContainsKey("MainHeading")) lblMainHeading.Text = dict["MainHeading"];
                if (dict.ContainsKey("MainDescription")) lblMainDescription.Text = dict["MainDescription"];
                if (dict.ContainsKey("FarmerTitle")) lblFarmerTitle.Text = dict["FarmerTitle"];
                if (dict.ContainsKey("FarmerDescription")) lblFarmerDescription.Text = dict["FarmerDescription"];
                if (dict.ContainsKey("ShopTitle")) lblShopTitle.Text = dict["ShopTitle"];
                if (dict.ContainsKey("ShopDescription")) lblShopDescription.Text = dict["ShopDescription"];
                if (dict.ContainsKey("Stat1Number")) lblStat1Number.Text = dict["Stat1Number"];
                if (dict.ContainsKey("Stat1Label")) lblStat1Label.Text = dict["Stat1Label"];
                if (dict.ContainsKey("Stat2Number")) lblStat2Number.Text = dict["Stat2Number"];
                if (dict.ContainsKey("Stat2Label")) lblStat2Label.Text = dict["Stat2Label"];
                if (dict.ContainsKey("Stat3Number")) lblStat3Number.Text = dict["Stat3Number"];
                if (dict.ContainsKey("Stat3Label")) lblStat3Label.Text = dict["Stat3Label"];
                if (dict.ContainsKey("Stat4Number")) lblStat4Number.Text = dict["Stat4Number"];
                if (dict.ContainsKey("Stat4Label")) lblStat4Label.Text = dict["Stat4Label"];
                if (dict.ContainsKey("HelplineTitle")) lblHelplineTitle.Text = dict["HelplineTitle"];
                if (dict.ContainsKey("HelplineDesc")) lblHelplineDesc.Text = dict["HelplineDesc"];
                if (dict.ContainsKey("HelplinePhone"))
                {
                    string phone = dict["HelplinePhone"];
                    lnkHelplinePhone.Text = "📞 " + phone;
                    lnkHelplinePhone.NavigateUrl = "tel:" + phone.Replace(" ", "");
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("LoadAboutContent error: " + ex.Message);
            }
        }
    }
}
