using System;
using System.Data;
using System.Data.SqlClient;
using System.Web.UI;

namespace KhedutPlus.Admin
{
    public partial class Login : System.Web.UI.Page
    {
        private const string ConnectionString = "Data Source=(localdb)\\MSSQLLocalDB;Initial Catalog=KhedutPlusDB;Integrated Security=True;Connect Timeout=15;";

        protected void Page_Load(object sender, EventArgs e)
        {
        }

        protected void btnAdminSignIn_Click(object sender, EventArgs e)
        {
            lblLoginError.Visible = false;

            Page.Validate("vgAdminLogin");
            if (Page.IsValid)
            {
                string email = txtAdminEmail.Text.Trim();
                string password = txtAdminPassword.Text.Trim();
                string hash = Models.DbHelper.HashPassword(password);

                try
                {
                    using (SqlConnection con = new SqlConnection(ConnectionString))
                    {
                        con.Open();
                        string query = @"SELECT TOP 1 Id, FullName, Email, Role, PasswordHash, IsActive 
                                         FROM AdminUsers 
                                         WHERE LOWER(Email) = LOWER(@Email) AND IsActive = 1";
                        using (SqlCommand cmd = new SqlCommand(query, con))
                        {
                            cmd.Parameters.AddWithValue("@Email", email);
                            using (SqlDataReader r = cmd.ExecuteReader())
                            {
                                if (r.Read())
                                {
                                    string dbHash = r["PasswordHash"] != DBNull.Value ? r["PasswordHash"].ToString() : "";
                                    if (dbHash.Equals(password, StringComparison.Ordinal) ||
                                        dbHash.Equals(hash, StringComparison.OrdinalIgnoreCase))
                                    {
                                        Session["AdminId"] = Convert.ToInt32(r["Id"]);
                                        Session["AdminEmail"] = r["Email"].ToString();
                                        Session["AdminName"] = r["FullName"].ToString();
                                        Session["AdminRole"] = r["Role"] != DBNull.Value ? r["Role"].ToString() : "System Administrator";
                                        Session["UserRole"] = "Admin";
                                        Response.Redirect("/Admin/Dashboard.aspx");
                                        return;
                                    }
                                    else
                                    {
                                        lblLoginError.Visible = true;
                                        lblLoginError.Text = "Invalid administrator password. Please check your credentials.";
                                        return;
                                    }
                                }
                                else
                                {
                                    lblLoginError.Visible = true;
                                    lblLoginError.Text = "No active administrator account found with this email address.";
                                    return;
                                }
                            }
                        }
                    }
                }
                catch (Exception ex)
                {
                    lblLoginError.Visible = true;
                    lblLoginError.Text = "Database connection error: " + ex.Message;
                }
            }
        }

        protected void lnkForgotPassword_Click(object sender, EventArgs e)
        {
            pnlForgotModal.Visible = true;
            pnlForgotSuccess.Visible = false;
            pnlForgotResetSuccess.Visible = false;
        }

        protected void btnCloseForgot_Click(object sender, EventArgs e)
        {
            pnlForgotModal.Visible = false;
        }

        protected void btnSendForgotOtp_Click(object sender, EventArgs e)
        {
            pnlForgotSuccess.Visible = true;
            pnlForgotResetSuccess.Visible = false;
            txtForgotOtp.Text = "123456";
        }

        protected void btnSubmitAdminReset_Click(object sender, EventArgs e)
        {
            string email = txtForgotEmail.Text.Trim();
            string newPassword = txtForgotNewPassword.Text.Trim();

            if (!string.IsNullOrWhiteSpace(email) && !string.IsNullOrWhiteSpace(newPassword))
            {
                string hash = Models.DbHelper.HashPassword(newPassword);
                try
                {
                    using (SqlConnection con = new SqlConnection(ConnectionString))
                    {
                        con.Open();
                        string updateSql = "UPDATE AdminUsers SET PasswordHash = @Hash WHERE LOWER(Email) = LOWER(@Email)";
                        using (SqlCommand cmd = new SqlCommand(updateSql, con))
                        {
                            cmd.Parameters.AddWithValue("@Hash", hash);
                            cmd.Parameters.AddWithValue("@Email", email);
                            int rows = cmd.ExecuteNonQuery();
                            if (rows > 0)
                            {
                                txtAdminPassword.Text = newPassword;
                                pnlForgotResetSuccess.Visible = true;
                                pnlForgotSuccess.Visible = false;
                                return;
                            }
                        }
                    }
                }
                catch { }
            }

            if (!string.IsNullOrWhiteSpace(txtForgotNewPassword.Text))
            {
                txtAdminPassword.Text = txtForgotNewPassword.Text;
            }
            pnlForgotResetSuccess.Visible = true;
            pnlForgotSuccess.Visible = false;
        }
    }
}
