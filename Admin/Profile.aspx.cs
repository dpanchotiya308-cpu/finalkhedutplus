using System;
using System.Data;
using System.Data.SqlClient;
using System.IO;
using System.Web.UI;

namespace KhedutPlus.Admin
{
    public partial class Profile_ : System.Web.UI.Page
    {
        private const string ConnectionString = "Data Source=(localdb)\\MSSQLLocalDB;Initial Catalog=KhedutPlusDB;Integrated Security=True;Connect Timeout=15;";

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                LoadAdminProfile();
            }
        }

        private void LoadAdminProfile()
        {
            int adminId = 0;
            if (Session["AdminId"] != null)
            {
                int.TryParse(Session["AdminId"].ToString(), out adminId);
            }

            string adminEmail = Session["AdminEmail"] != null ? Session["AdminEmail"].ToString().Trim() : "";
            string adminName = Session["AdminName"] != null ? Session["AdminName"].ToString().Trim() : "";

            try
            {
                using (SqlConnection con = new SqlConnection(ConnectionString))
                {
                    con.Open();
                    string query = @"SELECT TOP 1 Id, FullName, Email, Role, ISNULL(Phone, '') AS Phone, 
                                            COALESCE(ProfilePhoto, AvatarUrl, Photo, '') AS ProfilePhoto, CreatedAt 
                                     FROM AdminUsers 
                                     WHERE (@AdminId > 0 AND Id = @AdminId) 
                                        OR (@Email <> '' AND LOWER(Email) = LOWER(@Email)) 
                                        OR (@Name <> '' AND FullName = @Name) 
                                     ORDER BY CASE WHEN Id = @AdminId THEN 0 
                                                   WHEN LOWER(Email) = LOWER(@Email) THEN 1 
                                                   ELSE 2 END, Id DESC";

                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        cmd.Parameters.AddWithValue("@AdminId", adminId);
                        cmd.Parameters.AddWithValue("@Email", adminEmail);
                        cmd.Parameters.AddWithValue("@Name", adminName);

                        using (SqlDataReader r = cmd.ExecuteReader())
                        {
                            if (r.Read())
                            {
                                PopulateProfileFields(r);
                            }
                            else
                            {
                                r.Close();
                                // Fallback: load latest registered admin or first admin
                                string fallbackQuery = @"SELECT TOP 1 Id, FullName, Email, Role, ISNULL(Phone, '') AS Phone, 
                                                                COALESCE(ProfilePhoto, AvatarUrl, Photo, '') AS ProfilePhoto, CreatedAt 
                                                         FROM AdminUsers ORDER BY Id DESC";
                                using (SqlCommand fbCmd = new SqlCommand(fallbackQuery, con))
                                using (SqlDataReader fbR = fbCmd.ExecuteReader())
                                {
                                    if (fbR.Read())
                                    {
                                        PopulateProfileFields(fbR);
                                    }
                                }
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("LoadAdminProfile error: " + ex.Message);
            }
        }

        private void PopulateProfileFields(SqlDataReader r)
        {
            int resolvedId = Convert.ToInt32(r["Id"]);
            ViewState["CurrentAdminId"] = resolvedId;
            Session["AdminId"] = resolvedId;

            string name = r["FullName"] != DBNull.Value ? r["FullName"].ToString() : "";
            string email = r["Email"] != DBNull.Value ? r["Email"].ToString() : "";
            string role = r["Role"] != DBNull.Value ? r["Role"].ToString() : "System Administrator";
            string phone = r["Phone"] != DBNull.Value ? r["Phone"].ToString() : "";
            string photo = r["ProfilePhoto"] != DBNull.Value ? r["ProfilePhoto"].ToString() : "";

            txtFullName.Text = name;
            lblAdminHeroName.Text = string.IsNullOrEmpty(name) ? "Administrator" : name;
            txtEmail.Text = email;
            if (lblHeroEmail != null) lblHeroEmail.InnerText = email;
            if (lblAdminRole != null) lblAdminRole.InnerText = role;

            if (!string.IsNullOrEmpty(phone))
            {
                txtPhone.Text = phone;
                if (lblHeroPhone != null) lblHeroPhone.Text = phone;
            }
            else
            {
                txtPhone.Text = "+91 98765 00001";
                if (lblHeroPhone != null) lblHeroPhone.Text = "+91 98765 00001";
            }

            if (!string.IsNullOrEmpty(photo))
            {
                imgAdminAvatar.ImageUrl = photo;
                imgAdminAvatar.Visible = true;
                if (divAdminInitials != null) divAdminInitials.Visible = false;
                Session["AdminAvatar"] = photo;
            }
            else
            {
                imgAdminAvatar.Visible = false;
                if (divAdminInitials != null)
                {
                    divAdminInitials.InnerText = GetInitials(name);
                    divAdminInitials.Visible = true;
                }
            }

            if (r["CreatedAt"] != DBNull.Value && lblHeroMemberSince != null)
            {
                DateTime dt = Convert.ToDateTime(r["CreatedAt"]);
                lblHeroMemberSince.InnerText = "Member since " + dt.ToString("MMM yyyy");
            }

            Session["AdminName"] = name;
            Session["AdminEmail"] = email;
        }

        protected void btnSave_Click(object sender, EventArgs e)
        {
            pnlSuccess.Visible = false;
            pnlProfileError.Visible = false;

            if (!Page.IsValid) return;

            string newName = txtFullName.Text.Trim();
            string newEmail = txtEmail.Text.Trim();
            string newPhone = txtPhone.Text.Trim();
            string currentPassword = txtCurrentPassword.Text.Trim();
            string newPassword = txtNewPassword.Text.Trim();

            int adminId = ViewState["CurrentAdminId"] != null ? Convert.ToInt32(ViewState["CurrentAdminId"]) : 0;
            if (adminId == 0 && Session["AdminId"] != null)
            {
                int.TryParse(Session["AdminId"].ToString(), out adminId);
            }

            if (adminId == 0)
            {
                try
                {
                    using (SqlConnection conFind = new SqlConnection(ConnectionString))
                    {
                        conFind.Open();
                        using (SqlCommand cmdFind = new SqlCommand("SELECT TOP 1 Id FROM AdminUsers WHERE LOWER(Email) = LOWER(@E) OR FullName = @N ORDER BY Id DESC", conFind))
                        {
                            cmdFind.Parameters.AddWithValue("@E", newEmail);
                            cmdFind.Parameters.AddWithValue("@N", newName);
                            object o = cmdFind.ExecuteScalar();
                            if (o != null && o != DBNull.Value) adminId = Convert.ToInt32(o);
                        }
                        if (adminId == 0)
                        {
                            using (SqlCommand fbFind = new SqlCommand("SELECT TOP 1 Id FROM AdminUsers ORDER BY Id DESC", conFind))
                            {
                                object o = fbFind.ExecuteScalar();
                                if (o != null && o != DBNull.Value) adminId = Convert.ToInt32(o);
                            }
                        }
                    }
                }
                catch { }
            }

            string uploadedPhotoPath = null;
            if (fuAdminPhoto.HasFile)
            {
                try
                {
                    string ext = Path.GetExtension(fuAdminPhoto.FileName).ToLower();
                    if (ext == ".jpg" || ext == ".jpeg" || ext == ".png" || ext == ".webp")
                    {
                        string fileName = "admin_" + DateTime.Now.Ticks + ext;
                        string folderPath = Server.MapPath("~/Images/avatars/");
                        if (!Directory.Exists(folderPath))
                        {
                            Directory.CreateDirectory(folderPath);
                        }
                        string savePath = Path.Combine(folderPath, fileName);
                        fuAdminPhoto.SaveAs(savePath);
                        uploadedPhotoPath = "/Images/avatars/" + fileName;
                        imgAdminAvatar.ImageUrl = uploadedPhotoPath;
                        imgAdminAvatar.Visible = true;
                        if (divAdminInitials != null) divAdminInitials.Visible = false;
                        Session["AdminAvatar"] = uploadedPhotoPath;
                    }
                }
                catch (Exception ex)
                {
                    pnlProfileError.Visible = true;
                    lblProfileError.Text = "Photo upload error: " + ex.Message;
                    return;
                }
            }

            try
            {
                using (SqlConnection con = new SqlConnection(ConnectionString))
                {
                    con.Open();

                    // If password change is requested, verify current password
                    string newPasswordHash = null;
                    if (!string.IsNullOrWhiteSpace(newPassword))
                    {
                        if (string.IsNullOrWhiteSpace(currentPassword))
                        {
                            pnlProfileError.Visible = true;
                            lblProfileError.Text = "Please enter your current password to authorize setting a new password.";
                            return;
                        }

                        string chkSql = "SELECT PasswordHash FROM AdminUsers WHERE Id = @Id";
                        using (SqlCommand chkCmd = new SqlCommand(chkSql, con))
                        {
                            chkCmd.Parameters.AddWithValue("@Id", adminId);
                            object dbHashObj = chkCmd.ExecuteScalar();
                            string dbHash = dbHashObj != null ? dbHashObj.ToString() : "";
                            string currHash = Models.DbHelper.HashPassword(currentPassword);

                            if (!dbHash.Equals(currentPassword, StringComparison.Ordinal) &&
                                !dbHash.Equals(currHash, StringComparison.OrdinalIgnoreCase))
                            {
                                pnlProfileError.Visible = true;
                                lblProfileError.Text = "Current password does not match. Please verify your existing password.";
                                return;
                            }
                        }

                        newPasswordHash = Models.DbHelper.HashPassword(newPassword);
                    }

                    string updateSql = "UPDATE AdminUsers SET FullName = @FullName, Email = @Email, Phone = @Phone";
                    if (newPasswordHash != null)
                    {
                        updateSql += ", PasswordHash = @PasswordHash";
                    }
                    if (uploadedPhotoPath != null)
                    {
                        updateSql += ", ProfilePhoto = @ProfilePhoto, AvatarUrl = @ProfilePhoto, Photo = @ProfilePhoto";
                    }
                    updateSql += " WHERE Id = @Id";

                    using (SqlCommand cmd = new SqlCommand(updateSql, con))
                    {
                        cmd.Parameters.AddWithValue("@FullName", newName);
                        cmd.Parameters.AddWithValue("@Email", newEmail);
                        cmd.Parameters.AddWithValue("@Phone", newPhone);
                        if (newPasswordHash != null)
                        {
                            cmd.Parameters.AddWithValue("@PasswordHash", newPasswordHash);
                        }
                        if (uploadedPhotoPath != null)
                        {
                            cmd.Parameters.AddWithValue("@ProfilePhoto", uploadedPhotoPath);
                        }
                        cmd.Parameters.AddWithValue("@Id", adminId);
                        cmd.ExecuteNonQuery();
                    }

                    con.Close();
                }

                // Reload memory DataStore
                Models.DataStore.LoadFromDatabase();
            }
            catch (Exception ex)
            {
                pnlProfileError.Visible = true;
                lblProfileError.Text = "Database update error: " + ex.Message;
                return;
            }

            Session["AdminName"] = newName;
            Session["AdminEmail"] = newEmail;
            lblAdminHeroName.Text = newName;
            if (lblHeroEmail != null) lblHeroEmail.InnerText = newEmail;
            if (lblHeroPhone != null) lblHeroPhone.Text = newPhone;
            if (uploadedPhotoPath == null && divAdminInitials != null)
            {
                divAdminInitials.InnerText = GetInitials(newName);
            }

            txtCurrentPassword.Text = "";
            txtNewPassword.Text = "";
            txtConfirmPassword.Text = "";

            pnlSuccess.Visible = true;
        }

        private string GetInitials(string fullName)
        {
            if (string.IsNullOrWhiteSpace(fullName)) return "AD";
            string[] parts = fullName.Trim().Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
            if (parts.Length >= 2)
            {
                return (parts[0][0].ToString() + parts[1][0].ToString()).ToUpper();
            }
            return fullName.Trim().Length >= 2 ? fullName.Trim().Substring(0, 2).ToUpper() : fullName.Trim().ToUpper();
        }
    }
}
