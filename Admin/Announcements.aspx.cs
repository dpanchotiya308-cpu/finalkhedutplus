using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace KhedutPlus.Admin
{
    public partial class Announcements : System.Web.UI.Page
    {
        private class AnnouncementRow
        {
            public string Title { get; set; }
            public string Target { get; set; }
            public string PostedDate { get; set; }
            public string Priority { get; set; }
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                LoadSampleAnnouncements();
            }
        }

        private void LoadSampleAnnouncements()
        {
            var list = new List<AnnouncementRow>();
            string connectionstring = "Data Source=(LocalDB)\\MSSQLLocalDB;Initial Catalog=KhedutPlusDB;Integrated Security=True";

            try
            {
                using (SqlConnection con = new SqlConnection(connectionstring))
                {
                    con.Open();
                    string query = "SELECT Title, TargetAudience, Priority, PostedAt FROM Announcements WHERE IsActive = 1 ORDER BY PostedAt DESC";
                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        using (SqlDataReader r = cmd.ExecuteReader())
                        {
                            while (r.Read())
                            {
                                list.Add(new AnnouncementRow
                                {
                                    Title = r["Title"].ToString(),
                                    Target = r["TargetAudience"].ToString(),
                                    Priority = r["Priority"].ToString(),
                                    PostedDate = Convert.ToDateTime(r["PostedAt"]).ToString("MMM dd, yyyy")
                                });
                            }
                        }
                    }
                    con.Close();
                }
            }
            catch { }

            if (list.Count == 0)
            {
                list.Add(new AnnouncementRow { Title = "Kharif 2026 Subsidy Scheme Open for Applications", Target = "Farmers Only", PostedDate = "Sep 28, 2026", Priority = "Important" });
                list.Add(new AnnouncementRow { Title = "System Maintenance Scheduled – Oct 5, 2026", Target = "All Users", PostedDate = "Sep 25, 2026", Priority = "Urgent" });
                list.Add(new AnnouncementRow { Title = "New Organic Pesticide Regulations Effective Nov 1", Target = "Agro Shop Owners Only", PostedDate = "Sep 20, 2026", Priority = "Important" });
                list.Add(new AnnouncementRow { Title = "Pest Alert: Fall Armyworm Spotted in North Gujarat", Target = "Farmers Only", PostedDate = "Sep 15, 2026", Priority = "Normal" });
            }

            rptAnnouncements.DataSource = list;
            rptAnnouncements.DataBind();
        }

        protected void btnPost_Click(object sender, EventArgs e)
        {
            if (!Page.IsValid) return;

            string title = txtTitle.Text.Trim();
            string message = txtMessage.Text.Trim();
            string audience = ddlAudience.SelectedValue;
            string priority = ddlPriority.SelectedValue;

            string connectionstring = "Data Source=(LocalDB)\\MSSQLLocalDB;Initial Catalog=KhedutPlusDB;Integrated Security=True";
            try
            {
                using (SqlConnection con = new SqlConnection(connectionstring))
                {
                    con.Open();

                    // 1. Insert into Announcements table
                    string query = "INSERT INTO Announcements (Title, Message, TargetAudience, Priority, PostedAt, IsActive) VALUES (@Title, @Message, @Audience, @Priority, GETDATE(), 1)";
                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        cmd.Parameters.AddWithValue("@Title", title);
                        cmd.Parameters.AddWithValue("@Message", message);
                        cmd.Parameters.AddWithValue("@Audience", audience);
                        cmd.Parameters.AddWithValue("@Priority", priority);
                        cmd.ExecuteNonQuery();
                    }

                    // 2. Deliver to Notifications table based on target audience
                    string notifTitle = "📢 Announcement: " + title;
                    string notifSql = @"INSERT INTO Notifications 
                                        (UserId, UserType, Title, Message, Type, IsRead, CreatedAt, Category, IconClass, ActionText, ActionUrl, TimeAgo)
                                        VALUES 
                                        (0, @UserType, @Title, @Message, 'Announcement', 0, GETDATE(), 'Announcements', 'bell', '', '', 'Just now')";

                    if (audience == "Farmers" || audience == "All")
                    {
                        using (SqlCommand ncmd = new SqlCommand(notifSql, con))
                        {
                            ncmd.Parameters.AddWithValue("@UserType", "Farmer");
                            ncmd.Parameters.AddWithValue("@Title", notifTitle);
                            ncmd.Parameters.AddWithValue("@Message", message);
                            ncmd.ExecuteNonQuery();
                        }
                    }

                    if (audience == "Shops" || audience == "All")
                    {
                        using (SqlCommand ncmd = new SqlCommand(notifSql, con))
                        {
                            ncmd.Parameters.AddWithValue("@UserType", "Shop");
                            ncmd.Parameters.AddWithValue("@Title", notifTitle);
                            ncmd.Parameters.AddWithValue("@Message", message);
                            ncmd.ExecuteNonQuery();
                        }
                    }

                    con.Close();
                }

                // Sync DataStore in-memory cache
                Models.DataStore.LoadFromDatabase();
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("btnPost_Click error: " + ex.Message);
            }

            pnlSuccess.Visible = true;
            txtTitle.Text = "";
            txtMessage.Text = "";
            ddlAudience.SelectedIndex = 0;
            ddlPriority.SelectedIndex = 0;

            LoadSampleAnnouncements();
        }

        protected string GetPriorityCss(string priority)
        {
            if (priority == null) return "priority-normal";
            switch (priority)
            {
                case "Urgent":    return "priority-urgent";
                case "Important": return "priority-important";
                default:          return "priority-normal";
            }
        }
    }
}
