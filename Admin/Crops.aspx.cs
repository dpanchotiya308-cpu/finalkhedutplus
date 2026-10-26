using System;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web.UI;
using System.Web.UI.WebControls;
using KhedutPlus.Models;

namespace KhedutPlus.Admin
{
    public partial class Crops : System.Web.UI.Page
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
            var crops = DataStore.Crops.AsQueryable();

            string search = (txtSearch.Text ?? "").Trim().ToLower();
            if (!string.IsNullOrEmpty(search))
            {
                crops = crops.Where(c => (c.Name != null && c.Name.ToLower().Contains(search)) ||
                                         (c.LocalName != null && c.LocalName.ToLower().Contains(search)) ||
                                         (c.Category != null && c.Category.ToLower().Contains(search)));
            }

            string cat = ddlCategoryFilter.SelectedValue;
            if (cat != "All")
            {
                crops = crops.Where(c => c.Category != null && (c.Category.Equals(cat, StringComparison.OrdinalIgnoreCase) || c.Category.IndexOf(cat, StringComparison.OrdinalIgnoreCase) >= 0 || cat.IndexOf(c.Category, StringComparison.OrdinalIgnoreCase) >= 0));
            }

            rptCrops.DataSource = crops.ToList();
            rptCrops.DataBind();
        }

        protected void Filter_Changed(object sender, EventArgs e)
        {
            BindGrid();
        }

        protected void btnAddCrop_Click(object sender, EventArgs e)
        {
            lblModalTitle.Text = "Add New Crop";
            hfEditCropId.Value = "";
            txtCropName.Text = "";
            txtLocalName.Text = "";
            txtScientificName.Text = "";
            ddlCropCategory.SelectedIndex = 0;
            txtDuration.Text = "";
            txtAvgYield.Text = "";
            txtMarketRate.Text = "";
            txtClimate.Text = "";
            txtSowingSeason.Text = "";
            txtWater.Text = "";
            txtSoil.Text = "";
            txtImageUrl.Text = "/Images/crops/wheat_banner.jpg";
            txtDescription.Text = "";

            pnlModal.Visible = true;
        }

        protected void rptCrops_ItemCommand(object source, RepeaterCommandEventArgs e)
        {
            string cropId = e.CommandArgument as string;

            if (e.CommandName == "EditItem")
            {
                var crop = DataStore.Crops.FirstOrDefault(c => c.Id == cropId || (c.Name != null && c.Name.Equals(cropId, StringComparison.OrdinalIgnoreCase)));
                if (crop != null)
                {
                    lblModalTitle.Text = "Edit Crop - " + crop.Name;
                    hfEditCropId.Value = crop.Id;
                    txtCropName.Text = crop.Name;
                    txtLocalName.Text = crop.LocalName;
                    txtScientificName.Text = crop.ScientificName;

                    var matchItem = ddlCropCategory.Items.FindByValue(crop.Category);
                    if (matchItem != null)
                    {
                        ddlCropCategory.SelectedValue = matchItem.Value;
                    }
                    else
                    {
                        foreach (ListItem li in ddlCropCategory.Items)
                        {
                            if (crop.Category != null && (crop.Category.IndexOf(li.Value, StringComparison.OrdinalIgnoreCase) >= 0 || li.Value.IndexOf(crop.Category, StringComparison.OrdinalIgnoreCase) >= 0))
                            {
                                ddlCropCategory.SelectedValue = li.Value;
                                break;
                            }
                        }
                    }

                    txtDuration.Text = crop.Duration;
                    txtAvgYield.Text = crop.AvgYield;
                    txtMarketRate.Text = crop.MarketRate;
                    txtClimate.Text = crop.Climate;
                    txtSowingSeason.Text = crop.SowingSeason;
                    txtWater.Text = crop.Water;
                    txtSoil.Text = crop.Soil;
                    txtImageUrl.Text = crop.ImageUrl;
                    txtDescription.Text = crop.Description;

                    pnlModal.Visible = true;
                }
            }
            else if (e.CommandName == "DeleteItem")
            {
                var crop = DataStore.Crops.FirstOrDefault(c => c.Id == cropId || (c.Name != null && c.Name.Equals(cropId, StringComparison.OrdinalIgnoreCase)));
                if (crop != null)
                {
                    string connectionstring = "Data Source=(localdb)\\MSSQLLocalDB;Initial Catalog=KhedutPlusDB;Integrated Security=True;";
                    using (SqlConnection con = new SqlConnection(connectionstring))
                    {
                        con.Open();
                        string query = "DELETE FROM Crops WHERE Code = @Code OR Name = @Name";
                        using (SqlCommand cmd = new SqlCommand(query, con))
                        {
                            cmd.Parameters.AddWithValue("@Code", cropId);
                            cmd.Parameters.AddWithValue("@Name", crop.Name);
                            cmd.ExecuteNonQuery();
                        }
                        con.Close();
                    }

                    DataStore.LoadFromDatabase();
                    pnlFeedback.Visible = true;
                    lblFeedback.Text = "Crop '" + crop.Name + "' deleted successfully!";
                    BindGrid();
                }
            }
        }

        protected void btnSave_Click(object sender, EventArgs e)
        {
            string editId = hfEditCropId.Value;
            if (string.IsNullOrEmpty(txtCropName.Text.Trim()))
            {
                return;
            }

            string connectionstring = "Data Source=(localdb)\\MSSQLLocalDB;Initial Catalog=KhedutPlusDB;Integrated Security=True;";

            if (string.IsNullOrEmpty(editId))
            {
                // New Crop
                string newId = txtCropName.Text.Trim().ToLower().Replace(" ", "-");
                string img = string.IsNullOrEmpty(txtImageUrl.Text.Trim()) ? "/Images/crops/wheat_banner.jpg" : txtImageUrl.Text.Trim();

                using (SqlConnection con = new SqlConnection(connectionstring))
                {
                    con.Open();
                    string query = @"INSERT INTO Crops (Name, LocalName, ScientificName, Category, Duration, AvgYield, MarketRate, Climate, SowingSeason, WaterReq, Soil, ImageUrl, Description, Code, CreatedAt, IsActive) 
                                     VALUES (@Name, @LocalName, @ScientificName, @Category, @Duration, @AvgYield, @MarketRate, @Climate, @SowingSeason, @WaterReq, @Soil, @ImageUrl, @Description, @Code, GETDATE(), 1)";
                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        cmd.Parameters.AddWithValue("@Name", txtCropName.Text.Trim());
                        cmd.Parameters.AddWithValue("@LocalName", txtLocalName.Text.Trim());
                        cmd.Parameters.AddWithValue("@ScientificName", txtScientificName.Text.Trim());
                        cmd.Parameters.AddWithValue("@Category", ddlCropCategory.SelectedValue);
                        cmd.Parameters.AddWithValue("@Duration", txtDuration.Text.Trim());
                        cmd.Parameters.AddWithValue("@AvgYield", txtAvgYield.Text.Trim());
                        cmd.Parameters.AddWithValue("@MarketRate", txtMarketRate.Text.Trim());
                        cmd.Parameters.AddWithValue("@Climate", txtClimate.Text.Trim());
                        cmd.Parameters.AddWithValue("@SowingSeason", txtSowingSeason.Text.Trim());
                        cmd.Parameters.AddWithValue("@WaterReq", txtWater.Text.Trim());
                        cmd.Parameters.AddWithValue("@Soil", txtSoil.Text.Trim());
                        cmd.Parameters.AddWithValue("@ImageUrl", img);
                        cmd.Parameters.AddWithValue("@Description", txtDescription.Text.Trim());
                        cmd.Parameters.AddWithValue("@Code", newId);
                        cmd.ExecuteNonQuery();
                    }
                    con.Close();
                }

                DataStore.LoadFromDatabase();
                pnlFeedback.Visible = true;
                lblFeedback.Text = "New crop '" + txtCropName.Text.Trim() + "' created successfully!";
            }
            else
            {
                // Edit existing crop
                using (SqlConnection con = new SqlConnection(connectionstring))
                {
                    con.Open();
                    string query = @"UPDATE Crops SET 
                                        Name = @Name, 
                                        LocalName = @LocalName, 
                                        ScientificName = @ScientificName, 
                                        Category = @Category, 
                                        Duration = @Duration, 
                                        AvgYield = @AvgYield, 
                                        MarketRate = @MarketRate, 
                                        Climate = @Climate, 
                                        SowingSeason = @SowingSeason, 
                                        WaterReq = @WaterReq, 
                                        Soil = @Soil, 
                                        ImageUrl = @ImageUrl, 
                                        Description = @Description 
                                     WHERE Code = @EditId OR Name = @Name";
                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        cmd.Parameters.AddWithValue("@Name", txtCropName.Text.Trim());
                        cmd.Parameters.AddWithValue("@LocalName", txtLocalName.Text.Trim());
                        cmd.Parameters.AddWithValue("@ScientificName", txtScientificName.Text.Trim());
                        cmd.Parameters.AddWithValue("@Category", ddlCropCategory.SelectedValue);
                        cmd.Parameters.AddWithValue("@Duration", txtDuration.Text.Trim());
                        cmd.Parameters.AddWithValue("@AvgYield", txtAvgYield.Text.Trim());
                        cmd.Parameters.AddWithValue("@MarketRate", txtMarketRate.Text.Trim());
                        cmd.Parameters.AddWithValue("@Climate", txtClimate.Text.Trim());
                        cmd.Parameters.AddWithValue("@SowingSeason", txtSowingSeason.Text.Trim());
                        cmd.Parameters.AddWithValue("@WaterReq", txtWater.Text.Trim());
                        cmd.Parameters.AddWithValue("@Soil", txtSoil.Text.Trim());
                        cmd.Parameters.AddWithValue("@ImageUrl", txtImageUrl.Text.Trim());
                        cmd.Parameters.AddWithValue("@Description", txtDescription.Text.Trim());
                        cmd.Parameters.AddWithValue("@EditId", editId);
                        cmd.ExecuteNonQuery();
                    }
                    con.Close();
                }

                DataStore.LoadFromDatabase();
                pnlFeedback.Visible = true;
                lblFeedback.Text = "Crop '" + txtCropName.Text.Trim() + "' updated successfully!";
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
