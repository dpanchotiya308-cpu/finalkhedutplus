using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text.RegularExpressions;
using System.Web.UI;
using System.Web.UI.WebControls;
using KhedutPlus.Models;

namespace KhedutPlus.Shop
{
    public partial class NewStockUpdate : System.Web.UI.Page
    {
        private const string ConnectionString = "Data Source=(localdb)\\MSSQLLocalDB;Initial Catalog=KhedutPlusDB;Integrated Security=True;Connect Timeout=15;";

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                DataStore.LoadFromDatabase();
                BindProductDropdown();
                txtQuantity.Text = "50";
                txtBatchNumber.Text = "BATCH-" + DateTime.Now.ToString("yyyy") + "-0" + (DataStore.StockUpdates.Count + 10);
                UpdateSummaryPreview();
            }
        }

        private int ParseStock(int stockCurrent, string stockLevel, int fallback = 0)
        {
            if (stockCurrent > 0) return stockCurrent;
            if (string.IsNullOrWhiteSpace(stockLevel)) return fallback;
            var match = Regex.Match(stockLevel, @"\d+");
            if (match.Success)
            {
                int val;
                if (int.TryParse(match.Value, out val)) return val;
            }
            return fallback;
        }

        private void BindProductDropdown()
        {
            string currentSelected = ddlProduct.SelectedValue;
            ddlProduct.Items.Clear();
            ddlProduct.Items.Add(new ListItem("-- Select Product to Update --", ""));
            foreach (var p in DataStore.ShopProducts)
            {
                int currentQty = ParseStock(p.StockCurrent, p.StockLevel, 100);
                string text = p.Name + " [SKU: " + p.Sku + "] (Current: " + currentQty + ")";
                ddlProduct.Items.Add(new ListItem(text, p.Sku));
            }

            if (!string.IsNullOrEmpty(currentSelected) && ddlProduct.Items.FindByValue(currentSelected) != null)
            {
                ddlProduct.SelectedValue = currentSelected;
            }
            else if (ddlProduct.Items.Count > 1)
            {
                ddlProduct.SelectedIndex = 1;
            }
        }

        private void UpdateSummaryPreview()
        {
            string sku = ddlProduct.SelectedValue;
            var prod = DataStore.ShopProducts.FirstOrDefault(p => p.Sku.Equals(sku, StringComparison.OrdinalIgnoreCase)) ?? DataStore.ShopProducts.FirstOrDefault();
            int currentStock = 0;
            if (prod != null)
            {
                currentStock = ParseStock(prod.StockCurrent, prod.StockLevel, 100);
            }
            lblCurrentStock.Text = currentStock.ToString();

            int qty = 0;
            int.TryParse(txtQuantity.Text, out qty);

            string type = ddlUpdateType.SelectedValue;
            int signedQty = (type == "RESTOCK" || type == "ADJUSTMENT") ? qty : -qty;

            if (signedQty >= 0)
            {
                lblMovementPreview.Text = "+" + signedQty;
                lblMovementPreview.ForeColor = Color.FromArgb(22, 163, 74);
            }
            else
            {
                lblMovementPreview.Text = signedQty.ToString();
                lblMovementPreview.ForeColor = Color.FromArgb(220, 38, 38);
            }

            int newStock = Math.Max(0, currentStock + signedQty);
            lblNewStockPreview.Text = newStock + " units";
        }

        protected void ddlProduct_SelectedIndexChanged(object sender, EventArgs e)
        {
            UpdateSummaryPreview();
        }

        protected void ddlUpdateType_SelectedIndexChanged(object sender, EventArgs e)
        {
            UpdateSummaryPreview();
        }

        protected void txtQuantity_TextChanged(object sender, EventArgs e)
        {
            UpdateSummaryPreview();
        }

        protected void btnSaveUpdate_Click(object sender, EventArgs e)
        {
            Page.Validate("vgStockUpdate");
            if (Page.IsValid)
            {
                string sku = ddlProduct.SelectedValue;
                var prod = DataStore.ShopProducts.FirstOrDefault(p => p.Sku.Equals(sku, StringComparison.OrdinalIgnoreCase));
                if (prod != null)
                {
                    int qty;
                    int.TryParse(txtQuantity.Text, out qty);
                    string type = ddlUpdateType.SelectedValue;
                    int signedQty = (type == "RESTOCK" || type == "ADJUSTMENT") ? qty : -qty;

                    int currentStock = ParseStock(prod.StockCurrent, prod.StockLevel, 100);
                    int newStock = Math.Max(0, currentStock + signedQty);

                    // Build consistent and accurate new StockLevel string with appropriate units
                    string newStockLevel;
                    string oldLevel = prod.StockLevel ?? "";
                    if (oldLevel.Contains("/"))
                    {
                        int max = prod.StockMax > 0 ? prod.StockMax : 100;
                        string[] parts = oldLevel.Split('/');
                        if (parts.Length > 1)
                        {
                            var match = Regex.Match(parts[1], @"\d+");
                            if (match.Success) int.TryParse(match.Value, out max);
                        }
                        newStockLevel = newStock + " / " + (max > 0 ? max : 100);
                    }
                    else if (oldLevel.EndsWith("L", StringComparison.OrdinalIgnoreCase))
                    {
                        newStockLevel = newStock + " L";
                    }
                    else if (oldLevel.EndsWith("Kg", StringComparison.OrdinalIgnoreCase))
                    {
                        newStockLevel = newStock + " Kg";
                    }
                    else if (oldLevel.EndsWith("units", StringComparison.OrdinalIgnoreCase))
                    {
                        newStockLevel = newStock + " units";
                    }
                    else
                    {
                        int max = prod.StockMax > 0 ? prod.StockMax : (newStock > 100 ? newStock * 2 : 200);
                        newStockLevel = newStock + " / " + max;
                    }

                    string newStatus = (newStock > 20 ? "In Stock" : (newStock > 0 ? "Low Stock" : "Out of Stock"));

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

                    string staffName = ddlStaff.SelectedValue;
                    string staffAvatar = "/Images/avatars/rajesh_kumar_shop.jpg";
                    if (staffName.IndexOf("Rahul", StringComparison.OrdinalIgnoreCase) >= 0) staffAvatar = "/Images/avatars/rahul_desai.jpg";
                    else if (staffName.IndexOf("Priya", StringComparison.OrdinalIgnoreCase) >= 0) staffAvatar = "/Images/avatars/priya_sharma.jpg";
                    else if (staffName.IndexOf("Amit", StringComparison.OrdinalIgnoreCase) >= 0) staffAvatar = "/Images/avatars/amit_sharma.jpg";

                    try
                    {
                        using (SqlConnection con = new SqlConnection(ConnectionString))
                        {
                            con.Open();

                            // 1. Update ShopProducts table (both StockCurrent, StockLevel and Status)
                            string updateProdSql = @"UPDATE ShopProducts 
                                                     SET StockCurrent = @NewStock, 
                                                         StockLevel = @NewStockLevel, 
                                                         Status = @Status 
                                                     WHERE Sku = @Sku OR Name = @ProdName";
                            using (SqlCommand cmd1 = new SqlCommand(updateProdSql, con))
                            {
                                cmd1.Parameters.AddWithValue("@NewStock", newStock);
                                cmd1.Parameters.AddWithValue("@NewStockLevel", newStockLevel);
                                cmd1.Parameters.AddWithValue("@Status", newStatus);
                                cmd1.Parameters.AddWithValue("@Sku", prod.Sku);
                                cmd1.Parameters.AddWithValue("@ProdName", prod.Name);
                                cmd1.ExecuteNonQuery();
                            }

                            // 2. Also update Fertilizers table if product exists there
                            string updateFertSql = @"UPDATE Fertilizers 
                                                     SET StockCurrent = @NewStock, 
                                                         Status = @Status 
                                                     WHERE Sku = @Sku OR Name = @ProdName";
                            using (SqlCommand cmdF = new SqlCommand(updateFertSql, con))
                            {
                                cmdF.Parameters.AddWithValue("@NewStock", newStock);
                                cmdF.Parameters.AddWithValue("@Status", newStatus);
                                cmdF.Parameters.AddWithValue("@Sku", prod.Sku);
                                cmdF.Parameters.AddWithValue("@ProdName", prod.Name);
                                cmdF.ExecuteNonQuery();
                            }

                            // 3. Also update Pesticides table if product exists there
                            string updatePestSql = @"UPDATE Pesticides 
                                                     SET StockLevel = @NewStockLevel, 
                                                         Status = @Status 
                                                     WHERE Sku = @Sku OR Name = @ProdName";
                            using (SqlCommand cmdP = new SqlCommand(updatePestSql, con))
                            {
                                cmdP.Parameters.AddWithValue("@NewStockLevel", newStockLevel);
                                cmdP.Parameters.AddWithValue("@Status", newStatus);
                                cmdP.Parameters.AddWithValue("@Sku", prod.Sku);
                                cmdP.Parameters.AddWithValue("@ProdName", prod.Name);
                                cmdP.ExecuteNonQuery();
                            }

                            // 4. Insert into StockUpdates table
                            string insertStockSql = @"INSERT INTO StockUpdates 
                                (StoreId, ProductId, UpdateType, QuantityChanged, PreviousStock, NewStock, Reason, UpdatedBy, UpdatedAt, ProductName, Sku, UpdatedByAvatar, ProductImage, DateTimeFormatted) 
                                VALUES (@StoreId, 1, @Type, @QtyChanged, @PrevStock, @NewStock, @Reason, @Staff, GETDATE(), @ProdName, @Sku, @StaffAvatar, @ProdImg, @DtFmt)";
                            using (SqlCommand cmd2 = new SqlCommand(insertStockSql, con))
                            {
                                cmd2.Parameters.AddWithValue("@StoreId", storeId);
                                cmd2.Parameters.AddWithValue("@Type", type);
                                cmd2.Parameters.AddWithValue("@QtyChanged", signedQty);
                                cmd2.Parameters.AddWithValue("@PrevStock", currentStock);
                                cmd2.Parameters.AddWithValue("@NewStock", newStock);
                                cmd2.Parameters.AddWithValue("@Reason", !string.IsNullOrWhiteSpace(txtNotes.Text) ? txtNotes.Text.Trim() : "Regular stock movement");
                                cmd2.Parameters.AddWithValue("@Staff", staffName);
                                cmd2.Parameters.AddWithValue("@ProdName", prod.Name);
                                cmd2.Parameters.AddWithValue("@Sku", prod.Sku);
                                cmd2.Parameters.AddWithValue("@StaffAvatar", staffAvatar);
                                cmd2.Parameters.AddWithValue("@ProdImg", string.IsNullOrEmpty(prod.ImageUrl) ? "/Images/products/urea_nitrogen.jpg" : prod.ImageUrl);
                                cmd2.Parameters.AddWithValue("@DtFmt", DateTime.Now.ToString("dd MMM yyyy, hh:mm tt"));
                                cmd2.ExecuteNonQuery();
                            }

                            con.Close();
                        }
                    }
                    catch (Exception ex)
                    {
                        System.Diagnostics.Debug.WriteLine("btnSaveUpdate_Click DB error: " + ex.Message);
                    }

                    // Reload memory DataStore from SQL
                    DataStore.LoadFromDatabase();

                    pnlStockSuccess.Visible = true;
                    lblStockSuccess.Text = "Stock movement for '" + prod.Name + "' (" + (signedQty >= 0 ? "+" + signedQty : signedQty.ToString()) + ") recorded successfully! New stock is " + newStock + " units (" + newStatus + ").";

                    // Rebind dropdown with updated stock count and keep same product selected
                    string currentSku = prod.Sku;
                    BindProductDropdown();
                    if (ddlProduct.Items.FindByValue(currentSku) != null)
                    {
                        ddlProduct.SelectedValue = currentSku;
                    }
                    UpdateSummaryPreview();
                }
            }
        }

        protected void btnDiscard_Click(object sender, EventArgs e)
        {
            Response.Redirect("/Shop/StockUpdates.aspx");
        }
    }
}

