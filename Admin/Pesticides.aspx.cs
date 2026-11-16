using System;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web.UI;
using System.Web.UI.WebControls;
using KhedutPlus.Models;

namespace KhedutPlus.Admin
{
    public partial class Pesticides : System.Web.UI.Page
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
            var list = DataStore.Pesticides.AsQueryable();

            string search = (txtSearch.Text ?? "").Trim().ToLower();
            if (!string.IsNullOrEmpty(search))
            {
                list = list.Where(p => (p.Name != null && p.Name.ToLower().Contains(search)) ||
                                       (p.Targets != null && p.Targets.ToLower().Contains(search)) ||
                                       (p.Category != null && p.Category.ToLower().Contains(search)));
            }

            string cat = ddlTypeFilter.SelectedValue;
            if (cat != "All")
            {
                list = list.Where(p => p.Category != null && p.Category.Equals(cat, StringComparison.OrdinalIgnoreCase));
            }

            rptPesticides.DataSource = list.ToList();
            rptPesticides.DataBind();
        }

        protected void Filter_Changed(object sender, EventArgs e)
        {
            BindGrid();
        }

        public string GetToxicityCss(string tox)
        {
            if (string.IsNullOrEmpty(tox)) return "toxicity-moderate";
            tox = tox.ToLower();
            if (tox.Contains("high")) return "toxicity-high";
            if (tox.Contains("safe") || tox.Contains("organic")) return "toxicity-safe";
            return "toxicity-moderate";
        }

        protected void btnAddPesticide_Click(object sender, EventArgs e)
        {
            lblModalTitle.Text = "Add Pesticide";
            hfEditId.Value = "";
            txtPestName.Text = "";
            txtSku.Text = "PEST-" + Guid.NewGuid().ToString().Substring(0, 5).ToUpper();
            ddlCategory.SelectedIndex = 0;
            ddlToxicityLevel.SelectedIndex = 0;
            txtTargets.Text = "";
            txtDosage.Text = "";
            txtApplicationMethod.Text = "";
            txtSuitableCrops.Text = "";
            txtSafetyPrecautions.Text = "";
            txtAntidoteFirstAid.Text = "";
            txtImageUrl.Text = "/Images/pesticides/chlorpyrifos.jpg";
            ddlStatus.SelectedIndex = 0;
            txtDescription.Text = "";

            pnlModal.Visible = true;
        }

        protected void rptPesticides_ItemCommand(object source, RepeaterCommandEventArgs e)
        {
            string id = e.CommandArgument as string;

            if (e.CommandName == "EditItem")
            {
                var item = DataStore.Pesticides.FirstOrDefault(p => p.Id == id);
                if (item != null)
                {
                    lblModalTitle.Text = "Edit Pesticide - " + item.Name;
                    hfEditId.Value = item.Id;
                    txtPestName.Text = item.Name;
                    txtSku.Text = item.Sku;
                    if (ddlCategory.Items.FindByValue(item.Category) != null)
                    {
                        ddlCategory.SelectedValue = item.Category;
                    }
                    if (ddlToxicityLevel.Items.FindByValue(item.ToxicityLevel) != null)
                    {
                        ddlToxicityLevel.SelectedValue = item.ToxicityLevel;
                    }
                    txtTargets.Text = item.Targets;
                    txtDosage.Text = item.Dosage;
                    txtApplicationMethod.Text = item.ApplicationMethod;
                    txtSuitableCrops.Text = item.SuitableCrops;
                    txtSafetyPrecautions.Text = item.SafetyPrecautions;
                    txtAntidoteFirstAid.Text = item.AntidoteFirstAid;
                    txtImageUrl.Text = item.ImageUrl;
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
                var item = DataStore.Pesticides.FirstOrDefault(p => p.Id == id);
                if (item != null)
                {
                    string connectionstring = "Data Source=(localdb)\\MSSQLLocalDB;Initial Catalog=KhedutPlusDB;Integrated Security=True;";
                    SqlConnection con = new SqlConnection(connectionstring);
                    con.Open();
                    string query = "DELETE FROM Pesticides WHERE Code='" + id.Replace("'", "''") + "' OR Name='" + item.Name.Replace("'", "''") + "'";
                    SqlCommand cmd = new SqlCommand(query, con);
                    cmd.ExecuteNonQuery();
                    con.Close();

                    DataStore.LoadFromDatabase();
                    pnlFeedback.Visible = true;
                    lblFeedback.Text = "Pesticide '" + item.Name + "' deleted successfully!";
                    BindGrid();
                }
            }
        }

        protected void btnSave_Click(object sender, EventArgs e)
        {
            string editId = hfEditId.Value;
            if (string.IsNullOrEmpty(txtPestName.Text.Trim()))
            {
                return;
            }

            if (string.IsNullOrEmpty(editId))
            {
                // New item
                string newId = txtPestName.Text.Trim().ToLower().Replace(" ", "-");
                string sku = string.IsNullOrEmpty(txtSku.Text.Trim()) ? "PEST-" + newId.ToUpper() : txtSku.Text.Trim();
                string img = string.IsNullOrEmpty(txtImageUrl.Text.Trim()) ? "/Images/pesticides/chlorpyrifos.jpg" : txtImageUrl.Text.Trim();

                string connectionstring = "Data Source=(localdb)\\MSSQLLocalDB;Initial Catalog=KhedutPlusDB;Integrated Security=True;";
                SqlConnection con = new SqlConnection(connectionstring);
                con.Open();
                string query = "INSERT INTO Pesticides (Name, Sku, Category, ToxicityLevel, Targets, Dosage, ApplicationMethod, SuitableCrops, SafetyPrecautions, AntidoteFirstAid, ImageUrl, Status, Description, StockLevel, Code, CreatedAt) VALUES ('" +
                    txtPestName.Text.Trim().Replace("'", "''") + "', '" +
                    sku.Replace("'", "''") + "', '" +
                    ddlCategory.SelectedValue.Replace("'", "''") + "', '" +
                    ddlToxicityLevel.SelectedValue.Replace("'", "''") + "', '" +
                    txtTargets.Text.Trim().Replace("'", "''") + "', '" +
                    txtDosage.Text.Trim().Replace("'", "''") + "', '" +
                    txtApplicationMethod.Text.Trim().Replace("'", "''") + "', '" +
                    txtSuitableCrops.Text.Trim().Replace("'", "''") + "', '" +
                    txtSafetyPrecautions.Text.Trim().Replace("'", "''") + "', '" +
                    txtAntidoteFirstAid.Text.Trim().Replace("'", "''") + "', '" +
                    img.Replace("'", "''") + "', '" +
                    ddlStatus.SelectedValue.Replace("'", "''") + "', '" +
                    txtDescription.Text.Trim().Replace("'", "''") + "', '100 In Stock', '" + newId + "', GETDATE())";
                SqlCommand cmd = new SqlCommand(query, con);
                cmd.ExecuteNonQuery();
                con.Close();

                DataStore.LoadFromDatabase();
                pnlFeedback.Visible = true;
                lblFeedback.Text = "Pesticide '" + txtPestName.Text.Trim() + "' created successfully!";
            }
            else
            {
                // Edit existing
                string connectionstring = "Data Source=(localdb)\\MSSQLLocalDB;Initial Catalog=KhedutPlusDB;Integrated Security=True;";
                SqlConnection con = new SqlConnection(connectionstring);
                con.Open();
                string query = "UPDATE Pesticides SET Name='" + txtPestName.Text.Trim().Replace("'", "''") +
                    "', Sku='" + txtSku.Text.Trim().Replace("'", "''") +
                    "', Category='" + ddlCategory.SelectedValue.Replace("'", "''") +
                    "', ToxicityLevel='" + ddlToxicityLevel.SelectedValue.Replace("'", "''") +
                    "', Targets='" + txtTargets.Text.Trim().Replace("'", "''") +
                    "', Dosage='" + txtDosage.Text.Trim().Replace("'", "''") +
                    "', ApplicationMethod='" + txtApplicationMethod.Text.Trim().Replace("'", "''") +
                    "', SuitableCrops='" + txtSuitableCrops.Text.Trim().Replace("'", "''") +
                    "', SafetyPrecautions='" + txtSafetyPrecautions.Text.Trim().Replace("'", "''") +
                    "', AntidoteFirstAid='" + txtAntidoteFirstAid.Text.Trim().Replace("'", "''") +
                    "', ImageUrl='" + txtImageUrl.Text.Trim().Replace("'", "''") +
                    "', Status='" + ddlStatus.SelectedValue.Replace("'", "''") +
                    "', Description='" + txtDescription.Text.Trim().Replace("'", "''") +
                    "' WHERE Code='" + editId.Replace("'", "''") + "' OR Name='" + txtPestName.Text.Trim().Replace("'", "''") + "'";
                SqlCommand cmd = new SqlCommand(query, con);
                cmd.ExecuteNonQuery();
                con.Close();

                DataStore.LoadFromDatabase();
                pnlFeedback.Visible = true;
                lblFeedback.Text = "Pesticide '" + txtPestName.Text.Trim() + "' updated successfully!";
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
