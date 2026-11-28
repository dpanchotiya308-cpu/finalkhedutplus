using System;
using System.Data.SqlClient;
using System.Web.UI;

namespace KhedutPlus.Shop
{
    public partial class Contact : System.Web.UI.Page
    {
        private const string ConnectionString = "Data Source=(LocalDB)\\MSSQLLocalDB;Initial Catalog=KhedutPlusDB;Integrated Security=True;Connect Timeout=15;";

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                if (Session["StoreName"] != null || Session["ShopName"] != null || Session["ShopOwnerName"] != null)
                {
                    txtShopName.Text = (Session["StoreName"] ?? Session["ShopName"] ?? Session["ShopOwnerName"]).ToString();
                }
                if (Session["UserMobile"] != null)
                {
                    txtContactPhone.Text = Session["UserMobile"].ToString();
                }

                int shopId = 0;
                if (Session["ShopId"] != null && int.TryParse(Session["ShopId"].ToString(), out shopId) && shopId > 0)
                {
                    try
                    {
                        using (SqlConnection con = new SqlConnection(ConnectionString))
                        {
                            con.Open();
                            using (SqlCommand cmd = new SqlCommand("SELECT Email FROM AgroStoreOwners WHERE Id = @Id", con))
                            {
                                cmd.Parameters.AddWithValue("@Id", shopId);
                                object em = cmd.ExecuteScalar();
                                if (em != null && em != DBNull.Value && !string.IsNullOrEmpty(em.ToString()))
                                {
                                    txtContactEmail.Text = em.ToString();
                                }
                            }
                        }
                    }
                    catch { }
                }
            }
        }

        protected void btnSendMessage_Click(object sender, EventArgs e)
        {
            if (Page.IsValid)
            {
                string sName = txtShopName.Text.Trim();
                string sPhone = txtContactPhone.Text.Trim();
                string sEmail = txtContactEmail.Text.Trim();
                string sCat = ddlInquiryCategory.SelectedItem != null ? ddlInquiryCategory.SelectedItem.Text : "General";
                string sSubject = "[" + sCat + "] " + txtContactSubject.Text.Trim();
                string sMessage = txtContactMessage.Text.Trim();

                try
                {
                    using (SqlConnection con = new SqlConnection(ConnectionString))
                    {
                        con.Open();
                        string query = @"INSERT INTO UserQueries (FromName, Mobile, Email, UserType, Subject, Message, SubmittedAt, Status) 
                                         VALUES (@Name, @Mobile, @Email, 'Shop', @Subject, @Message, GETDATE(), 'Open')";
                        using (SqlCommand cmd = new SqlCommand(query, con))
                        {
                            cmd.Parameters.AddWithValue("@Name", sName);
                            cmd.Parameters.AddWithValue("@Mobile", sPhone);
                            cmd.Parameters.AddWithValue("@Email", sEmail);
                            cmd.Parameters.AddWithValue("@Subject", sSubject);
                            cmd.Parameters.AddWithValue("@Message", sMessage);
                            cmd.ExecuteNonQuery();
                        }
                        con.Close();
                    }
                }
                catch { }

                pnlContactSuccess.Visible = true;
                lblContactSuccess.Text = "Thank you, " + sName + "! Your merchant inquiry has been sent to the Admin Helpdesk. Once answered, the response will appear in your Notifications.";
                txtContactSubject.Text = "";
                txtContactMessage.Text = "";
            }
        }
    }
}
