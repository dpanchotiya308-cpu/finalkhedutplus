using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using KhedutPlus.Models;

namespace KhedutPlus.Farmer
{
    public partial class Dashboard : System.Web.UI.Page
    {
        private readonly string connectionString = "Data Source=(localdb)\\MSSQLLocalDB;Initial Catalog=KhedutPlusDB;Integrated Security=True;Connect Timeout=15;";

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                DataStore.LoadFromDatabase();

                string fName = Session["FarmerName"] != null ? Session["FarmerName"].ToString().Trim() : "";
                if (string.IsNullOrEmpty(fName))
                {
                    string mob = Session["UserMobile"] != null ? Session["UserMobile"].ToString().Trim() : "";
                    if (!string.IsNullOrEmpty(mob))
                    {
                        var farmer = DataStore.AdminFarmers.FirstOrDefault(f => f.ContactNumber != null && f.ContactNumber.Contains(mob));
                        if (farmer != null) fName = farmer.Name;
                    }
                }
                litFarmerName.Text = !string.IsNullOrEmpty(fName) ? fName : "Ramesh Patel";

                // Load live Saved count from Database
                int liveSavedCount = 0;
                try
                {
                    using (SqlConnection con = new SqlConnection(connectionString))
                    {
                        con.Open();
                        using (SqlCommand cmdSaved = new SqlCommand("SELECT COUNT(*) FROM SavedItems", con))
                        {
                            object cntObj = cmdSaved.ExecuteScalar();
                            if (cntObj != null && cntObj != DBNull.Value)
                                liveSavedCount = Convert.ToInt32(cntObj);
                        }
                    }
                }
                catch { }

                litSavedCount.Text = liveSavedCount > 0 ? liveSavedCount.ToString("D2") : DataStore.SavedItems.Count.ToString("D2");
                litStoresCount.Text = DataStore.Stores.Count.ToString("D2");
                litCropsCount.Text = DataStore.Crops.Count.ToString("D2");
                litFertilizersCount.Text = DataStore.Fertilizers.Count.ToString("D2");
                litPesticidesCount.Text = DataStore.Pesticides.Count.ToString("D2");

                // Load Schemes dynamically from Database
                var schemesList = new List<Scheme>();
                int activeSchemesCount = 0;
                try
                {
                    using (SqlConnection con = new SqlConnection(connectionString))
                    {
                        con.Open();
                        string countSql = "SELECT COUNT(*) FROM Schemes WHERE Status = 'Active' OR Status IS NULL OR Status = ''";
                        using (SqlCommand cmdCount = new SqlCommand(countSql, con))
                        {
                            object cntObj = cmdCount.ExecuteScalar();
                            if (cntObj != null && cntObj != DBNull.Value)
                                activeSchemesCount = Convert.ToInt32(cntObj);
                        }

                        string sql = "SELECT TOP 3 Id, Name, Ministry, Category, BenefitBadge, Description, Deadline, Status, PortalUrl FROM Schemes WHERE Status = 'Active' OR Status IS NULL OR Status = '' ORDER BY Id";
                        using (SqlCommand cmd = new SqlCommand(sql, con))
                        using (SqlDataReader r = cmd.ExecuteReader())
                        {
                            while (r.Read())
                            {
                                schemesList.Add(new Scheme
                                {
                                    Id = r["Id"].ToString(),
                                    Name = r["Name"].ToString(),
                                    Ministry = r["Ministry"] != DBNull.Value ? r["Ministry"].ToString() : "",
                                    Category = r["Category"] != DBNull.Value ? r["Category"].ToString() : "",
                                    BenefitBadge = r["BenefitBadge"] != DBNull.Value ? r["BenefitBadge"].ToString() : "",
                                    Description = r["Description"] != DBNull.Value ? r["Description"].ToString() : "",
                                    Deadline = r["Deadline"] != DBNull.Value ? r["Deadline"].ToString() : "",
                                    Status = r["Status"] != DBNull.Value ? r["Status"].ToString() : "Active",
                                    PortalUrl = r["PortalUrl"] != DBNull.Value ? r["PortalUrl"].ToString() : "/Farmer/Schemes.aspx"
                                });
                            }
                        }
                    }
                }
                catch
                {
                    // Fallback to in-memory DataStore
                }

                if (activeSchemesCount > 0)
                {
                    litSchemesCount.Text = activeSchemesCount.ToString("D2");
                }
                else
                {
                    litSchemesCount.Text = DataStore.Schemes.Count(s => s.Status == "Active" || string.IsNullOrEmpty(s.Status) || s.Status.IndexOf("Active", StringComparison.OrdinalIgnoreCase) >= 0).ToString("D2");
                }

                if (schemesList.Count == 0)
                {
                    schemesList = DataStore.Schemes.Take(3).ToList();
                }

                rptDashboardSchemes.DataSource = schemesList;
                rptDashboardSchemes.DataBind();
            }
        }
    }
}
