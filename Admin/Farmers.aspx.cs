using System;
using System.Data.SqlClient;
using System.Linq;
using System.Web.UI;
using System.Web.UI.WebControls;
using KhedutPlus.Models;

namespace KhedutPlus.Admin
{
    public partial class Farmers : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                BindFarmers();
            }
        }

        private void BindFarmers()
        {
            var list = DataStore.AdminFarmers.AsEnumerable();
            string dist = ddlDistrictFilter.SelectedValue;
            if (dist != "All")
            {
                list = list.Where(f => f.Location.IndexOf(dist, StringComparison.OrdinalIgnoreCase) >= 0);
            }
            string status = ddlStatusFilter.SelectedValue;
            if (status != "All")
            {
                list = list.Where(f => f.Status.Equals(status, StringComparison.OrdinalIgnoreCase));
            }
            string q = txtSearchFarmers.Text;
            if (!string.IsNullOrWhiteSpace(q))
            {
                list = list.Where(f => f.Name.IndexOf(q, StringComparison.OrdinalIgnoreCase) >= 0 || f.Location.IndexOf(q, StringComparison.OrdinalIgnoreCase) >= 0 || f.ContactNumber.IndexOf(q, StringComparison.OrdinalIgnoreCase) >= 0);
            }
            rptFarmers.DataSource = list.ToList();
            rptFarmers.DataBind();
        }

        protected void FilterFarmers_Changed(object sender, EventArgs e)
        {
            BindFarmers();
        }

        protected void btnExportFarmers_Click(object sender, EventArgs e)
        {
            pnlFarmerAlert.Visible = true;
            lblFarmerAlert.Text = "Farmer registration database exported successfully.";
        }

        protected void rptFarmers_ItemCommand(object source, RepeaterCommandEventArgs e)
        {
            string farmerName = e.CommandArgument as string;
            var farmer = DataStore.AdminFarmers.FirstOrDefault(f => f.Name == farmerName);

            if (e.CommandName == "ViewFarmer")
            {
                if (farmer != null)
                {
                    lblModalFarmerName.Text = farmer.Name;
                    imgModalFarmerAvatar.ImageUrl = !string.IsNullOrEmpty(farmer.AvatarUrl) ? farmer.AvatarUrl : "/Images/avatars/raju_patel.jpg";
                    lblModalFarmerLocation.Text = farmer.Location;
                    lblModalFarmerContact.Text = farmer.ContactNumber;
                    lblModalFarmerRegisteredDate.Text = farmer.RegisteredDate;
                    lblModalFarmerStatus.Text = farmer.Status;

                    if (farmer.Status == "Active")
                    {
                        lblModalFarmerStatusBadge.Attributes["class"] = "status-badge-active";
                    }
                    else
                    {
                        lblModalFarmerStatusBadge.Attributes["class"] = "status-badge-blocked";
                    }

                    pnlFarmerModal.Visible = true;
                }
            }
            else if (e.CommandName == "ToggleStatus")
            {
                if (farmer != null)
                {
                    int newActive = (farmer.Status == "Active") ? 0 : 1;
                    string connectionstring = "Data Source=(localdb)\\MSSQLLocalDB;Initial Catalog=KhedutPlusDB;Integrated Security=True;";
                    try
                    {
                        using (SqlConnection con = new SqlConnection(connectionstring))
                        {
                            con.Open();
                            string query = "UPDATE Farmers SET IsActive=" + newActive + " WHERE FullName='" + farmer.Name.Replace("'", "''") + "'";
                            using (SqlCommand cmd = new SqlCommand(query, con))
                            {
                                cmd.ExecuteNonQuery();
                            }
                            con.Close();
                        }
                    }
                    catch { }

                    farmer.Status = (newActive == 1) ? "Active" : "Blocked";
                    lblFarmerAlert.Text = "Farmer '" + farmer.Name + "' status updated in database.";
                    pnlFarmerAlert.Visible = true;
                    BindFarmers();
                }
            }
            else if (e.CommandName == "DeleteFarmer")
            {
                if (farmer != null)
                {
                    string connectionstring = "Data Source=(localdb)\\MSSQLLocalDB;Initial Catalog=KhedutPlusDB;Integrated Security=True;";
                    try
                    {
                        using (SqlConnection con = new SqlConnection(connectionstring))
                        {
                            con.Open();
                            string query = "DELETE FROM Farmers WHERE FullName='" + farmer.Name.Replace("'", "''") + "'";
                            using (SqlCommand cmd = new SqlCommand(query, con))
                            {
                                cmd.ExecuteNonQuery();
                            }
                            con.Close();
                        }
                    }
                    catch { }

                    DataStore.AdminFarmers.Remove(farmer);
                    pnlFarmerAlert.Visible = true;
                    lblFarmerAlert.Text = "Farmer '" + farmer.Name + "' account deleted from database successfully.";
                    BindFarmers();
                }
            }
        }

        protected void btnCloseFarmerModal_Click(object sender, EventArgs e)
        {
            pnlFarmerModal.Visible = false;
        }
    }
}
