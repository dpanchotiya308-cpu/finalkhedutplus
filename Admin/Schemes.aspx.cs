using System;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web.UI;
using System.Web.UI.WebControls;
using KhedutPlus.Models;

namespace KhedutPlus.Admin
{
    public partial class Schemes : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                DataStore.LoadFromDatabase();
                BindGrid();
            }
        }

        private void BindGrid()
        {
            var list = DataStore.Schemes.AsQueryable();

            string search = (txtSearchSchemesAdmin.Text ?? "").Trim().ToLower();
            if (!string.IsNullOrEmpty(search))
            {
                list = list.Where(s => (s.Name != null && s.Name.ToLower().Contains(search)) ||
                                       (s.Ministry != null && s.Ministry.ToLower().Contains(search)) ||
                                       (s.Category != null && s.Category.ToLower().Contains(search)));
            }

            string cat = ddlAdminCategoryFilter.SelectedValue;
            if (cat != "All")
            {
                list = list.Where(s => s.Category != null && s.Category.Equals(cat, StringComparison.OrdinalIgnoreCase));
            }

            rptAdminSchemes.DataSource = list.ToList();
            rptAdminSchemes.DataBind();
        }

        protected void FilterSchemesAdmin_Changed(object sender, EventArgs e)
        {
            BindGrid();
        }

        protected void btnAddScheme_Click(object sender, EventArgs e)
        {
            lblModalTitle.Text = "Add Government Scheme";
            hfEditId.Value = "";
            txtSchemeTitle.Text = "";
            txtMinistry.Text = "Ministry of Agriculture";
            ddlCategory.SelectedIndex = 0;
            txtSubsidyPercentage.Text = "";
            txtEligibility.Text = "";
            txtRequiredDocuments.Text = "";
            txtApplyUrl.Text = "https://ikhedut.gujarat.gov.in";
            ddlStatus.SelectedIndex = 0;
            txtDescription.Text = "";

            pnlModal.Visible = true;
        }

        protected void rptAdminSchemes_ItemCommand(object source, RepeaterCommandEventArgs e)
        {
            string id = e.CommandArgument as string;

            if (e.CommandName == "EditItem")
            {
                var item = DataStore.Schemes.FirstOrDefault(s => s.Id == id);
                if (item != null)
                {
                    lblModalTitle.Text = "Edit Government Scheme - " + item.Name;
                    hfEditId.Value = item.Id;
                    txtSchemeTitle.Text = item.Name;
                    txtMinistry.Text = item.Ministry;
                    if (ddlCategory.Items.FindByValue(item.Category) != null)
                    {
                        ddlCategory.SelectedValue = item.Category;
                    }
                    txtSubsidyPercentage.Text = item.BenefitBadge;
                    txtEligibility.Text = item.Eligibility;
                    txtRequiredDocuments.Text = item.RequiredDocuments;
                    txtApplyUrl.Text = item.PortalUrl;
                    if (ddlStatus.Items.FindByValue(item.Status) != null)
                    {
                        ddlStatus.SelectedValue = item.Status;
                    }
                    txtDescription.Text = item.Description;

                    pnlModal.Visible = true;
                }
            }
            else if (e.CommandName == "DeleteItem")
            {
                var item = DataStore.Schemes.FirstOrDefault(s => s.Id == id);
                if (item != null)
                {
                    string connectionstring = "Data Source=(localdb)\\MSSQLLocalDB;Initial Catalog=KhedutPlusDB;Integrated Security=True;";
                    SqlConnection con = new SqlConnection(connectionstring);
                    con.Open();
                    string query = "DELETE FROM Schemes WHERE Code='" + id.Replace("'", "''") + "' OR Name='" + item.Name.Replace("'", "''") + "'";
                    SqlCommand cmd = new SqlCommand(query, con);
                    cmd.ExecuteNonQuery();
                    con.Close();

                    DataStore.LoadFromDatabase();
                    pnlFeedback.Visible = true;
                    lblFeedback.Text = "Government scheme '" + item.Name + "' deleted successfully!";
                    BindGrid();
                }
            }
        }

        protected void btnSave_Click(object sender, EventArgs e)
        {
            string editId = hfEditId.Value;
            if (string.IsNullOrEmpty(txtSchemeTitle.Text.Trim()))
            {
                return;
            }

            if (string.IsNullOrEmpty(editId))
            {
                // New item
                string newId = txtSchemeTitle.Text.Trim().ToLower().Replace(" ", "-");
                string portalUrl = string.IsNullOrEmpty(txtApplyUrl.Text.Trim()) ? "https://ikhedut.gujarat.gov.in" : txtApplyUrl.Text.Trim();

                string connectionstring = "Data Source=(localdb)\\MSSQLLocalDB;Initial Catalog=KhedutPlusDB;Integrated Security=True;";
                SqlConnection con = new SqlConnection(connectionstring);
                con.Open();
                string query = "INSERT INTO Schemes (Name, Ministry, Category, BenefitBadge, Description, Eligibility, RequiredDocuments, HowToApply, PortalUrl, PortalName, Deadline, Status, ActiveApps, FundsAllocated, Icon, Code, CreatedAt) VALUES ('" +
                    txtSchemeTitle.Text.Trim().Replace("'", "''") + "', '" +
                    txtMinistry.Text.Trim().Replace("'", "''") + "', '" +
                    ddlCategory.SelectedValue.Replace("'", "''") + "', '" +
                    txtSubsidyPercentage.Text.Trim().Replace("'", "''") + "', '" +
                    txtDescription.Text.Trim().Replace("'", "''") + "', '" +
                    txtEligibility.Text.Trim().Replace("'", "''") + "', '" +
                    txtRequiredDocuments.Text.Trim().Replace("'", "''") + "', 'Online via iKhedut Portal', '" +
                    portalUrl.Replace("'", "''") + "', 'iKhedut Portal', '31 Dec 2026', '" +
                    ddlStatus.SelectedValue.Replace("'", "''") + "', '12,450', '₹500 Cr', '🏛️', '" + newId + "', GETDATE())";
                SqlCommand cmd = new SqlCommand(query, con);
                cmd.ExecuteNonQuery();
                con.Close();

                DataStore.LoadFromDatabase();
                pnlFeedback.Visible = true;
                lblFeedback.Text = "Government scheme '" + txtSchemeTitle.Text.Trim() + "' created successfully!";
            }
            else
            {
                // Edit existing
                string connectionstring = "Data Source=(localdb)\\MSSQLLocalDB;Initial Catalog=KhedutPlusDB;Integrated Security=True;";
                SqlConnection con = new SqlConnection(connectionstring);
                con.Open();
                string query = "UPDATE Schemes SET Name='" + txtSchemeTitle.Text.Trim().Replace("'", "''") +
                    "', Ministry='" + txtMinistry.Text.Trim().Replace("'", "''") +
                    "', Category='" + ddlCategory.SelectedValue.Replace("'", "''") +
                    "', BenefitBadge='" + txtSubsidyPercentage.Text.Trim().Replace("'", "''") +
                    "', Description='" + txtDescription.Text.Trim().Replace("'", "''") +
                    "', Eligibility='" + txtEligibility.Text.Trim().Replace("'", "''") +
                    "', RequiredDocuments='" + txtRequiredDocuments.Text.Trim().Replace("'", "''") +
                    "', PortalUrl='" + txtApplyUrl.Text.Trim().Replace("'", "''") +
                    "', Status='" + ddlStatus.SelectedValue.Replace("'", "''") +
                    "' WHERE Code='" + editId.Replace("'", "''") + "' OR Name='" + txtSchemeTitle.Text.Trim().Replace("'", "''") + "'";
                SqlCommand cmd = new SqlCommand(query, con);
                cmd.ExecuteNonQuery();
                con.Close();

                DataStore.LoadFromDatabase();
                pnlFeedback.Visible = true;
                lblFeedback.Text = "Government scheme '" + txtSchemeTitle.Text.Trim() + "' updated successfully!";
            }

            pnlModal.Visible = false;
            BindGrid();
        }

        protected void btnCancel_Click(object sender, EventArgs e)
        {
            pnlModal.Visible = false;
        }
    }
}
