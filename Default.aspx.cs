using System;
using System.Data;
using System.Data.SqlClient;
using System.Text.RegularExpressions;
using System.Web.UI;

namespace KhedutPlus
{
    public partial class Default : System.Web.UI.Page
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
            pnlSuccessFeedback.Visible = true;
            lblSuccessMessage.Text = "One-Time Password (OTP) sent successfully to your mobile number. (Demo OTP: 123456)";
        }

        protected void cvOtp_ServerValidate(object source, System.Web.UI.WebControls.ServerValidateEventArgs args)
        {
            if (string.IsNullOrWhiteSpace(args.Value)) { args.IsValid = false; return; }
            args.IsValid = args.Value.Trim().Length >= 4;
        }

        protected void btnLogin_Click(object sender, EventArgs e)
        {
            lblLoginError.Visible = false;
            pnlSuccessFeedback.Visible = false;

            Page.Validate("vgLogin");
            if (Page.IsValid)
            {
                string role = ViewState["SelectedRole"] as string ?? "Farmer";
                string mobileInput = txtMobileNumber.Text.Trim();
                string passwordInput = txtOtp.Text.Trim();

                // Clean mobile to last 10 digits
                string cleanMobile = Regex.Replace(mobileInput, @"\D", "");
                if (cleanMobile.Length >= 10)
                {
                    cleanMobile = cleanMobile.Substring(cleanMobile.Length - 10);
                }

                string hash = Models.DbHelper.HashPassword(passwordInput);

                string connectionstring = "Data Source=(localdb)\\MSSQLLocalDB;Initial Catalog=KhedutPlusDB;Integrated Security=True;Connect Timeout=15;";
                try
                {
                    using (SqlConnection con = new SqlConnection(connectionstring))
                    {
                        con.Open();

                        if (role == "Shop")
                        {
                            string query = @"SELECT TOP 1 Id, StoreName, OwnerName, MobileNumber, PasswordHash, IsActive 
                                             FROM AgroStoreOwners 
                                             WHERE (MobileNumber = @Mobile OR MobileNumber LIKE '%' + @Mobile) 
                                               AND IsActive = 1";
                            using (SqlCommand cmd = new SqlCommand(query, con))
                            {
                                cmd.Parameters.AddWithValue("@Mobile", cleanMobile);
                                using (SqlDataReader r = cmd.ExecuteReader())
                                {
                                    if (r.Read())
                                    {
                                        string dbHash = r["PasswordHash"] != DBNull.Value ? r["PasswordHash"].ToString() : "";
                                        // Match either plaintext or SHA-256 hash
                                        if (dbHash.Equals(passwordInput, StringComparison.Ordinal) ||
                                            dbHash.Equals(hash, StringComparison.OrdinalIgnoreCase))
                                        {
                                            Session["UserRole"] = "Shop";
                                            Session["ShopId"] = Convert.ToInt32(r["Id"]);
                                            Session["UserMobile"] = r["MobileNumber"].ToString();
                                            Session["ShopOwnerName"] = r["OwnerName"].ToString();
                                            Session["ShopName"] = r["StoreName"].ToString();
                                            Session["StoreName"] = r["StoreName"].ToString();
                                            Response.Redirect("/Shop/Dashboard.aspx");
                                            return;
                                        }
                                        else
                                        {
                                            lblLoginError.Visible = true;
                                            lblLoginError.Text = "ખોટો પાસવર્ડ! કૃપા કરીને સાચો પાસવર્ડ દાખલ કરો. (Invalid password entered.)";
                                            return;
                                        }
                                    }
                                    else
                                    {
                                        lblLoginError.Visible = true;
                                        lblLoginError.Text = "આ મોબાઇલ નંબર સાથે કોઈ એગ્રો સ્ટોર રજીસ્ટર થયેલ નથી. (No Agro Store account found for this mobile number.)";
                                        return;
                                    }
                                }
                            }
                        }
                        else
                        {
                            string query = @"SELECT TOP 1 Id, FullName, MobileNumber, PasswordHash, IsActive 
                                             FROM Farmers 
                                             WHERE (MobileNumber = @Mobile OR MobileNumber LIKE '%' + @Mobile) 
                                               AND IsActive = 1";
                            using (SqlCommand cmd = new SqlCommand(query, con))
                            {
                                cmd.Parameters.AddWithValue("@Mobile", cleanMobile);
                                using (SqlDataReader r = cmd.ExecuteReader())
                                {
                                    if (r.Read())
                                    {
                                        string dbHash = r["PasswordHash"] != DBNull.Value ? r["PasswordHash"].ToString() : "";
                                        // Match either plaintext or SHA-256 hash
                                        if (dbHash.Equals(passwordInput, StringComparison.Ordinal) ||
                                            dbHash.Equals(hash, StringComparison.OrdinalIgnoreCase))
                                        {
                                            Session["UserRole"] = "Farmer";
                                            Session["FarmerId"] = Convert.ToInt32(r["Id"]);
                                            Session["UserMobile"] = r["MobileNumber"].ToString();
                                            Session["FarmerName"] = r["FullName"].ToString();
                                            Response.Redirect("/Farmer/Dashboard.aspx");
                                            return;
                                        }
                                        else
                                        {
                                            lblLoginError.Visible = true;
                                            lblLoginError.Text = "ખોટો પાસવર્ડ! કૃપા કરીને સાચો પાસવર્ડ દાખલ કરો. (Invalid password entered.)";
                                            return;
                                        }
                                    }
                                    else
                                    {
                                        lblLoginError.Visible = true;
                                        lblLoginError.Text = "આ મોબાઇલ નંબર સાથે કોઈ ખેડૂત ખાતું રજીસ્ટર થયેલ નથી. (No Farmer account found for this mobile number.)";
                                        return;
                                    }
                                }
                            }
                        }
                    }
                }
                catch (Exception ex)
                {
                    lblLoginError.Visible = true;
                    lblLoginError.Text = "ડેટાબેઝ કનેક્શનમાં ક્ષતિ આવી: " + ex.Message;
                }
            }
        }
    }
}
