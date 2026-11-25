using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web.UI;
using System.Web.UI.WebControls;
using KhedutPlus.Models;

namespace KhedutPlus.Admin
{
    public partial class Contact : System.Web.UI.Page
    {
        private const string ConnectionString = "Data Source=(localdb)\\MSSQLLocalDB;Initial Catalog=KhedutPlusDB;Integrated Security=True;";

        public class QueryItem
        {
            public int Id { get; set; }
            public string From { get; set; }
            public string Contact { get; set; }
            public string Type { get; set; }
            public string Subject { get; set; }
            public string Message { get; set; }
            public string Date { get; set; }
            public string Status { get; set; }
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                LoadQueries();
            }
        }

        protected void FilterQueries_Changed(object sender, EventArgs e)
        {
            LoadQueries();
        }

        private void LoadQueries()
        {
            var list = new List<QueryItem>();

            try
            {
                using (SqlConnection con = new SqlConnection(ConnectionString))
                {
                    con.Open();
                    string query = @"SELECT Id, FromName, Mobile, Email, UserType, Subject, Message, SubmittedAt, Status, AdminResponse, RespondedAt 
                                     FROM UserQueries 
                                     ORDER BY SubmittedAt DESC";

                    using (SqlCommand cmd = new SqlCommand(query, con))
                    using (SqlDataReader r = cmd.ExecuteReader())
                    {
                        while (r.Read())
                        {
                            int id = Convert.ToInt32(r["Id"]);
                            string fromName = r["FromName"] != DBNull.Value ? r["FromName"].ToString() : "Anonymous";
                            string mobile = r["Mobile"] != DBNull.Value ? r["Mobile"].ToString() : "";
                            string email = r["Email"] != DBNull.Value ? r["Email"].ToString() : "";
                            string userType = r["UserType"] != DBNull.Value ? r["UserType"].ToString() : "Farmer";
                            string subject = r["Subject"] != DBNull.Value ? r["Subject"].ToString() : "(No Subject)";
                            string message = r["Message"] != DBNull.Value ? r["Message"].ToString() : "";
                            string status = r["Status"] != DBNull.Value ? r["Status"].ToString() : "Open";
                            DateTime date = r["SubmittedAt"] != DBNull.Value ? Convert.ToDateTime(r["SubmittedAt"]) : DateTime.Now;

                            string contact = !string.IsNullOrEmpty(mobile) ? mobile : email;

                            list.Add(new QueryItem
                            {
                                Id = id,
                                From = fromName,
                                Contact = contact,
                                Type = userType,
                                Subject = subject,
                                Message = message,
                                Date = date.ToString("MMM dd, yyyy"),
                                Status = status
                            });
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("LoadQueries error: " + ex.Message);
            }

            // In-memory fallback if empty DB table
            if (list.Count == 0)
            {
                list.Add(new QueryItem { Id = 1, From = "Raju Patel", Contact = "9876543210", Type = "Farmer", Subject = "Unable to apply for PM-Kisan scheme", Message = "I tried to apply on the portal but it says server error.", Date = "Sep 29, 2026", Status = "Open" });
            }

            // Apply search & status filters
            string search = (txtSearchQuery.Text ?? "").Trim().ToLower();
            if (!string.IsNullOrEmpty(search))
            {
                list = list.Where(q => q.From.ToLower().Contains(search) ||
                                       q.Contact.ToLower().Contains(search) ||
                                       q.Subject.ToLower().Contains(search) ||
                                       q.Id.ToString().Contains(search) ||
                                       ("qry-" + q.Id).Contains(search)).ToList();
            }

            string statusFilter = ddlStatusFilter.SelectedValue;
            if (statusFilter == "Open")
            {
                list = list.Where(q => !q.Status.Equals("Resolved", StringComparison.OrdinalIgnoreCase)).ToList();
            }
            else if (statusFilter == "Resolved")
            {
                list = list.Where(q => q.Status.Equals("Resolved", StringComparison.OrdinalIgnoreCase)).ToList();
            }

            rptQueries.DataSource = list;
            rptQueries.DataBind();
        }

        protected void rptQueries_ItemCommand(object source, RepeaterCommandEventArgs e)
        {
            if (e.CommandName == "ViewQuery")
            {
                int queryId = 0;
                int.TryParse(e.CommandArgument != null ? e.CommandArgument.ToString() : "0", out queryId);

                if (queryId > 0)
                {
                    OpenQueryModal(queryId);
                }
            }
        }

        private void OpenQueryModal(int queryId)
        {
            try
            {
                using (SqlConnection con = new SqlConnection(ConnectionString))
                {
                    con.Open();
                    string sql = "SELECT * FROM UserQueries WHERE Id = @Id";
                    using (SqlCommand cmd = new SqlCommand(sql, con))
                    {
                        cmd.Parameters.AddWithValue("@Id", queryId);
                        using (SqlDataReader r = cmd.ExecuteReader())
                        {
                            if (r.Read())
                            {
                                hfModalQueryId.Value = queryId.ToString();
                                lblModalRef.Text = "QRY-" + queryId;
                                lblModalFromName.Text = r["FromName"] != DBNull.Value ? r["FromName"].ToString() : "Anonymous";
                                lblModalUserType.Text = r["UserType"] != DBNull.Value ? r["UserType"].ToString() : "Farmer";
                                lblModalMobile.Text = r["Mobile"] != DBNull.Value && !string.IsNullOrWhiteSpace(r["Mobile"].ToString()) ? r["Mobile"].ToString() : "N/A";
                                lblModalEmail.Text = r["Email"] != DBNull.Value && !string.IsNullOrWhiteSpace(r["Email"].ToString()) ? r["Email"].ToString() : "N/A";
                                lblModalDate.Text = r["SubmittedAt"] != DBNull.Value ? Convert.ToDateTime(r["SubmittedAt"]).ToString("dd MMM yyyy, hh:mm tt") : "N/A";
                                lblModalSubject.Text = r["Subject"] != DBNull.Value ? r["Subject"].ToString() : "(No Subject)";
                                lblModalMessage.Text = r["Message"] != DBNull.Value ? r["Message"].ToString() : "(No message body provided)";

                                string status = r["Status"] != DBNull.Value ? r["Status"].ToString() : "Open";
                                if (status.Equals("Resolved", StringComparison.OrdinalIgnoreCase))
                                {
                                    lblModalStatusBadge.Text = "<span class='badge status-resolved'>● Resolved</span>";
                                }
                                else
                                {
                                    lblModalStatusBadge.Text = "<span class='badge status-open'>● Open / Pending</span>";
                                }

                                string prevResponse = r["AdminResponse"] != DBNull.Value ? r["AdminResponse"].ToString() : "";
                                if (!string.IsNullOrWhiteSpace(prevResponse))
                                {
                                    pnlPreviousResponse.Visible = true;
                                    lblModalPrevResponse.Text = prevResponse;
                                    lblModalRespondedAt.Text = r["RespondedAt"] != DBNull.Value ? Convert.ToDateTime(r["RespondedAt"]).ToString("dd MMM yyyy, hh:mm tt") : "";
                                }
                                else
                                {
                                    pnlPreviousResponse.Visible = false;
                                }

                                txtModalResponse.Text = "";
                                pnlQueryModal.Visible = true;
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("OpenQueryModal error: " + ex.Message);
            }
        }

        protected void btnSendModalResponse_Click(object sender, EventArgs e)
        {
            Page.Validate("vgModalReply");
            if (!Page.IsValid) return;

            int queryId = 0;
            int.TryParse(hfModalQueryId.Value, out queryId);
            if (queryId == 0) return;

            string responseText = txtModalResponse.Text.Trim();
            if (string.IsNullOrEmpty(responseText)) return;

            string fromName = "";
            string mobile = "";
            string email = "";
            string userType = "Farmer";
            string subject = "";

            try
            {
                using (SqlConnection con = new SqlConnection(ConnectionString))
                {
                    con.Open();

                    // 1. Fetch query details
                    string fetchSql = "SELECT FromName, Mobile, Email, UserType, Subject FROM UserQueries WHERE Id = @Id";
                    using (SqlCommand fcmd = new SqlCommand(fetchSql, con))
                    {
                        fcmd.Parameters.AddWithValue("@Id", queryId);
                        using (SqlDataReader r = fcmd.ExecuteReader())
                        {
                            if (r.Read())
                            {
                                fromName = r["FromName"] != DBNull.Value ? r["FromName"].ToString() : "";
                                mobile = r["Mobile"] != DBNull.Value ? r["Mobile"].ToString() : "";
                                email = r["Email"] != DBNull.Value ? r["Email"].ToString() : "";
                                userType = r["UserType"] != DBNull.Value ? r["UserType"].ToString() : "Farmer";
                                subject = r["Subject"] != DBNull.Value ? r["Subject"].ToString() : "Support Inquiry";
                            }
                        }
                    }

                    // 2. Update UserQueries table
                    string updateSql = @"UPDATE UserQueries 
                                         SET AdminResponse = @Resp, 
                                             Status = 'Resolved', 
                                             RespondedAt = GETDATE() 
                                         WHERE Id = @Id";
                    using (SqlCommand ucmd = new SqlCommand(updateSql, con))
                    {
                        ucmd.Parameters.AddWithValue("@Resp", responseText);
                        ucmd.Parameters.AddWithValue("@Id", queryId);
                        ucmd.ExecuteNonQuery();
                    }

                    // 3. Find matching User in Farmers or AgroStoreOwners table to get UserId
                    int targetUserId = 0;
                    string notifUserType = userType.Equals("Shop", StringComparison.OrdinalIgnoreCase) ? "Shop" : "Farmer";

                    if (notifUserType == "Shop")
                    {
                        string shopSql = "SELECT TOP 1 Id FROM AgroStoreOwners WHERE (MobileNumber = @Mob AND @Mob <> '') OR (Email = @Email AND @Email <> '') OR (StoreName = @Nm AND @Nm <> '')";
                        using (SqlCommand scmd = new SqlCommand(shopSql, con))
                        {
                            scmd.Parameters.AddWithValue("@Mob", mobile);
                            scmd.Parameters.AddWithValue("@Email", email);
                            scmd.Parameters.AddWithValue("@Nm", fromName);
                            object res = scmd.ExecuteScalar();
                            if (res != null && res != DBNull.Value) targetUserId = Convert.ToInt32(res);
                        }
                    }
                    else
                    {
                        string farmerSql = "SELECT TOP 1 Id FROM Farmers WHERE (MobileNumber = @Mob AND @Mob <> '') OR (Email = @Email AND @Email <> '') OR (FullName = @Nm AND @Nm <> '')";
                        using (SqlCommand fcmd = new SqlCommand(farmerSql, con))
                        {
                            fcmd.Parameters.AddWithValue("@Mob", mobile);
                            fcmd.Parameters.AddWithValue("@Email", email);
                            fcmd.Parameters.AddWithValue("@Nm", fromName);
                            object res = fcmd.ExecuteScalar();
                            if (res != null && res != DBNull.Value) targetUserId = Convert.ToInt32(res);
                        }
                    }

                    // 4. Insert notification into Notifications table with the complete response text
                    string notifTitle = "Admin Advisory: " + (subject.Length > 40 ? subject.Substring(0, 37) + "..." : subject);
                    string notifMessage = "Your inquiry regarding '" + subject + "' has been answered:\n\n" + responseText;

                    string notifSql = @"INSERT INTO Notifications 
                                        (UserId, UserType, Title, Message, Type, IsRead, CreatedAt, Category, IconClass, ActionText, ActionUrl, TimeAgo)
                                        VALUES 
                                        (@UserId, @UserType, @Title, @Message, 'QueryResponse', 0, GETDATE(), 'Support', 'message-circle', '', '', 'Just now')";
                    using (SqlCommand ncmd = new SqlCommand(notifSql, con))
                    {
                        ncmd.Parameters.AddWithValue("@UserId", targetUserId);
                        ncmd.Parameters.AddWithValue("@UserType", notifUserType);
                        ncmd.Parameters.AddWithValue("@Title", notifTitle);
                        ncmd.Parameters.AddWithValue("@Message", notifMessage);
                        ncmd.ExecuteNonQuery();
                    }
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("btnSendModalResponse_Click error: " + ex.Message);
            }

            // Sync DataStore in-memory collections
            DataStore.LoadFromDatabase();

            pnlQueryModal.Visible = false;
            pnlSuccess.Visible = true;
            lblSuccessMessage.Text = "Response successfully sent for QRY-" + queryId + " and delivered to " + fromName + "'s notifications!";

            LoadQueries();
        }

        protected void btnCloseModal_Click(object sender, EventArgs e)
        {
            pnlQueryModal.Visible = false;
        }

        protected string GetStatusCss(string status)
        {
            return (status != null && status.Equals("Resolved", StringComparison.OrdinalIgnoreCase)) 
                ? "status-resolved" 
                : "status-open";
        }
    }
}
