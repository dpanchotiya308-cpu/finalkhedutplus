using System;
using System.Data;
using System.Data.SqlClient;
using System.IO;
using System.Web.UI;

namespace KhedutPlus.Shop
{
    public partial class Settings : System.Web.UI.Page
    {
        private const string ConnectionString = "Data Source=(localdb)\\MSSQLLocalDB;Initial Catalog=KhedutPlusDB;Integrated Security=True;Connect Timeout=15;";

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                LoadShopSettings();
            }
        }

        private void LoadShopSettings()
        {
            int shopId = 0;
            if (Session["ShopId"] != null)
            {
                int.TryParse(Session["ShopId"].ToString(), out shopId);
            }

            string userMobile = Session["UserMobile"] != null ? Session["UserMobile"].ToString().Trim() : "";
            string storeName = Session["StoreName"] != null ? Session["StoreName"].ToString().Trim() : 
                               (Session["ShopName"] != null ? Session["ShopName"].ToString().Trim() : "");
            string ownerName = Session["ShopOwnerName"] != null ? Session["ShopOwnerName"].ToString().Trim() : "";

            try
            {
                using (SqlConnection con = new SqlConnection(ConnectionString))
                {
                    con.Open();
                    string query = @"SELECT TOP 1 Id, StoreName, OwnerName, StoreAddress, LicenseId, MobileNumber, Email, 
                                            COALESCE(ProfilePhoto, AvatarUrl, StoreLogo, Photo, '') AS ProfilePhoto, CreatedAt 
                                     FROM AgroStoreOwners 
                                     WHERE (@ShopId > 0 AND Id = @ShopId) 
                                        OR (@Mobile <> '' AND (MobileNumber = @Mobile OR MobileNumber LIKE '%' + @Mobile)) 
                                        OR (@StoreName <> '' AND StoreName = @StoreName) 
                                        OR (@OwnerName <> '' AND OwnerName = @OwnerName) 
                                     ORDER BY CASE WHEN Id = @ShopId THEN 0 
                                                   WHEN MobileNumber = @Mobile THEN 1 
                                                   ELSE 2 END, Id DESC";

                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        cmd.Parameters.AddWithValue("@ShopId", shopId);
                        cmd.Parameters.AddWithValue("@Mobile", userMobile);
                        cmd.Parameters.AddWithValue("@StoreName", storeName);
                        cmd.Parameters.AddWithValue("@OwnerName", ownerName);

                        using (SqlDataReader r = cmd.ExecuteReader())
                        {
                            if (r.Read())
                            {
                                int resolvedId = Convert.ToInt32(r["Id"]);
                                ViewState["CurrentShopId"] = resolvedId;
                                Session["ShopId"] = resolvedId;

                                string sName = r["StoreName"] != DBNull.Value ? r["StoreName"].ToString() : "";
                                string oName = r["OwnerName"] != DBNull.Value ? r["OwnerName"].ToString() : "";
                                string address = r["StoreAddress"] != DBNull.Value ? r["StoreAddress"].ToString() : "";
                                string mobile = r["MobileNumber"] != DBNull.Value ? r["MobileNumber"].ToString() : "";
                                string email = r["Email"] != DBNull.Value ? r["Email"].ToString() : "";
                                string photo = r["ProfilePhoto"] != DBNull.Value ? r["ProfilePhoto"].ToString() : "";

                                txtShopName.Text = sName;
                                txtShopOwner.Text = oName;
                                txtStoreAddress.Text = address;
                                txtContactPhone.Text = mobile;
                                txtBusinessEmail.Text = string.IsNullOrEmpty(email) ? (mobile + "@agroshop.in") : email;

                                if (!string.IsNullOrEmpty(photo))
                                {
                                    imgShopLogo.ImageUrl = photo;
                                    Session["ShopLogo"] = photo;
                                }
                                else if (Session["ShopLogo"] != null)
                                {
                                    imgShopLogo.ImageUrl = Session["ShopLogo"].ToString();
                                }
                            }
                            else
                            {
                                r.Close();
                                string fallbackQuery = @"SELECT TOP 1 Id, StoreName, OwnerName, StoreAddress, LicenseId, MobileNumber, Email, 
                                                                COALESCE(ProfilePhoto, AvatarUrl, StoreLogo, Photo, '') AS ProfilePhoto, CreatedAt 
                                                         FROM AgroStoreOwners ORDER BY Id ASC";
                                using (SqlCommand fbCmd = new SqlCommand(fallbackQuery, con))
                                {
                                    using (SqlDataReader fbR = fbCmd.ExecuteReader())
                                    {
                                        if (fbR.Read())
                                        {
                                            int resolvedId = Convert.ToInt32(fbR["Id"]);
                                            ViewState["CurrentShopId"] = resolvedId;
                                            Session["ShopId"] = resolvedId;

                                            string sName = fbR["StoreName"] != DBNull.Value ? fbR["StoreName"].ToString() : "";
                                            string oName = fbR["OwnerName"] != DBNull.Value ? fbR["OwnerName"].ToString() : "";
                                            string address = fbR["StoreAddress"] != DBNull.Value ? fbR["StoreAddress"].ToString() : "";
                                            string mobile = fbR["MobileNumber"] != DBNull.Value ? fbR["MobileNumber"].ToString() : "";
                                            string email = fbR["Email"] != DBNull.Value ? fbR["Email"].ToString() : "";
                                            string photo = fbR["ProfilePhoto"] != DBNull.Value ? fbR["ProfilePhoto"].ToString() : "";

                                            txtShopName.Text = sName;
                                            txtShopOwner.Text = oName;
                                            txtStoreAddress.Text = address;
                                            txtContactPhone.Text = mobile;
                                            txtBusinessEmail.Text = string.IsNullOrEmpty(email) ? (mobile + "@agroshop.in") : email;

                                            if (!string.IsNullOrEmpty(photo))
                                            {
                                                imgShopLogo.ImageUrl = photo;
                                                Session["ShopLogo"] = photo;
                                            }
                                            else if (Session["ShopLogo"] != null)
                                            {
                                                imgShopLogo.ImageUrl = Session["ShopLogo"].ToString();
                                            }
                                        }
                                    }
                                }
                            }
                        }
                    }
                }
            }
            catch { }
        }

        protected void btnSaveSettings_Click(object sender, EventArgs e)
        {
            pnlShopSuccess.Visible = false;
            pnlShopError.Visible = false;

            Page.Validate("vgShopSettings");
            if (Page.IsValid)
            {
                string newShopName = txtShopName.Text.Trim();
                string newOwnerName = txtShopOwner.Text.Trim();
                string newPhone = txtContactPhone.Text.Trim();
                string newEmail = txtBusinessEmail.Text.Trim();
                string newAddress = txtStoreAddress.Text.Trim();

                int shopId = ViewState["CurrentShopId"] != null ? Convert.ToInt32(ViewState["CurrentShopId"]) : 0;
                if (shopId == 0 && Session["ShopId"] != null)
                {
                    int.TryParse(Session["ShopId"].ToString(), out shopId);
                }

                if (shopId == 0)
                {
                    try
                    {
                        using (SqlConnection conFind = new SqlConnection(ConnectionString))
                        {
                            conFind.Open();
                            using (SqlCommand cmdFind = new SqlCommand("SELECT TOP 1 Id FROM AgroStoreOwners WHERE MobileNumber = @M OR StoreName = @S ORDER BY Id DESC", conFind))
                            {
                                cmdFind.Parameters.AddWithValue("@M", newPhone);
                                cmdFind.Parameters.AddWithValue("@S", newShopName);
                                object o = cmdFind.ExecuteScalar();
                                if (o != null && o != DBNull.Value) shopId = Convert.ToInt32(o);
                            }
                            if (shopId == 0)
                            {
                                using (SqlCommand fbFind = new SqlCommand("SELECT TOP 1 Id FROM AgroStoreOwners ORDER BY Id ASC", conFind))
                                {
                                    object o = fbFind.ExecuteScalar();
                                    if (o != null && o != DBNull.Value) shopId = Convert.ToInt32(o);
                                }
                            }
                        }
                    }
                    catch { }
                }

                // Password Change Check
                string newPass = txtNewPassword.Text.Trim();
                string currentPass = txtCurrentPassword.Text.Trim();
                string updatedPasswordHash = null;

                if (!string.IsNullOrEmpty(newPass))
                {
                    if (string.IsNullOrEmpty(currentPass))
                    {
                        pnlShopError.Visible = true;
                        lblShopError.Text = "પાસવર્ડ બદલવા માટે કૃપા કરીને વર્તમાન પાસવર્ડ દાખલ કરો. (Please enter your current password to set a new password.)";
                        return;
                    }

                    try
                    {
                        using (SqlConnection conPass = new SqlConnection(ConnectionString))
                        {
                            conPass.Open();
                            string passSql = "SELECT PasswordHash FROM AgroStoreOwners WHERE Id = @Id";
                            using (SqlCommand cmdPass = new SqlCommand(passSql, conPass))
                            {
                                cmdPass.Parameters.AddWithValue("@Id", shopId);
                                object objPass = cmdPass.ExecuteScalar();
                                string dbPass = objPass != null && objPass != DBNull.Value ? objPass.ToString() : "";
                                string curHash = Models.DbHelper.HashPassword(currentPass);

                                if (!dbPass.Equals(currentPass, StringComparison.Ordinal) &&
                                    !dbPass.Equals(curHash, StringComparison.OrdinalIgnoreCase))
                                {
                                    pnlShopError.Visible = true;
                                    lblShopError.Text = "ખોટો વર્તમાન પાસવર્ડ! કૃપા કરીને સાચો પાસવર્ડ દાખલ કરો. (Current password is incorrect.)";
                                    return;
                                }
                            }
                        }
                        updatedPasswordHash = Models.DbHelper.HashPassword(newPass);
                    }
                    catch (Exception ex)
                    {
                        pnlShopError.Visible = true;
                        lblShopError.Text = "Password verification error: " + ex.Message;
                        return;
                    }
                }

                string uploadedPhotoPath = null;
                if (fuShopLogo.HasFile)
                {
                    try
                    {
                        string ext = Path.GetExtension(fuShopLogo.FileName).ToLower();
                        if (ext == ".jpg" || ext == ".jpeg" || ext == ".png" || ext == ".webp")
                        {
                            string fileName = "shop_" + DateTime.Now.Ticks + ext;
                            string folderPath = Server.MapPath("~/Images/avatars/");
                            if (!Directory.Exists(folderPath))
                            {
                                Directory.CreateDirectory(folderPath);
                            }
                            string savePath = Path.Combine(folderPath, fileName);
                            fuShopLogo.SaveAs(savePath);
                            uploadedPhotoPath = "/Images/avatars/" + fileName;
                            imgShopLogo.ImageUrl = uploadedPhotoPath;
                            Session["ShopLogo"] = uploadedPhotoPath;
                        }
                    }
                    catch { }
                }

                try
                {
                    using (SqlConnection con = new SqlConnection(ConnectionString))
                    {
                        con.Open();
                        string updateSql = @"UPDATE AgroStoreOwners 
                                             SET StoreName = @StoreName, 
                                                 OwnerName = @OwnerName, 
                                                 StoreAddress = @StoreAddress, 
                                                 MobileNumber = @Mobile, 
                                                 Email = @Email"
                                             + (uploadedPhotoPath != null ? ", ProfilePhoto = @ProfilePhoto, AvatarUrl = @ProfilePhoto, StoreLogo = @ProfilePhoto, Photo = @ProfilePhoto" : "")
                                             + (updatedPasswordHash != null ? ", PasswordHash = @PasswordHash" : "")
                                             + " WHERE Id = @Id";

                        using (SqlCommand cmd = new SqlCommand(updateSql, con))
                        {
                            cmd.Parameters.AddWithValue("@StoreName", newShopName);
                            cmd.Parameters.AddWithValue("@OwnerName", newOwnerName);
                            cmd.Parameters.AddWithValue("@StoreAddress", newAddress);
                            cmd.Parameters.AddWithValue("@Mobile", newPhone);
                            cmd.Parameters.AddWithValue("@Email", newEmail);
                            if (uploadedPhotoPath != null)
                            {
                                cmd.Parameters.AddWithValue("@ProfilePhoto", uploadedPhotoPath);
                            }
                            if (updatedPasswordHash != null)
                            {
                                cmd.Parameters.AddWithValue("@PasswordHash", updatedPasswordHash);
                            }
                            cmd.Parameters.AddWithValue("@Id", shopId);
                            cmd.ExecuteNonQuery();
                        }

                        // Also sync AgroStores table so farmers see updated store name, address, phone and photo
                        string syncStoreSql = @"IF EXISTS (SELECT 1 FROM AgroStores WHERE StoreOwnerId = @OwnerId)
                                                BEGIN
                                                    UPDATE AgroStores 
                                                    SET Name = @StoreName, 
                                                        Address = @StoreAddress, 
                                                        Phone = @Mobile"
                                                    + (uploadedPhotoPath != null ? ", ImageUrl = @Photo" : "") + @"
                                                    WHERE StoreOwnerId = @OwnerId;
                                                END
                                                ELSE
                                                BEGIN
                                                    INSERT INTO AgroStores (Id, StoreOwnerId, Name, Address, District, Phone, Timings, Rating, ReviewsCount, Services, ImageUrl, BannerUrl, Verified, CreatedAt, IsActive, Tags)
                                                    VALUES (@StoreCode, @OwnerId, @StoreName, @StoreAddress, 'Gujarat', @Mobile, '8:00 AM - 8:30 PM', 4.8, 10, 'Seeds, Fertilizers, Pesticides', @StoreImg, '/Images/stores/kisan_agro_banner.jpg', 1, GETDATE(), 1, 'Seeds, Fertilizers, Pesticides');
                                                END";
                        using (SqlCommand syncCmd = new SqlCommand(syncStoreSql, con))
                        {
                            syncCmd.Parameters.AddWithValue("@StoreName", newShopName);
                            syncCmd.Parameters.AddWithValue("@StoreAddress", newAddress);
                            syncCmd.Parameters.AddWithValue("@Mobile", newPhone.StartsWith("+") ? newPhone : ("+91 " + newPhone));
                            syncCmd.Parameters.AddWithValue("@OwnerId", shopId);
                            syncCmd.Parameters.AddWithValue("@StoreCode", "store-" + shopId);
                            syncCmd.Parameters.AddWithValue("@StoreImg", uploadedPhotoPath ?? "/Images/stores/kisan_agro.jpg");
                            if (uploadedPhotoPath != null)
                            {
                                syncCmd.Parameters.AddWithValue("@Photo", uploadedPhotoPath);
                            }
                            syncCmd.ExecuteNonQuery();
                        }

                        con.Close();
                    }

                    // Reload memory DataStore
                    Models.DataStore.LoadFromDatabase();
                }
                catch (Exception ex)
                {
                    pnlShopError.Visible = true;
                    lblShopError.Text = "Database save error: " + ex.Message;
                    return;
                }

                Session["StoreName"] = newShopName;
                Session["ShopName"] = newShopName;
                Session["ShopOwnerName"] = newOwnerName;
                Session["UserMobile"] = newPhone;

                txtCurrentPassword.Text = "";
                txtNewPassword.Text = "";
                txtConfirmPassword.Text = "";

                pnlShopSuccess.Visible = true;
                lblShopSuccess.Text = "Shop profile and settings for " + newShopName + (updatedPasswordHash != null ? " (including new password)" : "") + " updated successfully!";
            }
        }
    }
}
