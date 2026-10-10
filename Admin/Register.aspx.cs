using System;
using System.Data;
using System.Data.SqlClient;
using System.Text.RegularExpressions;
using System.Web.UI;

namespace KhedutPlus.Admin
{
    public partial class Register : System.Web.UI.Page
    {
        private const string ConnectionString = "Data Source=(localdb)\\MSSQLLocalDB;Initial Catalog=KhedutPlusDB;Integrated Security=True;Connect Timeout=15;";

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                txtAdminFullName.Text = "";
                txtOfficialEmail.Text = "";
                txtRegPassword.Text = "";
            }
        }

        protected void cvOfficialEmail_ServerValidate(object source, System.Web.UI.WebControls.ServerValidateEventArgs args)
        {
            if (string.IsNullOrWhiteSpace(args.Value)) { args.IsValid = false; return; }
            args.IsValid = Regex.IsMatch(args.Value.Trim(), @"^[\w\.-]+@[\w\.-]+\.\w{2,4}$");
        }

        protected void btnCreateAdminAccount_Click(object sender, EventArgs e)
        {
            lblDbError.Visible = false;
            pnlRegSuccess.Visible = false;

            Page.Validate("vgAdminReg");
            if (Page.IsValid)
            {
                string fullName = txtAdminFullName.Text.Trim();
                string email = txtOfficialEmail.Text.Trim().ToLower();
                string role = ddlAdminRole.SelectedValue;
                string password = txtRegPassword.Text.Trim();
                string hash = Models.DbHelper.HashPassword(password);
                int newAdminId = 0;

                try
                {
                    using (SqlConnection con = new SqlConnection(ConnectionString))
                    {
                        con.Open();

                        // Check duplicate email
                        string checkSql = "SELECT COUNT(1) FROM AdminUsers WHERE LOWER(Email) = LOWER(@Email)";
                        using (SqlCommand chk = new SqlCommand(checkSql, con))
                        {
                            chk.Parameters.AddWithValue("@Email", email);
                            int exists = Convert.ToInt32(chk.ExecuteScalar());
                            if (exists > 0)
                            {
                                lblDbError.Visible = true;
                                lblDbError.Text = "An administrator account with this email address already exists.";
                                return;
                            }
                        }

                        string query = @"INSERT INTO AdminUsers (FullName, Email, Role, PasswordHash, ProfilePhoto, AvatarUrl, Photo, IsActive, CreatedAt) 
                                         VALUES (@FullName, @Email, @Role, @PasswordHash, '/Images/avatars/ramesh_profile.jpg', '/Images/avatars/ramesh_profile.jpg', '/Images/avatars/ramesh_profile.jpg', 1, GETDATE());
                                         SELECT CAST(SCOPE_IDENTITY() AS INT);";
                        using (SqlCommand cmd = new SqlCommand(query, con))
                        {
                            cmd.Parameters.AddWithValue("@FullName", fullName);
                            cmd.Parameters.AddWithValue("@Email", email);
                            cmd.Parameters.AddWithValue("@Role", role);
                            cmd.Parameters.AddWithValue("@PasswordHash", hash);
                            object res = cmd.ExecuteScalar();
                            if (res != null && res != DBNull.Value)
                            {
                                newAdminId = Convert.ToInt32(res);
                            }
                        }
                        con.Close();
                    }

                    // Reload memory DataStore
                    Models.DataStore.LoadFromDatabase();

                    Session["AdminId"] = newAdminId;
                    Session["AdminEmail"] = email;
                    Session["AdminName"] = fullName;
                    Session["AdminRole"] = role;
                    Session["UserRole"] = "Admin";
                    pnlRegSuccess.Visible = true;
                    Response.Redirect("/Admin/Dashboard.aspx");
                    return;
                }
                catch (Exception ex)
                {
                    lblDbError.Visible = true;
                    lblDbError.Text = "Database registration error: " + ex.Message;
                }
            }
        }
    }
}
