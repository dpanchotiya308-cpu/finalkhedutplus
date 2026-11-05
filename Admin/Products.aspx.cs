using System;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web.UI;
using System.Web.UI.WebControls;
using KhedutPlus.Models;

namespace KhedutPlus.Admin
{
    public partial class Products : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                BindGrid();
            }
        }

        private void BindGrid()
        {
            var list = DataStore.ShopProducts.AsQueryable();

            string search = (txtSearchProducts.Text ?? "").Trim().ToLower();
            if (!string.IsNullOrEmpty(search))
            {
                list = list.Where(p => (p.Name != null && p.Name.ToLower().Contains(search)) ||
                                       (p.Sku != null && p.Sku.ToLower().Contains(search)) ||
                                       (p.Category != null && p.Category.ToLower().Contains(search)));
            }

            string cat = ddlCategoryFilter.SelectedValue;
            if (cat != "All")
            {
                list = list.Where(p => p.Category != null && p.Category.Equals(cat, StringComparison.OrdinalIgnoreCase));
            }

            rptAdminProducts.DataSource = list.ToList();
            rptAdminProducts.DataBind();
        }

        protected void FilterProducts_Changed(object sender, EventArgs e)
        {
            BindGrid();
        }

        public string GetStatusBg(string status)
        {
            if (status == "In Stock") return "#dcfce7";
            if (status == "Low Stock") return "#fef9c3";
            return "#fee2e2";
        }

        public string GetStatusColor(string status)
        {
            if (status == "In Stock") return "#166534";
            if (status == "Low Stock") return "#854d0e";
            return "#991b1b";
        }

        protected void btnAddProduct_Click(object sender, EventArgs e)
        {
            lblModalTitle.Text = "Add Product";
            hfEditId.Value = "";
            txtProdName.Text = "";
            txtSku.Text = "PROD-" + Guid.NewGuid().ToString().Substring(0, 5).ToUpper();
            ddlCategory.SelectedIndex = 0;
            txtType.Text = "";
            txtNpkRatio.Text = "";
            txtTargetPest.Text = "";
            txtPrice.Text = "0.00";
            txtStockLevel.Text = "100 Bags";
            ddlStatus.SelectedIndex = 0;
            txtImageUrl.Text = "/Images/products/urea_nitrogen.jpg";
            txtDescription.Text = "";

            pnlModal.Visible = true;
        }

        protected void rptAdminProducts_ItemCommand(object source, RepeaterCommandEventArgs e)
        {
            string sku = e.CommandArgument as string;

            if (e.CommandName == "EditItem")
            {
                var item = DataStore.ShopProducts.FirstOrDefault(p => p.Sku == sku);
                if (item != null)
                {
                    lblModalTitle.Text = "Edit Product - " + item.Name;
                    hfEditId.Value = item.Sku;
                    txtProdName.Text = item.Name;
                    txtSku.Text = item.Sku;
                    if (ddlCategory.Items.FindByValue(item.Category) != null)
                    {
                        ddlCategory.SelectedValue = item.Category;
                    }
                    txtType.Text = item.Type;
                    txtNpkRatio.Text = item.NpkRatio;
                    txtTargetPest.Text = item.TargetPest;
                    txtPrice.Text = item.Price.ToString("F2");
                    txtStockLevel.Text = item.StockLevel;
                    if (ddlStatus.Items.FindByValue(item.Status) != null)
                    {
                        ddlStatus.SelectedValue = item.Status;
                    }
                    txtImageUrl.Text = item.ImageUrl;
                    txtDescription.Text = item.Description;

                    pnlModal.Visible = true;
                }
            }
            else if (e.CommandName == "DeleteItem")
            {
                var item = DataStore.ShopProducts.FirstOrDefault(p => p.Sku == sku);
                if (item != null)
                {
                    string connectionstring = "Data Source=(localdb)\\MSSQLLocalDB;Initial Catalog=KhedutPlusDB;Integrated Security=True;";
                    SqlConnection con = new SqlConnection(connectionstring);
                    con.Open();
                    string query = "DELETE FROM ShopProducts WHERE Sku='" + sku.Replace("'", "''") + "'";
                    SqlCommand cmd = new SqlCommand(query, con);
                    cmd.ExecuteNonQuery();
                    con.Close();

                    DataStore.LoadFromDatabase();
                    pnlFeedback.Visible = true;
                    lblFeedback.Text = "Product '" + item.Name + "' deleted successfully!";
                    BindGrid();
                }
            }
        }

        protected void btnSave_Click(object sender, EventArgs e)
        {
            string editSku = hfEditId.Value;
            if (string.IsNullOrEmpty(txtProdName.Text.Trim()))
            {
                return;
            }

            decimal price = 0;
            decimal.TryParse(txtPrice.Text.Trim(), out price);

            if (string.IsNullOrEmpty(editSku))
            {
                // New item
                string sku = string.IsNullOrEmpty(txtSku.Text.Trim()) ? "PROD-" + Guid.NewGuid().ToString().Substring(0, 5).ToUpper() : txtSku.Text.Trim();
                string img = string.IsNullOrEmpty(txtImageUrl.Text.Trim()) ? "/Images/products/urea_nitrogen.jpg" : txtImageUrl.Text.Trim();

                string connectionstring = "Data Source=(localdb)\\MSSQLLocalDB;Initial Catalog=KhedutPlusDB;Integrated Security=True;";
                SqlConnection con = new SqlConnection(connectionstring);
                con.Open();
                string query = "INSERT INTO ShopProducts (StoreId, Sku, Name, Category, Type, NpkRatio, TargetPest, Price, StockLevel, StockCurrent, StockMax, Status, ImageUrl, Description, CreatedAt, IsActive) VALUES ('kisan-agro', '" +
                    sku.Replace("'", "''") + "', '" +
                    txtProdName.Text.Trim().Replace("'", "''") + "', '" +
                    ddlCategory.SelectedValue.Replace("'", "''") + "', '" +
                    txtType.Text.Trim().Replace("'", "''") + "', '" +
                    txtNpkRatio.Text.Trim().Replace("'", "''") + "', '" +
                    txtTargetPest.Text.Trim().Replace("'", "''") + "', " +
                    price + ", '" +
                    txtStockLevel.Text.Trim().Replace("'", "''") + "', 100, 500, '" +
                    ddlStatus.SelectedValue.Replace("'", "''") + "', '" +
                    img.Replace("'", "''") + "', '" +
                    txtDescription.Text.Trim().Replace("'", "''") + "', GETDATE(), 1)";
                SqlCommand cmd = new SqlCommand(query, con);
                cmd.ExecuteNonQuery();
                con.Close();

                DataStore.LoadFromDatabase();
                pnlFeedback.Visible = true;
                lblFeedback.Text = "Product '" + txtProdName.Text.Trim() + "' created successfully!";
            }
            else
            {
                // Edit existing
                string connectionstring = "Data Source=(localdb)\\MSSQLLocalDB;Initial Catalog=KhedutPlusDB;Integrated Security=True;";
                SqlConnection con = new SqlConnection(connectionstring);
                con.Open();
                string query = "UPDATE ShopProducts SET Name='" + txtProdName.Text.Trim().Replace("'", "''") +
                    "', Sku='" + txtSku.Text.Trim().Replace("'", "''") +
                    "', Category='" + ddlCategory.SelectedValue.Replace("'", "''") +
                    "', Type='" + txtType.Text.Trim().Replace("'", "''") +
                    "', NpkRatio='" + txtNpkRatio.Text.Trim().Replace("'", "''") +
                    "', TargetPest='" + txtTargetPest.Text.Trim().Replace("'", "''") +
                    "', Price=" + price +
                    ", StockLevel='" + txtStockLevel.Text.Trim().Replace("'", "''") +
                    "', Status='" + ddlStatus.SelectedValue.Replace("'", "''") +
                    "', ImageUrl='" + txtImageUrl.Text.Trim().Replace("'", "''") +
                    "', Description='" + txtDescription.Text.Trim().Replace("'", "''") +
                    "' WHERE Sku='" + editSku.Replace("'", "''") + "'";
                SqlCommand cmd = new SqlCommand(query, con);
                cmd.ExecuteNonQuery();
                con.Close();

                DataStore.LoadFromDatabase();
                pnlFeedback.Visible = true;
                lblFeedback.Text = "Product '" + txtProdName.Text.Trim() + "' updated successfully!";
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
