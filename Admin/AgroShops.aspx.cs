using System;
using System.Data.SqlClient;
using System.Linq;
using System.Web.UI;
using System.Web.UI.WebControls;
using KhedutPlus.Models;

namespace KhedutPlus.Admin
{
    public partial class AgroShops : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                DataStore.LoadFromDatabase();
                BindShops();
            }
        }

        private void BindShops()
        {
            var list = DataStore.AdminShops.AsEnumerable();
            string status = ddlStatusFilter.SelectedValue;
            if (status != "All")
            {
                list = list.Where(s => s.Verification.Equals(status, StringComparison.OrdinalIgnoreCase));
            }
            string q = txtSearchShops.Text;
            if (!string.IsNullOrWhiteSpace(q))
            {
                list = list.Where(s => s.Name.IndexOf(q, StringComparison.OrdinalIgnoreCase) >= 0 || s.Owner.IndexOf(q, StringComparison.OrdinalIgnoreCase) >= 0 || s.Location.IndexOf(q, StringComparison.OrdinalIgnoreCase) >= 0);
            }
            rptShops.DataSource = list.ToList();
            rptShops.DataBind();
        }

        protected void FilterShops_Changed(object sender, EventArgs e)
        {
            BindShops();
        }

        protected void rptShops_ItemCommand(object source, RepeaterCommandEventArgs e)
        {
            string shopName = e.CommandArgument as string;
            var shop = DataStore.AdminShops.FirstOrDefault(s => s.Name == shopName);

            if (e.CommandName == "ViewShop")
            {
                if (shop != null)
                {
                    lblModalShopName.Text = shop.Name;
                    imgModalShopAvatar.ImageUrl = !string.IsNullOrEmpty(shop.AvatarUrl) ? shop.AvatarUrl : "/Images/stores/kisan_agro.jpg";
                    lblModalShopOwner.Text = shop.Owner;
                    lblModalShopLocation.Text = shop.Location;
                    lblModalShopVerification.Text = shop.Verification;

                    if (shop.Verification == "Verified")
                    {
                        lblModalShopVerBadge.Attributes["class"] = "verification-verified";
                    }
                    else
                    {
                        lblModalShopVerBadge.Attributes["class"] = "verification-pending";
                    }

                    pnlShopModal.Visible = true;
                }
            }
            else if (e.CommandName == "ToggleVerification")
            {
                if (shop != null)
                {
                    int newVerified = (shop.Verification == "Verified") ? 0 : 1;
                    string connectionstring = "Data Source=(localdb)\\MSSQLLocalDB;Initial Catalog=KhedutPlusDB;Integrated Security=True;";
                    try
                    {
                        using (SqlConnection con = new SqlConnection(connectionstring))
                        {
                            con.Open();
                            string query = @"UPDATE AgroStores SET Verified = @V WHERE Name = @Name; 
                                             UPDATE AgroStoreOwners SET IsVerified = @V WHERE StoreName = @Name;";
                            using (SqlCommand cmd = new SqlCommand(query, con))
                            {
                                cmd.Parameters.AddWithValue("@V", newVerified);
                                cmd.Parameters.AddWithValue("@Name", shop.Name);
                                cmd.ExecuteNonQuery();
                            }
                            con.Close();
                        }
                    }
                    catch { }

                    DataStore.LoadFromDatabase();
                    shop.Verification = (newVerified == 1) ? "Verified" : "Pending";
                    lblShopAlert.Text = "Verification status for '" + shop.Name + "' updated in database.";
                    pnlShopAlert.Visible = true;
                    BindShops();
                }
            }
            else if (e.CommandName == "DeleteShop")
            {
                if (shop != null)
                {
                    string connectionstring = "Data Source=(localdb)\\MSSQLLocalDB;Initial Catalog=KhedutPlusDB;Integrated Security=True;";
                    try
                    {
                        using (SqlConnection con = new SqlConnection(connectionstring))
                        {
                            con.Open();
                            string query = @"DELETE FROM AgroStores WHERE Name = @Name; 
                                             DELETE FROM AgroStoreOwners WHERE StoreName = @Name;";
                            using (SqlCommand cmd = new SqlCommand(query, con))
                            {
                                cmd.Parameters.AddWithValue("@Name", shop.Name);
                                cmd.ExecuteNonQuery();
                            }
                            con.Close();
                        }
                    }
                    catch { }

                    DataStore.LoadFromDatabase();
                    DataStore.AdminShops.Remove(shop);
                    pnlShopAlert.Visible = true;
                    lblShopAlert.Text = "Agro shop '" + shop.Name + "' removed from database successfully.";
                    BindShops();
                }
            }
        }

        protected void btnCloseShopModal_Click(object sender, EventArgs e)
        {
            pnlShopModal.Visible = false;
        }
    }
}
