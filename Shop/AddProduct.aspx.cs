using System;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text.RegularExpressions;
using System.Web.UI;
using System.Web.UI.WebControls;
using KhedutPlus.Models;

namespace KhedutPlus.Shop
{
    public partial class AddProduct : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                txtProductName.Text = "Urea Nitrogen 46%";
                ddlCategory.SelectedValue = "Fertilizers";
                txtSku.Text = "FERT-UR-46";
                txtProductDescription.Text = "Agricultural prilled urea fertilizer for soil enrichment.";
                txtInitialStock.Text = "100";
                txtReorderLevel.Text = "10";
                txtSellingPrice.Text = "840.00";
                txtCostPrice.Text = "650.00";
            }
        }

        protected void cvSku_ServerValidate(object source, ServerValidateEventArgs args)
        {
            if (string.IsNullOrWhiteSpace(args.Value))
            {
                args.IsValid = false;
                return;
            }

            // Must match SKU format pattern
            args.IsValid = Regex.IsMatch(args.Value.Trim().ToUpper(), @"^[A-Z0-9]{3,5}-[A-Z0-9]{2,5}-\d{2,4}$");
        }

        protected void btnSaveProduct_Click(object sender, EventArgs e)
        {
            Page.Validate("vgAddProduct");
            if (Page.IsValid)
            {
                int stock;
                int.TryParse(txtInitialStock.Text, out stock);
                decimal price;
                decimal.TryParse(txtSellingPrice.Text, out price);
                decimal cost;
                decimal.TryParse(txtCostPrice.Text, out cost);

                string storeId = "kisan-agro";
                if (Session["StoreName"] != null)
                {
                    var store = DataStore.Stores.FirstOrDefault(s => s.Name.Equals(Session["StoreName"].ToString(), StringComparison.OrdinalIgnoreCase));
                    if (store != null) storeId = store.Id;
                }
                else if (Session["ShopId"] != null)
                {
                    int sid = 0;
                    if (int.TryParse(Session["ShopId"].ToString(), out sid) && sid > 0)
                    {
                        var store = DataStore.Stores.FirstOrDefault(s => s.StoreOwnerId == sid);
                        if (store != null) storeId = store.Id;
                        else storeId = "store-" + sid;
                    }
                }

                string connectionstring = "Data Source=(localdb)\\MSSQLLocalDB;Initial Catalog=KhedutPlusDB;Integrated Security=True;";
                using (SqlConnection con = new SqlConnection(connectionstring))
                {
                    con.Open();
                    string query = @"INSERT INTO ShopProducts (StoreId, Sku, Name, Category, Price, CostPrice, StockCurrent, StockMax, Status, ImageUrl, Description, StockLevel, CreatedAt, IsActive) 
                                     VALUES (@StoreId, @Sku, @Name, @Category, @Price, @CostPrice, @StockCurrent, 500, @Status, '/Images/products/urea_nitrogen.jpg', @Description, @StockLevel, GETDATE(), 1)";
                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        cmd.Parameters.AddWithValue("@StoreId", storeId);
                        cmd.Parameters.AddWithValue("@Sku", txtSku.Text.Trim().ToUpper());
                        cmd.Parameters.AddWithValue("@Name", txtProductName.Text.Trim());
                        cmd.Parameters.AddWithValue("@Category", ddlCategory.SelectedValue);
                        cmd.Parameters.AddWithValue("@Price", price);
                        cmd.Parameters.AddWithValue("@CostPrice", cost);
                        cmd.Parameters.AddWithValue("@StockCurrent", stock);
                        cmd.Parameters.AddWithValue("@Status", (ddlProductStatus.SelectedValue == "Active" ? "In Stock" : "Low Stock"));
                        cmd.Parameters.AddWithValue("@Description", txtProductDescription.Text.Trim());
                        cmd.Parameters.AddWithValue("@StockLevel", txtInitialStock.Text + " / 500");
                        cmd.ExecuteNonQuery();
                    }

                    // Also log into StockUpdates
                    string insertStockSql = @"INSERT INTO StockUpdates 
                        (StoreId, ProductId, UpdateType, QuantityChanged, PreviousStock, NewStock, Reason, UpdatedBy, UpdatedAt, ProductName, Sku, UpdatedByAvatar, ProductImage, DateTimeFormatted) 
                        VALUES (@StoreId, 1, 'RESTOCK', @Qty, 0, @Qty, 'Initial product addition to inventory', @Staff, GETDATE(), @ProdName, @Sku, '/Images/avatars/rajesh_kumar_shop.jpg', '/Images/products/urea_nitrogen.jpg', @DtFmt)";
                    using (SqlCommand cmdStock = new SqlCommand(insertStockSql, con))
                    {
                        cmdStock.Parameters.AddWithValue("@StoreId", storeId);
                        cmdStock.Parameters.AddWithValue("@Qty", stock);
                        cmdStock.Parameters.AddWithValue("@Staff", Session["ShopOwnerName"] != null ? Session["ShopOwnerName"].ToString() : "Store Owner");
                        cmdStock.Parameters.AddWithValue("@ProdName", txtProductName.Text.Trim());
                        cmdStock.Parameters.AddWithValue("@Sku", txtSku.Text.Trim().ToUpper());
                        cmdStock.Parameters.AddWithValue("@DtFmt", DateTime.Now.ToString("dd MMM yyyy, hh:mm tt"));
                        cmdStock.ExecuteNonQuery();
                    }

                    con.Close();
                }

                DataStore.LoadFromDatabase();

                pnlAddSuccess.Visible = true;
                lblAddSuccess.Text = "Product '" + txtProductName.Text.Trim() + "' with SKU [" + txtSku.Text.Trim().ToUpper() + "] saved successfully!";
                
                // Redirect back to inventory
                Response.Redirect("/Shop/Inventory.aspx");
            }
        }

        protected void btnDiscard_Click(object sender, EventArgs e)
        {
            Response.Redirect("/Shop/Inventory.aspx");
        }
    }
}
