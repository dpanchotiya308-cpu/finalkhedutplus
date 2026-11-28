using System;
using System.Data;
using System.Data.SqlClient;
using System.Web.UI;

namespace KhedutPlus
{
    public partial class Contact : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
        }

        protected void btnSendMessage_Click(object sender, EventArgs e)
        {
            Page.Validate("vgContact");
            if (Page.IsValid)
            {
                string name = txtContactName.Text.Trim();
                string phone = txtContactPhone.Text.Trim();
                string role = ddlUserRole.SelectedValue;

                string connectionstring = "Data Source=(localdb)\\MSSQLLocalDB;Initial Catalog=KhedutPlusDB;Integrated Security=True;";
                try
                {
                    using (SqlConnection con = new SqlConnection(connectionstring))
                    {
                        con.Open();
                        string query = @"INSERT INTO UserQueries (FromName, Mobile, Email, UserType, Subject, Message, SubmittedAt, Status) 
                                         VALUES (@Name, @Mobile, @Email, @UserType, @Subject, @Message, GETDATE(), 'Open')";
                        using (SqlCommand cmd = new SqlCommand(query, con))
                        {
                            cmd.Parameters.AddWithValue("@Name", name);
                            cmd.Parameters.AddWithValue("@Mobile", phone);
                            cmd.Parameters.AddWithValue("@Email", txtContactEmail.Text.Trim());
                            cmd.Parameters.AddWithValue("@UserType", string.IsNullOrEmpty(role) ? "Farmer" : role);
                            cmd.Parameters.AddWithValue("@Subject", txtContactSubject.Text.Trim());
                            cmd.Parameters.AddWithValue("@Message", txtContactMessage.Text.Trim());
                            cmd.ExecuteNonQuery();
                        }
                        con.Close();
                    }
                }
                catch { }

                pnlContactSuccess.Visible = true;
                lblContactSuccess.Text = "Thank you, " + name + "! Your inquiry has been received. Our agriculture support team will contact you on " + phone + " shortly.";

                // Clear input fields
                txtContactName.Text = "";
                txtContactPhone.Text = "";
                txtContactEmail.Text = "";
                txtContactSubject.Text = "";
                txtContactMessage.Text = "";
            }
        }
    }
}
