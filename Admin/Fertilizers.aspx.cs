using System;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web.UI;
using System.Web.UI.WebControls;
using KhedutPlus.Models;

namespace KhedutPlus.Admin
{
    public partial class Fertilizers : System.Web.UI.Page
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
            var list = DataStore.Fertilizers.AsQueryable();

            string search = (txtSearch.Text ?? "").Trim().ToLower();
            if (!string.IsNullOrEmpty(search))
            {
                list = list.Where(f => (f.Name != null && f.Name.ToLower().Contains(search)) ||
                                       (f.Sku != null && f.Sku.ToLower().Contains(search)) ||
                                       (f.Category != null && f.Category.ToLower().Contains(search)));
            }

            string cat = ddlCategoryFilter.SelectedValue;
            if (cat != "All")
            {
                list = list.Where(f => f.Category != null && f.Category.Equals(cat, StringComparison.OrdinalIgnoreCase));
            }

            rptFertilizers.DataSource = list.ToList();
            rptFertilizers.DataBind();
        }

        protected void Filter_Changed(object sender, EventArgs e)
        {
            BindGrid();
        }

        protected void btnAddFertilizer_Click(object sender, EventArgs e)
        {
            lblModalTitle.Text = "Add Fertilizer";
            hfEditId.Value = "";
            txtFertName.Text = "";
            txtSku.Text = "FERT-" + Guid.NewGuid().ToString().Substring(0, 5).ToUpper();
            ddlCategory.SelectedIndex = 0;
            txtNpkRatio.Text = "";
            txtPrice.Text = "0.00";
            txtKeyFeature1.Text = "";
            txtKeyFeature2.Text = "";
            txtRecommendedDosage.Text = "";
            txtApplicationMethod.Text = "";
            txtSuitableCrops.Text = "";
            txtSafetyTips.Text = "";
            txtImageUrl.Text = "/Images/fertilizers/urea.jpg";
            txtDescription.Text = "";

            pnlModal.Visible = true;
        }

        protected void rptFertilizers_ItemCommand(object source, RepeaterCommandEventArgs e)
        {
            string id = e.CommandArgument as string;

            if (e.CommandName == "EditItem")
            {
                var item = DataStore.Fertilizers.FirstOrDefault(f => f.Id == id);
                if (item != null)
                {
                    lblModalTitle.Text = "Edit Fertilizer - " + item.Name;
                    hfEditId.Value = item.Id;
                    txtFertName.Text = item.Name;
                    txtSku.Text = item.Sku;
                    if (ddlCategory.Items.FindByValue(item.Category) != null)
                    {
                        ddlCategory.SelectedValue = item.Category;
                    }
                    txtNpkRatio.Text = item.NpkRatio;
                    txtPrice.Text = item.Price.ToString("F2");
                    txtKeyFeature1.Text = item.KeyFeature1;
                    txtKeyFeature2.Text = item.KeyFeature2;
                    txtRecommendedDosage.Text = item.RecommendedDosage;
                    txtApplicationMethod.Text = item.ApplicationMethod;
                    txtSuitableCrops.Text = item.SuitableCrops;
                    txtSafetyTips.Text = item.SafetyTips;
                    txtImageUrl.Text = item.ImageUrl;
                    txtDescription.Text = item.Description;

                    pnlModal.Visible = true;
                }
            }
            else if (e.CommandName == "DeleteItem")
            {
                var item = DataStore.Fertilizers.FirstOrDefault(f => f.Id == id);
                if (item != null)
                {
                    string connectionstring = "Data Source=(localdb)\\MSSQLLocalDB;Initial Catalog=KhedutPlusDB;Integrated Security=True;";
                    SqlConnection con = new SqlConnection(connectionstring);
                    con.Open();
                    string query = "DELETE FROM Fertilizers WHERE Code='" + id.Replace("'", "''") + "' OR Name='" + item.Name.Replace("'", "''") + "'";
                    SqlCommand cmd = new SqlCommand(query, con);
                    cmd.ExecuteNonQuery();
                    con.Close();

                    DataStore.LoadFromDatabase();
                    pnlFeedback.Visible = true;
                    lblFeedback.Text = "Fertilizer '" + item.Name + "' deleted successfully!";
                    BindGrid();
                }
            }
        }

        protected void btnSave_Click(object sender, EventArgs e)
        {
            string editId = hfEditId.Value;
            if (string.IsNullOrEmpty(txtFertName.Text.Trim()))
            {
                return;
            }

            decimal price = 0;
            decimal.TryParse(txtPrice.Text.Trim(), out price);

            if (string.IsNullOrEmpty(editId))
            {
                // New item
                string newId = txtFertName.Text.Trim().ToLower().Replace(" ", "-");
                string sku = string.IsNullOrEmpty(txtSku.Text.Trim()) ? "FERT-" + newId.ToUpper() : txtSku.Text.Trim();
                string img = string.IsNullOrEmpty(txtImageUrl.Text.Trim()) ? "/Images/fertilizers/urea.jpg" : txtImageUrl.Text.Trim();

                string connectionstring = "Data Source=(localdb)\\MSSQLLocalDB;Initial Catalog=KhedutPlusDB;Integrated Security=True;";
                SqlConnection con = new SqlConnection(connectionstring);
                con.Open();
                string query = "INSERT INTO Fertilizers (Name, Sku, Category, NpkRatio, Price, KeyFeature1, KeyFeature2, RecommendedDosage, ApplicationMethod, SuitableCrops, SafetyTips, ImageUrl, Description, StockCurrent, StockMax, Status, Code, CreatedAt) VALUES ('" +
                    txtFertName.Text.Trim().Replace("'", "''") + "', '" +
                    sku.Replace("'", "''") + "', '" +
                    ddlCategory.SelectedValue.Replace("'", "''") + "', '" +
                    txtNpkRatio.Text.Trim().Replace("'", "''") + "', " +
                    price + ", '" +
                    txtKeyFeature1.Text.Trim().Replace("'", "''") + "', '" +
                    txtKeyFeature2.Text.Trim().Replace("'", "''") + "', '" +
                    txtRecommendedDosage.Text.Trim().Replace("'", "''") + "', '" +
                    txtApplicationMethod.Text.Trim().Replace("'", "''") + "', '" +
                    txtSuitableCrops.Text.Trim().Replace("'", "''") + "', '" +
                    txtSafetyTips.Text.Trim().Replace("'", "''") + "', '" +
                    img.Replace("'", "''") + "', '" +
                    txtDescription.Text.Trim().Replace("'", "''") + "', 100, 200, 'In Stock', '" + newId + "', GETDATE())";
                SqlCommand cmd = new SqlCommand(query, con);
                cmd.ExecuteNonQuery();
                con.Close();

                DataStore.LoadFromDatabase();
                pnlFeedback.Visible = true;
                lblFeedback.Text = "Fertilizer '" + txtFertName.Text.Trim() + "' created successfully!";
            }
            else
            {
                // Edit existing
                string connectionstring = "Data Source=(localdb)\\MSSQLLocalDB;Initial Catalog=KhedutPlusDB;Integrated Security=True;";
                SqlConnection con = new SqlConnection(connectionstring);
                con.Open();
                string query = "UPDATE Fertilizers SET Name='" + txtFertName.Text.Trim().Replace("'", "''") +
                    "', Sku='" + txtSku.Text.Trim().Replace("'", "''") +
                    "', Category='" + ddlCategory.SelectedValue.Replace("'", "''") +
                    "', NpkRatio='" + txtNpkRatio.Text.Trim().Replace("'", "''") +
                    "', Price=" + price +
                    ", KeyFeature1='" + txtKeyFeature1.Text.Trim().Replace("'", "''") +
                    "', KeyFeature2='" + txtKeyFeature2.Text.Trim().Replace("'", "''") +
                    "', RecommendedDosage='" + txtRecommendedDosage.Text.Trim().Replace("'", "''") +
                    "', ApplicationMethod='" + txtApplicationMethod.Text.Trim().Replace("'", "''") +
                    "', SuitableCrops='" + txtSuitableCrops.Text.Trim().Replace("'", "''") +
                    "', SafetyTips='" + txtSafetyTips.Text.Trim().Replace("'", "''") +
                    "', ImageUrl='" + txtImageUrl.Text.Trim().Replace("'", "''") +
                    "', Description='" + txtDescription.Text.Trim().Replace("'", "''") +
                    "' WHERE Code='" + editId.Replace("'", "''") + "' OR Name='" + txtFertName.Text.Trim().Replace("'", "''") + "'";
                SqlCommand cmd = new SqlCommand(query, con);
                cmd.ExecuteNonQuery();
                con.Close();

                DataStore.LoadFromDatabase();
                pnlFeedback.Visible = true;
                lblFeedback.Text = "Fertilizer '" + txtFertName.Text.Trim() + "' updated successfully!";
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
