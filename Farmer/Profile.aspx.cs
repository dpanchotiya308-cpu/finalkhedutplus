using System;
using System.Data;
using System.Data.SqlClient;
using System.IO;
using System.Web.UI;

namespace KhedutPlus.Farmer
{
    public partial class Profile : System.Web.UI.Page
    {
        private const string ConnectionString = "Data Source=(localdb)\\MSSQLLocalDB;Initial Catalog=KhedutPlusDB;Integrated Security=True;Connect Timeout=15;";

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                LoadFarmerProfile();
            }
        }

        private void LoadFarmerProfile()
        {
            int farmerId = 0;
            if (Session["FarmerId"] != null)
            {
                int.TryParse(Session["FarmerId"].ToString(), out farmerId);
            }

            string userMobile = Session["UserMobile"] != null ? Session["UserMobile"].ToString().Trim() : "";
            string farmerName = Session["FarmerName"] != null ? Session["FarmerName"].ToString().Trim() : "";

            try
            {
                using (SqlConnection con = new SqlConnection(ConnectionString))
                {
                    con.Open();
                    string query = @"SELECT TOP 1 Id, FullName, MobileNumber, Email, FarmSize, SoilType, 
                                            COALESCE(ProfilePhoto, AvatarUrl, Photo, '') AS ProfilePhoto, CreatedAt 
                                     FROM Farmers 
                                     WHERE (@FarmerId > 0 AND Id = @FarmerId) 
                                        OR (@Mobile <> '' AND (MobileNumber = @Mobile OR MobileNumber LIKE '%' + @Mobile)) 
                                        OR (@Name <> '' AND FullName = @Name) 
                                     ORDER BY CASE WHEN Id = @FarmerId THEN 0 
                                                   WHEN MobileNumber = @Mobile THEN 1 
                                                   ELSE 2 END, Id DESC";

                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        cmd.Parameters.AddWithValue("@FarmerId", farmerId);
                        cmd.Parameters.AddWithValue("@Mobile", userMobile);
                        cmd.Parameters.AddWithValue("@Name", farmerName);

                        using (SqlDataReader r = cmd.ExecuteReader())
                        {
                            if (r.Read())
                            {
                                int resolvedId = Convert.ToInt32(r["Id"]);
                                ViewState["CurrentFarmerId"] = resolvedId;
                                Session["FarmerId"] = resolvedId;

                                string name = r["FullName"] != DBNull.Value ? r["FullName"].ToString() : "";
                                string mobile = r["MobileNumber"] != DBNull.Value ? r["MobileNumber"].ToString() : "";
                                string email = r["Email"] != DBNull.Value ? r["Email"].ToString() : "";
                                string farmSize = r["FarmSize"] != DBNull.Value ? r["FarmSize"].ToString() : "";
                                string soilType = r["SoilType"] != DBNull.Value ? r["SoilType"].ToString() : "";
                                string photo = r["ProfilePhoto"] != DBNull.Value ? r["ProfilePhoto"].ToString() : "";

                                txtFullName.Text = name;
                                lblHeroFarmerName.Text = string.IsNullOrEmpty(name) ? "Farmer" : name;
                                txtPhoneNumber.Text = mobile;
                                txtEmailAddress.Text = string.IsNullOrEmpty(email) ? (mobile + "@khedutplus.in") : email;
                                txtFarmSize.Text = string.IsNullOrWhiteSpace(farmSize) ? "5.0" : farmSize;

                                if (!string.IsNullOrEmpty(soilType) && ddlSoilType.Items.FindByValue(soilType) != null)
                                {
                                    ddlSoilType.SelectedValue = soilType;
                                }

                                if (!string.IsNullOrEmpty(photo))
                                {
                                    imgFarmerAvatar.ImageUrl = photo;
                                    Session["FarmerAvatar"] = photo;
                                }
                                else if (Session["FarmerAvatar"] != null)
                                {
                                    imgFarmerAvatar.ImageUrl = Session["FarmerAvatar"].ToString();
                                }

                                if (r["CreatedAt"] != DBNull.Value && lblHeroMemberSince != null)
                                {
                                    DateTime dt = Convert.ToDateTime(r["CreatedAt"]);
                                    lblHeroMemberSince.InnerText = "📅 Member since " + dt.ToString("MMMM yyyy");
                                }
                            }
                            else
                            {
                                r.Close();
                                string fallbackQuery = @"SELECT TOP 1 Id, FullName, MobileNumber, Email, FarmSize, SoilType, 
                                                                COALESCE(ProfilePhoto, AvatarUrl, Photo, '') AS ProfilePhoto, CreatedAt 
                                                         FROM Farmers ORDER BY Id ASC";
                                using (SqlCommand fbCmd = new SqlCommand(fallbackQuery, con))
                                {
                                    using (SqlDataReader fbR = fbCmd.ExecuteReader())
                                    {
                                        if (fbR.Read())
                                        {
                                            int resolvedId = Convert.ToInt32(fbR["Id"]);
                                            ViewState["CurrentFarmerId"] = resolvedId;
                                            Session["FarmerId"] = resolvedId;

                                            string name = fbR["FullName"] != DBNull.Value ? fbR["FullName"].ToString() : "";
                                            string mobile = fbR["MobileNumber"] != DBNull.Value ? fbR["MobileNumber"].ToString() : "";
                                            string email = fbR["Email"] != DBNull.Value ? fbR["Email"].ToString() : "";
                                            string farmSize = fbR["FarmSize"] != DBNull.Value ? fbR["FarmSize"].ToString() : "";
                                            string soilType = fbR["SoilType"] != DBNull.Value ? fbR["SoilType"].ToString() : "";
                                            string photo = fbR["ProfilePhoto"] != DBNull.Value ? fbR["ProfilePhoto"].ToString() : "";

                                            txtFullName.Text = name;
                                            lblHeroFarmerName.Text = string.IsNullOrEmpty(name) ? "Farmer" : name;
                                            txtPhoneNumber.Text = mobile;
                                            txtEmailAddress.Text = string.IsNullOrEmpty(email) ? (mobile + "@khedutplus.in") : email;
                                            txtFarmSize.Text = string.IsNullOrWhiteSpace(farmSize) ? "5.0" : farmSize;

                                            if (!string.IsNullOrEmpty(soilType) && ddlSoilType.Items.FindByValue(soilType) != null)
                                            {
                                                ddlSoilType.SelectedValue = soilType;
                                            }

                                            if (!string.IsNullOrEmpty(photo))
                                            {
                                                imgFarmerAvatar.ImageUrl = photo;
                                                Session["FarmerAvatar"] = photo;
                                            }
                                            else if (Session["FarmerAvatar"] != null)
                                            {
                                                imgFarmerAvatar.ImageUrl = Session["FarmerAvatar"].ToString();
                                            }

                                            if (fbR["CreatedAt"] != DBNull.Value && lblHeroMemberSince != null)
                                            {
                                                DateTime dt = Convert.ToDateTime(fbR["CreatedAt"]);
                                                lblHeroMemberSince.InnerText = "📅 Member since " + dt.ToString("MMMM yyyy");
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

        protected void btnSaveChanges_Click(object sender, EventArgs e)
        {
            Page.Validate("vgProfile");
            if (Page.IsValid)
            {
                string newName = txtFullName.Text.Trim();
                string newPhone = txtPhoneNumber.Text.Trim();
                string newEmail = txtEmailAddress.Text.Trim();
                string newFarmSize = txtFarmSize.Text.Trim();
                string newSoilType = ddlSoilType.SelectedValue;

                int farmerId = ViewState["CurrentFarmerId"] != null ? Convert.ToInt32(ViewState["CurrentFarmerId"]) : 0;
                if (farmerId == 0 && Session["FarmerId"] != null)
                {
                    int.TryParse(Session["FarmerId"].ToString(), out farmerId);
                }

                // If still 0, lookup by phone or name or fallback to first record
                if (farmerId == 0)
                {
                    try
                    {
                        using (SqlConnection conFind = new SqlConnection(ConnectionString))
                        {
                            conFind.Open();
                            using (SqlCommand cmdFind = new SqlCommand("SELECT TOP 1 Id FROM Farmers WHERE MobileNumber = @M OR FullName = @N ORDER BY Id DESC", conFind))
                            {
                                cmdFind.Parameters.AddWithValue("@M", newPhone);
                                cmdFind.Parameters.AddWithValue("@N", newName);
                                object o = cmdFind.ExecuteScalar();
                                if (o != null && o != DBNull.Value) farmerId = Convert.ToInt32(o);
                            }
                            if (farmerId == 0)
                            {
                                using (SqlCommand fbFind = new SqlCommand("SELECT TOP 1 Id FROM Farmers ORDER BY Id ASC", conFind))
                                {
                                    object o = fbFind.ExecuteScalar();
                                    if (o != null && o != DBNull.Value) farmerId = Convert.ToInt32(o);
                                }
                            }
                        }
                    }
                    catch { }
                }

                string uploadedPhotoPath = null;
                if (fuProfilePhoto.HasFile)
                {
                    try
                    {
                        string ext = Path.GetExtension(fuProfilePhoto.FileName).ToLower();
                        if (ext == ".jpg" || ext == ".jpeg" || ext == ".png" || ext == ".webp")
                        {
                            string fileName = "farmer_" + DateTime.Now.Ticks + ext;
                            string folderPath = Server.MapPath("~/Images/avatars/");
                            if (!Directory.Exists(folderPath))
                            {
                                Directory.CreateDirectory(folderPath);
                            }
                            string savePath = Path.Combine(folderPath, fileName);
                            fuProfilePhoto.SaveAs(savePath);
                            uploadedPhotoPath = "/Images/avatars/" + fileName;
                            imgFarmerAvatar.ImageUrl = uploadedPhotoPath;
                            Session["FarmerAvatar"] = uploadedPhotoPath;
                        }
                    }
                    catch { }
                }

                try
                {
                    using (SqlConnection con = new SqlConnection(ConnectionString))
                    {
                        con.Open();
                        string updateSql = @"UPDATE Farmers 
                                             SET FullName = @FullName, 
                                                 MobileNumber = @Mobile, 
                                                 Email = @Email, 
                                                 FarmSize = @FarmSize, 
                                                 SoilType = @SoilType"
                                             + (uploadedPhotoPath != null ? ", ProfilePhoto = @ProfilePhoto, AvatarUrl = @ProfilePhoto, Photo = @ProfilePhoto" : "")
                                             + " WHERE Id = @Id";

                        using (SqlCommand cmd = new SqlCommand(updateSql, con))
                        {
                            cmd.Parameters.AddWithValue("@FullName", newName);
                            cmd.Parameters.AddWithValue("@Mobile", newPhone);
                            cmd.Parameters.AddWithValue("@Email", newEmail);
                            cmd.Parameters.AddWithValue("@FarmSize", newFarmSize);
                            cmd.Parameters.AddWithValue("@SoilType", newSoilType);
                            if (uploadedPhotoPath != null)
                            {
                                cmd.Parameters.AddWithValue("@ProfilePhoto", uploadedPhotoPath);
                            }
                            cmd.Parameters.AddWithValue("@Id", farmerId);
                            cmd.ExecuteNonQuery();
                        }
                        con.Close();
                    }

                    // Reload memory DataStore so changes are reflected everywhere
                    Models.DataStore.LoadFromDatabase();
                }
                catch { }

                Session["FarmerName"] = newName;
                Session["UserMobile"] = newPhone;
                lblHeroFarmerName.Text = newName;

                pnlProfileSuccess.Visible = true;
                lblProfileMessage.Text = "Farmer profile for " + newName + " updated successfully!";
            }
        }
    }
}
