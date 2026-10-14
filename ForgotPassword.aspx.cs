using System;
using System.Data.SqlClient;
using System.Web.UI;

namespace KhedutPlus
{
    public partial class ForgotPassword : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                ViewState["SelectedRole"] = "Farmer";
            }
        }

        protected void btnRoleFarmer_Click(object sender, EventArgs e)
        {
            ViewState["SelectedRole"] = "Farmer";
            btnRoleFarmer.CssClass = "role-btn active";
            btnRoleShop.CssClass = "role-btn";
        }

        protected void btnRoleShop_Click(object sender, EventArgs e)
        {
            ViewState["SelectedRole"] = "Shop";
            btnRoleFarmer.CssClass = "role-btn";
            btnRoleShop.CssClass = "role-btn active";
        }

        protected void btnSendOtp_Click(object sender, EventArgs e)
        {
            if (!string.IsNullOrWhiteSpace(txtMobileNumber.Text))
            {
                pnlOtpSentInfo.Visible = true;
                txtOtpCode.Text = "123456";
            }
        }

        protected void btnResetPassword_Click(object sender, EventArgs e)
        {
            Page.Validate("vgForgot");
            if (Page.IsValid)
            {
                string role = ViewState["SelectedRole"] as string ?? "Farmer";
                string mobileInput = txtMobileNumber.Text.Trim();
                string cleanMobile = System.Text.RegularExpressions.Regex.Replace(mobileInput, @"\D", "");
                if (cleanMobile.Length >= 10) cleanMobile = cleanMobile.Substring(cleanMobile.Length - 10);

                string newPwd = txtNewPassword.Text.Trim();
                string pwdHash = Models.DbHelper.HashPassword(newPwd);

                string connectionstring = "Data Source=(LocalDB)\\MSSQLLocalDB;Initial Catalog=KhedutPlusDB;Integrated Security=True;Connect Timeout=15;";
                try
                {
                    using (SqlConnection con = new SqlConnection(connectionstring))
                    {
                        con.Open();
                        string tbl = role == "Shop" ? "AgroStoreOwners" : "Farmers";
                        
                        // First verify user exists
                        string checkSql = "SELECT COUNT(1) FROM " + tbl + " WHERE MobileNumber = @Mobile OR MobileNumber LIKE '%' + @Mobile";
                        using (SqlCommand chk = new SqlCommand(checkSql, con))
                        {
                            chk.Parameters.AddWithValue("@Mobile", cleanMobile);
                            int exists = Convert.ToInt32(chk.ExecuteScalar());
                            if (exists == 0)
                            {
                                lblForgotError.Visible = true;
                                lblForgotError.Text = "આ મોબાઇલ નંબર સાથે કોઈ ખાતું મળ્યું નથી. (Mobile number not registered.)";
                                return;
                            }
                        }

                        string query = "UPDATE " + tbl + " SET PasswordHash = @PasswordHash WHERE MobileNumber = @Mobile OR MobileNumber LIKE '%' + @Mobile";
                        using (SqlCommand cmd = new SqlCommand(query, con))
                        {
                            cmd.Parameters.AddWithValue("@PasswordHash", pwdHash);
                            cmd.Parameters.AddWithValue("@Mobile", cleanMobile);
                            cmd.ExecuteNonQuery();
                        }
                        con.Close();
                    }
                }
                catch (Exception ex)
                {
                    lblForgotError.Visible = true;
                    lblForgotError.Text = "Database error: " + ex.Message;
                    return;
                }

                pnlSuccessReset.Visible = true;
                pnlOtpSentInfo.Visible = false;
                lblForgotError.Visible = false;

                // Clear input fields
                txtMobileNumber.Text = "";
                txtOtpCode.Text = "";
                txtNewPassword.Text = "";
                txtConfirmPassword.Text = "";
            }
        }
    }
}
