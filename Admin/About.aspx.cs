using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Web.UI;
using KhedutPlus.Models;

namespace KhedutPlus.Admin
{
    public partial class About : System.Web.UI.Page
    {
        private const string ConnectionString = "Data Source=(localdb)\\MSSQLLocalDB;Initial Catalog=KhedutPlusDB;Integrated Security=True;Connect Timeout=15;";

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                LoadStats();
                LoadAboutEditorContent();
            }
        }

        private void LoadStats()
        {
            DataStore.LoadFromDatabase();
            lblFarmerCount.Text = DataStore.AdminFarmers.Count.ToString();
            lblShopCount.Text   = DataStore.Stores.Count.ToString();
            lblProductCount.Text = DataStore.ShopProducts.Count.ToString();
            lblSchemeCount.Text  = DataStore.Schemes.Count.ToString();
        }

        private void LoadAboutEditorContent()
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

                txtHeaderBadge.Text     = dict.ContainsKey("HeaderBadge") ? dict["HeaderBadge"] : "🌱 ABOUT KHEDUTPLUS • ખેડૂત પ્લસ પરિચય";
                txtMainHeading.Text     = dict.ContainsKey("MainHeading") ? dict["MainHeading"] : "Empowering Farmers & Agro Retailers Across Gujarat";
                txtMainDescription.Text = dict.ContainsKey("MainDescription") ? dict["MainDescription"] : "";
                txtFarmerTitle.Text     = dict.ContainsKey("FarmerTitle") ? dict["FarmerTitle"] : "For Farmers (ખેડૂતો માટે)";
                txtFarmerDesc.Text      = dict.ContainsKey("FarmerDescription") ? dict["FarmerDescription"] : "";
                txtShopTitle.Text       = dict.ContainsKey("ShopTitle") ? dict["ShopTitle"] : "For AgroStore Owners (એગ્રો વેપારીઓ માટે)";
                txtShopDesc.Text        = dict.ContainsKey("ShopDescription") ? dict["ShopDescription"] : "";
                txtStat1Num.Text        = dict.ContainsKey("Stat1Number") ? dict["Stat1Number"] : "10,000+";
                txtStat1Lbl.Text        = dict.ContainsKey("Stat1Label") ? dict["Stat1Label"] : "Active Farmers Supported";
                txtStat2Num.Text        = dict.ContainsKey("Stat2Number") ? dict["Stat2Number"] : "250+";
                txtStat2Lbl.Text        = dict.ContainsKey("Stat2Label") ? dict["Stat2Label"] : "Certified Agro Stores";
                txtStat3Num.Text        = dict.ContainsKey("Stat3Number") ? dict["Stat3Number"] : "45+";
                txtStat3Lbl.Text        = dict.ContainsKey("Stat3Label") ? dict["Stat3Label"] : "Crop Disease Guides";
                txtStat4Num.Text        = dict.ContainsKey("Stat4Number") ? dict["Stat4Number"] : "100%";
                txtStat4Lbl.Text        = dict.ContainsKey("Stat4Label") ? dict["Stat4Label"] : "Verified Subsidy Information";
                txtHelplineTitle.Text   = dict.ContainsKey("HelplineTitle") ? dict["HelplineTitle"] : "Have questions or want to partner with us?";
                txtHelplinePhone.Text   = dict.ContainsKey("HelplinePhone") ? dict["HelplinePhone"] : "+91 96011 04603";
                txtHelplineDesc.Text    = dict.ContainsKey("HelplineDesc") ? dict["HelplineDesc"] : "Our agricultural helpline team is stationed at Rajkot, Gujarat to assist you.";
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("LoadAboutEditorContent error: " + ex.Message);
            }
        }

        protected void btnSaveAbout_Click(object sender, EventArgs e)
        {
            var updates = new Dictionary<string, string>
            {
                { "HeaderBadge", txtHeaderBadge.Text.Trim() },
                { "MainHeading", txtMainHeading.Text.Trim() },
                { "MainDescription", txtMainDescription.Text.Trim() },
                { "FarmerTitle", txtFarmerTitle.Text.Trim() },
                { "FarmerDescription", txtFarmerDesc.Text.Trim() },
                { "ShopTitle", txtShopTitle.Text.Trim() },
                { "ShopDescription", txtShopDesc.Text.Trim() },
                { "Stat1Number", txtStat1Num.Text.Trim() },
                { "Stat1Label", txtStat1Lbl.Text.Trim() },
                { "Stat2Number", txtStat2Num.Text.Trim() },
                { "Stat2Label", txtStat2Lbl.Text.Trim() },
                { "Stat3Number", txtStat3Num.Text.Trim() },
                { "Stat3Label", txtStat3Lbl.Text.Trim() },
                { "Stat4Number", txtStat4Num.Text.Trim() },
                { "Stat4Label", txtStat4Lbl.Text.Trim() },
                { "HelplineTitle", txtHelplineTitle.Text.Trim() },
                { "HelplinePhone", txtHelplinePhone.Text.Trim() },
                { "HelplineDesc", txtHelplineDesc.Text.Trim() }
            };

            try
            {
                using (SqlConnection con = new SqlConnection(ConnectionString))
                {
                    con.Open();
                    foreach (var pair in updates)
                    {
                        string upsertSql = @"IF EXISTS (SELECT 1 FROM SiteAboutContent WHERE ContentKey = @K)
                                             BEGIN
                                                 UPDATE SiteAboutContent SET ContentValue = @V, UpdatedAt = GETDATE() WHERE ContentKey = @K
                                             END
                                             ELSE
                                             BEGIN
                                                 INSERT INTO SiteAboutContent (ContentKey, ContentValue, UpdatedAt) VALUES (@K, @V, GETDATE())
                                             END";
                        using (SqlCommand cmd = new SqlCommand(upsertSql, con))
                        {
                            cmd.Parameters.AddWithValue("@K", pair.Key);
                            cmd.Parameters.AddWithValue("@V", pair.Value);
                            cmd.ExecuteNonQuery();
                        }
                    }
                    con.Close();
                }

                pnlAboutSuccess.Visible = true;
                LoadStats();
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("btnSaveAbout_Click error: " + ex.Message);
            }
        }
    }
}
