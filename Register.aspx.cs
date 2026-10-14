using System;
using System.Data;
using System.Data.SqlClient;
using System.Text.RegularExpressions;
using System.Web.UI;

namespace KhedutPlus
{
    public partial class Register : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                txtFarmerName.Text   = "";
                txtFarmerMobile.Text = "";
                txtFarmerOtp.Text    = "";
                txtStoreName.Text    = "";
                txtOwnerName.Text    = "";
                txtStoreAddress.Text = "";
                txtLicenseId.Text    = "";
                txtStoreMobile.Text  = "";
                txtStoreOtp.Text     = "";
            }
        }

        protected void btnFarmerSubmit_Click(object sender, EventArgs e)
        {
            lblFarmerDbError.Visible = false;
            pnlFarmerSuccess.Visible = false;

            Page.Validate("vgFarmer");
            if (Page.IsValid)
            {
                string name = txtFarmerName.Text.Trim();
                string mobileInput = txtFarmerMobile.Text.Trim();
                string cleanMobile = Regex.Replace(mobileInput, @"\D", "");
                if (cleanMobile.Length >= 10) cleanMobile = cleanMobile.Substring(cleanMobile.Length - 10);

                string password = txtFarmerOtp.Text.Trim();
                string lang = ddlFarmerLang.SelectedValue;
                if (string.IsNullOrEmpty(lang)) lang = "gu";

                string connectionstring = "Data Source=(localdb)\\MSSQLLocalDB;Initial Catalog=KhedutPlusDB;Integrated Security=True;Connect Timeout=15;";
                try
                {
                    using (SqlConnection con = new SqlConnection(connectionstring))
                    {
                        con.Open();

                        // Check duplicate mobile
                        string checkSql = "SELECT COUNT(1) FROM Farmers WHERE MobileNumber = @Mobile";
                        using (SqlCommand chk = new SqlCommand(checkSql, con))
                        {
                            chk.Parameters.AddWithValue("@Mobile", cleanMobile);
                            int exists = Convert.ToInt32(chk.ExecuteScalar());
                            if (exists > 0)
                            {
                                lblFarmerDbError.Visible = true;
                                lblFarmerDbError.Text = "આ મોબાઇલ નંબર સાથે ખેડૂત ખાતું પહેલેથી જ અસ્તિત્વમાં છે. (A farmer account with this mobile number already exists.)";
                                return;
                            }
                        }

                        // Save both plain text and SHA256 hashed password capability
                        string hash = Models.DbHelper.HashPassword(password);
                        string defaultEmail = cleanMobile + "@khedutplus.in";
                        int newFarmerId = 0;
                        string insertSql = @"INSERT INTO Farmers (FullName, MobileNumber, PreferredLanguage, Email, FarmSize, SoilType, PasswordHash, ProfilePhoto, AvatarUrl, Photo, IsVerified, IsActive, CreatedAt) 
                                             VALUES (@FullName, @Mobile, @Lang, @Email, '5.0', 'Black Soil (Regur)', @PasswordHash, '/Images/avatars/ramesh_kumar.jpg', '/Images/avatars/ramesh_kumar.jpg', '/Images/avatars/ramesh_kumar.jpg', 1, 1, GETDATE());
                                             SELECT CAST(SCOPE_IDENTITY() AS INT);";
                        using (SqlCommand cmd = new SqlCommand(insertSql, con))
                        {
                            cmd.Parameters.AddWithValue("@FullName", name);
                            cmd.Parameters.AddWithValue("@Mobile", cleanMobile);
                            cmd.Parameters.AddWithValue("@Lang", lang);
                            cmd.Parameters.AddWithValue("@Email", defaultEmail);
                            cmd.Parameters.AddWithValue("@PasswordHash", hash);
                            object res = cmd.ExecuteScalar();
                            if (res != null && res != DBNull.Value)
                            {
                                newFarmerId = Convert.ToInt32(res);
                            }
                        }
                        con.Close();

                        // Reload memory DataStore so newly registered farmer appears across admin & portal immediately
                        Models.DataStore.LoadFromDatabase();

                        Session["UserRole"] = "Farmer";
                        Session["FarmerId"] = newFarmerId;
                        Session["UserMobile"] = cleanMobile;
                        Session["FarmerName"] = name;
                        pnlFarmerSuccess.Visible = true;
                        Response.Redirect("/Farmer/Dashboard.aspx");
                        return;
                    }
                }
                catch (Exception ex)
                {
                    lblFarmerDbError.Visible = true;
                    lblFarmerDbError.Text = "Database registration error: " + ex.Message;
                }
            }
        }

        protected void btnStoreSubmit_Click(object sender, EventArgs e)
        {
            lblStoreDbError.Visible = false;
            pnlStoreSuccess.Visible = false;

            Page.Validate("vgStore");
            if (Page.IsValid)
            {
                string storeName = txtStoreName.Text.Trim();
                string ownerName = txtOwnerName.Text.Trim();
                string storeAddress = txtStoreAddress.Text.Trim();
                string licenseId = txtLicenseId.Text.Trim().ToUpper();
                string mobileInput = txtStoreMobile.Text.Trim();
                string cleanMobile = Regex.Replace(mobileInput, @"\D", "");
                if (cleanMobile.Length >= 10) cleanMobile = cleanMobile.Substring(cleanMobile.Length - 10);

                string password = txtStoreOtp.Text.Trim();

                string connectionstring = "Data Source=(localdb)\\MSSQLLocalDB;Initial Catalog=KhedutPlusDB;Integrated Security=True;Connect Timeout=15;";
                try
                {
                    using (SqlConnection con = new SqlConnection(connectionstring))
                    {
                        con.Open();

                        // Check duplicate mobile or license
                        string checkSql = "SELECT COUNT(1) FROM AgroStoreOwners WHERE MobileNumber = @Mobile OR LicenseId = @License";
                        using (SqlCommand chk = new SqlCommand(checkSql, con))
                        {
                            chk.Parameters.AddWithValue("@Mobile", cleanMobile);
                            chk.Parameters.AddWithValue("@License", licenseId);
                            int exists = Convert.ToInt32(chk.ExecuteScalar());
                            if (exists > 0)
                            {
                                lblStoreDbError.Visible = true;
                                lblStoreDbError.Text = "આ મોબાઇલ નંબર અથવા લાયસન્સ ID સાથે એગ્રો સ્ટોર પહેલેથી જ નોંધાયેલ છે. (An agro store with this mobile number or license ID already exists.)";
                                return;
                            }
                        }

                        string hash = Models.DbHelper.HashPassword(password);
                        string defaultStoreEmail = cleanMobile + "@agroshop.in";
                        int newShopId = 0;
                        string[] storeLogos = new string[] { "/Images/stores/kisan_agro.jpg", "/Images/stores/bharat_krushi.jpg", "/Images/stores/patel_seeds.jpg", "/Images/stores/green_valley.jpg", "/Images/stores/sardar_fertilizer.jpg", "/Images/stores/ambika_biotech.jpg", "/Images/stores/organic_earth.jpg", "/Images/stores/khedut_beej.jpg" };
                        string[] ownerAvatars = new string[] { "/Images/avatars/rajesh_kumar_shop.jpg", "/Images/avatars/amit_patel.jpg", "/Images/avatars/vikram_singh_shop.jpg", "/Images/avatars/suresh_kumar.jpg", "/Images/avatars/rajesh_patel.jpg" };
                        Random rnd = new Random();
                        string defaultStoreLogo = storeLogos[rnd.Next(storeLogos.Length)];
                        string defaultOwnerAvatar = ownerAvatars[rnd.Next(ownerAvatars.Length)];

                        string insertSql = @"INSERT INTO AgroStoreOwners (StoreName, OwnerName, StoreAddress, LicenseId, MobileNumber, Email, PasswordHash, ProfilePhoto, AvatarUrl, StoreLogo, Photo, IsVerified, IsActive, CreatedAt) 
                                             VALUES (@StoreName, @OwnerName, @Address, @License, @Mobile, @Email, @PasswordHash, @Avatar, @Avatar, @Logo, @Avatar, 1, 1, GETDATE());
                                             SELECT CAST(SCOPE_IDENTITY() AS INT);";
                        using (SqlCommand cmd = new SqlCommand(insertSql, con))
                        {
                            cmd.Parameters.AddWithValue("@StoreName", storeName);
                            cmd.Parameters.AddWithValue("@OwnerName", ownerName);
                            cmd.Parameters.AddWithValue("@Address", storeAddress);
                            cmd.Parameters.AddWithValue("@License", licenseId);
                            cmd.Parameters.AddWithValue("@Mobile", cleanMobile);
                            cmd.Parameters.AddWithValue("@Email", defaultStoreEmail);
                            cmd.Parameters.AddWithValue("@PasswordHash", hash);
                            cmd.Parameters.AddWithValue("@Avatar", defaultOwnerAvatar);
                            cmd.Parameters.AddWithValue("@Logo", defaultStoreLogo);
                            object res = cmd.ExecuteScalar();
                            if (res != null && res != DBNull.Value)
                            {
                                newShopId = Convert.ToInt32(res);
                            }
                        }

                        if (newShopId > 0)
                        {
                            string storeCode = "store-" + newShopId;
                            string district = "Gujarat";
                            if (!string.IsNullOrEmpty(storeAddress))
                            {
                                string[] parts = storeAddress.Split(new char[] { ',', '-' }, StringSplitOptions.RemoveEmptyEntries);
                                if (parts.Length > 0)
                                {
                                    district = parts[parts.Length - 1].Trim();
                                }
                            }
                            string insertStoreSql = @"INSERT INTO AgroStores (Id, StoreOwnerId, Name, Address, District, Phone, Timings, Rating, ReviewsCount, Services, ImageUrl, BannerUrl, Verified, CreatedAt, IsActive, Tags) 
                                                      VALUES (@StoreId, @OwnerId, @Name, @Address, @District, @Phone, '8:00 AM - 8:30 PM', 4.8, 12, 'Certified Hybrid Seeds, Fertilizers, Pesticides, Farm Machinery', @Img, '/Images/stores/kisan_agro_banner.jpg', 1, GETDATE(), 1, 'Seeds, Fertilizers, Pesticides')";
                            using (SqlCommand storeCmd = new SqlCommand(insertStoreSql, con))
                            {
                                storeCmd.Parameters.AddWithValue("@StoreId", storeCode);
                                storeCmd.Parameters.AddWithValue("@OwnerId", newShopId);
                                storeCmd.Parameters.AddWithValue("@Name", storeName);
                                storeCmd.Parameters.AddWithValue("@Address", storeAddress);
                                storeCmd.Parameters.AddWithValue("@District", district);
                                storeCmd.Parameters.AddWithValue("@Phone", "+91 " + cleanMobile);
                                storeCmd.Parameters.AddWithValue("@Img", defaultStoreLogo);
                                storeCmd.ExecuteNonQuery();
                            }

                            // Automatically seed essential inventory products for newly registered store
                            string insertProductsSql = @"
                                INSERT INTO ShopProducts (StoreId, Sku, Name, Category, Type, NpkRatio, TargetPest, ToxicityLevel, ExpiryDate, Price, CostPrice, StockCurrent, StockMax, Status, ImageUrl, Description, CreatedAt, IsActive, StockLevel)
                                VALUES 
                                (@StoreId, 'SEED-WHT-' + CAST(@OwnerId AS NVARCHAR(10)), 'Certified Hybrid Wheat Seeds (GW-496)', 'Seeds', 'Seed', 'N/A', 'Rust, Blight', 'Safe/Organic', '2027-12-31', 1150.00, 950.00, 150, 500, 'In Stock', '/Images/crops/wheat.jpg', 'High-yielding certified wheat seeds with excellent drought tolerance and grain quality.', GETDATE(), 1, '150 / 500 Bags'),
                                (@StoreId, 'FRT-URE-' + CAST(@OwnerId AS NVARCHAR(10)), 'Neem Coated Urea 46% N', 'Fertilizers', 'Nitrogenous', '46:0:0', 'N/A', 'Non-Toxic', '2028-06-30', 266.50, 240.00, 200, 500, 'In Stock', '/Images/fertilizer/urea.png', 'Government subsidized neem-coated prilled urea providing sustained nitrogen release.', GETDATE(), 1, '200 / 500 Bags'),
                                (@StoreId, 'FRT-DAP-' + CAST(@OwnerId AS NVARCHAR(10)), 'DAP Fertilizer 18-46-0', 'Fertilizers', 'Complex', '18:46:0', 'N/A', 'Non-Toxic', '2028-04-30', 1350.00, 1200.00, 100, 400, 'In Stock', '/Images/fertilizer/dap.png', 'High phosphorus fertilizer essential for early root development and tillering.', GETDATE(), 1, '100 / 400 Bags'),
                                (@StoreId, 'PST-MAN-' + CAST(@OwnerId AS NVARCHAR(10)), 'Mancozeb 75% WP Broad Spectrum Fungicide', 'Pesticides', 'Fungicide', 'N/A', 'Leaf Spot, Blight', 'Moderate Toxicity', '2027-08-31', 680.00, 550.00, 45, 150, 'In Stock', '/Images/pesticides/mancozeb.png', 'Contact protective fungicide for broad-spectrum prevention of fungal plant diseases.', GETDATE(), 1, '45 / 150 Kg'),
                                (@StoreId, 'PST-CHL-' + CAST(@OwnerId AS NVARCHAR(10)), 'Chlorpyrifos 20% EC Insecticide', 'Pesticides', 'Insecticide', 'N/A', 'Termites, Stem Borer', 'Moderate Toxicity', '2027-05-31', 540.00, 420.00, 30, 100, 'In Stock', '/Images/pesticides/chlorpyrifos.png', 'Broad-spectrum insecticide for control of soil and foliar pests.', GETDATE(), 1, '30 / 100 L'),
                                (@StoreId, 'FRT-BIO-' + CAST(@OwnerId AS NVARCHAR(10)), 'Organic Bio-Fertilizer Liquid', 'Fertilizers', 'Organic/Bio', 'N/A', 'N/A', 'Safe/Organic', '2026-11-30', 450.00, 320.00, 75, 200, 'In Stock', '/Images/fertilizer/bio.png', 'Rhizobium and Azotobacter bacterial inoculant to enhance soil biological health.', GETDATE(), 1, '75 / 200 L');";
                            using (SqlCommand prodCmd = new SqlCommand(insertProductsSql, con))
                            {
                                prodCmd.Parameters.AddWithValue("@StoreId", storeCode);
                                prodCmd.Parameters.AddWithValue("@OwnerId", newShopId);
                                prodCmd.ExecuteNonQuery();
                            }
                        }

                        con.Close();

                        // Reload memory DataStore
                        Models.DataStore.LoadFromDatabase();

                        Session["UserRole"] = "Shop";
                        Session["ShopId"] = newShopId;
                        Session["UserMobile"] = cleanMobile;
                        Session["StoreName"] = storeName;
                        Session["ShopName"] = storeName;
                        Session["ShopOwnerName"] = ownerName;
                        pnlStoreSuccess.Visible = true;
                        Response.Redirect("/Shop/Dashboard.aspx");
                        return;
                    }
                }
                catch (Exception ex)
                {
                    lblStoreDbError.Visible = true;
                    lblStoreDbError.Text = "Database registration error: " + ex.Message;
                }
            }
        }
    }
}
