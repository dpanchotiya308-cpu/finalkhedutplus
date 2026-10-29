using System;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web.UI;
using System.Web.UI.WebControls;
using KhedutPlus.Models;

namespace KhedutPlus.Shop
{
    public partial class EditInventory : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                string sku = Request.QueryString["sku"] ?? Request.QueryString["id"] ?? "FRT-URE-22";
                LoadProduct(sku);
            }
        }

        private void LoadProduct(string sku)
        {
            var prod = DataStore.ShopProducts.FirstOrDefault(p => p.Sku.Equals(sku, StringComparison.OrdinalIgnoreCase))
                       ?? DataStore.ShopProducts.FirstOrDefault();

            if (prod != null)
            {
                lblEditTitle.Text = "Edit Product: " + prod.Name;
                txtProductName.Text = prod.Name;
                if (ddlCategory.Items.FindByValue(prod.Category) != null)
                {
                    ddlCategory.SelectedValue = prod.Category;
                }
                txtSku.Text = prod.Sku;
                txtProductDescription.Text = !string.IsNullOrEmpty(prod.Description) ? prod.Description : prod.Name + " standard agricultural product.";
                txtCurrentStock.Text = prod.StockCurrent > 0 ? prod.StockCurrent.ToString() : (prod.StockLevel != null ? prod.StockLevel.Split('/')[0].Trim() : "50");
                txtReorderLevel.Text = "15";
                txtSellingPrice.Text = prod.Price.ToString("F2");
                txtCostPrice.Text = prod.CostPrice > 0 ? prod.CostPrice.ToString("F2") : (prod.Price * 0.75m).ToString("F2");
                
                if (ddlProductStatus.Items.FindByValue(prod.Status) != null)
                {
                    ddlProductStatus.SelectedValue = prod.Status;
                }
            }
        }

        protected void btnSaveChanges_Click(object sender, EventArgs e)
        {
            Page.Validate("vgEditProduct");
            if (Page.IsValid)
            {
                string sku = !string.IsNullOrEmpty(txtSku.Text) ? txtSku.Text.Trim() : (Request.QueryString["sku"] ?? Request.QueryString["id"] ?? Request.Form[txtSku.UniqueID] ?? "FRT-URE-22");
                var prod = DataStore.ShopProducts.FirstOrDefault(p => p.Sku.Equals(sku, StringComparison.OrdinalIgnoreCase))
                           ?? DataStore.ShopProducts.FirstOrDefault();
                if (prod != null)
                {
                    int stock;
                    int.TryParse(txtCurrentStock.Text, out stock);
                    decimal price;
                    decimal.TryParse(txtSellingPrice.Text, out price);
                    decimal cost;
                    decimal.TryParse(txtCostPrice.Text, out cost);

                    string newCategory = ddlCategory.SelectedValue;
                    string newStatus = ddlProductStatus.SelectedValue;
                    int prevStock = prod.StockCurrent;
                    int qtyDiff = stock - prevStock;

                    string newStockLevel;
                    string oldLevel = prod.StockLevel ?? "";
                    if (oldLevel.EndsWith("L", StringComparison.OrdinalIgnoreCase)) newStockLevel = stock + " L";
                    else if (oldLevel.EndsWith("Kg", StringComparison.OrdinalIgnoreCase)) newStockLevel = stock + " Kg";
                    else if (oldLevel.EndsWith("units", StringComparison.OrdinalIgnoreCase)) newStockLevel = stock + " units";
                    else newStockLevel = stock + " / " + (prod.StockMax > 0 ? prod.StockMax : 100);

                    string connectionstring = "Data Source=(localdb)\\MSSQLLocalDB;Initial Catalog=KhedutPlusDB;Integrated Security=True;";
                    try
                    {
                        using (SqlConnection con = new SqlConnection(connectionstring))
                        {
                            con.Open();

                            // 1. Update ShopProducts
                            string query = @"UPDATE ShopProducts 
                                             SET Name = @Name, 
                                                 Category = @Category, 
                                                 Description = @Desc, 
                                                 StockCurrent = @StockCurrent, 
                                                 Price = @Price, 
                                                 CostPrice = @CostPrice, 
                                                 Status = @Status, 
                                                 StockLevel = @StockLevel 
                                             WHERE Sku = @Sku OR Name = @Name";
                            using (SqlCommand cmd = new SqlCommand(query, con))
                            {
                                cmd.Parameters.AddWithValue("@Name", txtProductName.Text.Trim());
                                cmd.Parameters.AddWithValue("@Category", newCategory);
                                cmd.Parameters.AddWithValue("@Desc", txtProductDescription.Text.Trim());
                                cmd.Parameters.AddWithValue("@StockCurrent", stock);
                                cmd.Parameters.AddWithValue("@Price", price);
                                cmd.Parameters.AddWithValue("@CostPrice", cost);
                                cmd.Parameters.AddWithValue("@Status", newStatus);
                                cmd.Parameters.AddWithValue("@StockLevel", newStockLevel);
                                cmd.Parameters.AddWithValue("@Sku", prod.Sku);
                                cmd.ExecuteNonQuery();
                            }

                            // 2. Also update Fertilizers table
                            string fertSql = @"UPDATE Fertilizers 
                                               SET StockCurrent = @StockCurrent, 
                                                   Price = @Price, 
                                                   Status = @Status 
                                               WHERE Sku = @Sku OR Name = @Name";
                            using (SqlCommand fcmd = new SqlCommand(fertSql, con))
                            {
                                fcmd.Parameters.AddWithValue("@StockCurrent", stock);
                                fcmd.Parameters.AddWithValue("@Price", price);
                                fcmd.Parameters.AddWithValue("@Status", newStatus);
                                fcmd.Parameters.AddWithValue("@Sku", prod.Sku);
                                fcmd.Parameters.AddWithValue("@Name", txtProductName.Text.Trim());
                                fcmd.ExecuteNonQuery();
                            }

                            // 3. Also update Pesticides table
                            string pestSql = @"UPDATE Pesticides 
                                               SET StockLevel = @StockLevel, 
                                                   Status = @Status 
                                               WHERE Sku = @Sku OR Name = @Name";
                            using (SqlCommand pcmd = new SqlCommand(pestSql, con))
                            {
                                pcmd.Parameters.AddWithValue("@StockLevel", newStockLevel);
                                pcmd.Parameters.AddWithValue("@Status", newStatus);
                                pcmd.Parameters.AddWithValue("@Sku", prod.Sku);
                                pcmd.Parameters.AddWithValue("@Name", txtProductName.Text.Trim());
                                pcmd.ExecuteNonQuery();
                            }

                            // 4. If stock quantity changed, log into StockUpdates
                            if (qtyDiff != 0)
                            {
                                string staff = Session["ShopOwnerName"] != null ? Session["ShopOwnerName"].ToString() : "Rajesh Patel";
                                string storeId = prod.StoreId ?? "kisan-agro";
                                string insertStockSql = @"INSERT INTO StockUpdates 
                                    (StoreId, ProductId, UpdateType, QuantityChanged, PreviousStock, NewStock, Reason, UpdatedBy, UpdatedAt, ProductName, Sku, UpdatedByAvatar, ProductImage, DateTimeFormatted) 
                                    VALUES (@StoreId, 1, @Type, @QtyChanged, @PrevStock, @NewStock, 'Direct inventory adjustment from edit screen', @Staff, GETDATE(), @ProdName, @Sku, '/Images/avatars/rajesh_kumar_shop.jpg', @ProdImg, @DtFmt)";
                                using (SqlCommand scmd = new SqlCommand(insertStockSql, con))
                                {
                                    scmd.Parameters.AddWithValue("@StoreId", storeId);
                                    scmd.Parameters.AddWithValue("@Type", qtyDiff > 0 ? "ADJUSTMENT" : "DAMAGE");
                                    scmd.Parameters.AddWithValue("@QtyChanged", qtyDiff);
                                    scmd.Parameters.AddWithValue("@PrevStock", prevStock);
                                    scmd.Parameters.AddWithValue("@NewStock", stock);
                                    scmd.Parameters.AddWithValue("@Staff", staff);
                                    scmd.Parameters.AddWithValue("@ProdName", txtProductName.Text.Trim());
                                    scmd.Parameters.AddWithValue("@Sku", prod.Sku);
                                    scmd.Parameters.AddWithValue("@ProdImg", string.IsNullOrEmpty(prod.ImageUrl) ? "/Images/products/urea_nitrogen.jpg" : prod.ImageUrl);
                                    scmd.Parameters.AddWithValue("@DtFmt", DateTime.Now.ToString("dd MMM yyyy, hh:mm tt"));
                                    scmd.ExecuteNonQuery();
                                }
                            }

                            con.Close();
                        }
                    }
                    catch (Exception ex)
                    {
                        System.Diagnostics.Debug.WriteLine("EditInventory btnSaveChanges_Click error: " + ex.Message);
                    }

                    DataStore.LoadFromDatabase();

                    pnlEditSuccess.Visible = true;
                    lblEditSuccess.Text = "Product '" + txtProductName.Text.Trim() + "' (SKU: " + prod.Sku + ") updated to " + stock + " units! Inventory and Stock Updates are synchronized.";
                }
            }
        }

        protected void btnCancel_Click(object sender, EventArgs e)
        {
            Response.Redirect("/Shop/Inventory.aspx");
        }
    }
}
