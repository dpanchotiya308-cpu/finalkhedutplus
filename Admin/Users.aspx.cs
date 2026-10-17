using System;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web.UI;
using System.Web.UI.WebControls;
using KhedutPlus.Models;

namespace KhedutPlus.Admin
{
    public partial class Users : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                BindUsers();
            }
        }

        private void BindUsers()
        {
            var list = DataStore.AdminUsers.AsEnumerable();
            string role = ddlRoleFilter.SelectedValue;
            if (role != "All")
            {
                list = list.Where(u => u.Role.Equals(role, StringComparison.OrdinalIgnoreCase));
            }
            string q = txtSearchUsers.Text;
            if (!string.IsNullOrWhiteSpace(q))
            {
                list = list.Where(u => u.Name.IndexOf(q, StringComparison.OrdinalIgnoreCase) >= 0 || u.Email.IndexOf(q, StringComparison.OrdinalIgnoreCase) >= 0 || u.Region.IndexOf(q, StringComparison.OrdinalIgnoreCase) >= 0);
            }
            rptUsers.DataSource = list.ToList();
            rptUsers.DataBind();
        }

        protected void FilterUsers_Changed(object sender, EventArgs e)
        {
            BindUsers();
        }

        public string RenderUserAvatar(string avatarUrl, string initials, string name)
        {
            if (!string.IsNullOrEmpty(avatarUrl))
            {
                return string.Format("<img src=\"{0}\" alt=\"{1}\" style=\"width: 36px; height: 36px; border-radius: 50%; object-fit: cover;\" onerror=\"this.onerror=null;this.src='/Images/avatars/amit_shah.jpg';\" />", avatarUrl, name);
            }
            else
            {
                return string.Format("<div class=\"user-avatar-initials\">{0}</div>", initials ?? "U");
            }
        }

        protected void rptUsers_ItemCommand(object source, RepeaterCommandEventArgs e)
        {
            string userName = e.CommandArgument as string;
            var user = DataStore.AdminUsers.FirstOrDefault(u => u.Name == userName);

            if (e.CommandName == "ViewPermissions")
            {
                if (user != null)
                {
                    lblModalUserName.Text = user.Name;
                    lblModalUserEmail.Text = user.Email;
                    lblModalUserRole.Text = user.Role;
                    lblModalUserRegion.Text = user.Region;
                    lblModalUserInitials.Text = !string.IsNullOrEmpty(user.Initials) ? user.Initials : (user.Name.Length >= 2 ? user.Name.Substring(0, 2).ToUpper() : "U");

                    pnlUserModal.Visible = true;
                }
            }
            else if (e.CommandName == "ToggleUserStatus")
            {
                if (user != null)
                {
                    int newActive = (user.Status == "Active") ? 0 : 1;
                    string connectionstring = "Data Source=(localdb)\\MSSQLLocalDB;Initial Catalog=KhedutPlusDB;Integrated Security=True;";
                    SqlConnection con = new SqlConnection(connectionstring);
                    con.Open();
                    string query = "UPDATE AdminUsers SET IsActive=" + newActive + " WHERE FullName='" + user.Name.Replace("'", "''") + "'";
                    SqlCommand cmd = new SqlCommand(query, con);
                    cmd.ExecuteNonQuery();
                    con.Close();

                    DataStore.LoadFromDatabase();

                    if (newActive == 0)
                    {
                        lblUserAlert.Text = "System user '" + user.Name + "' access has been suspended in database.";
                    }
                    else
                    {
                        lblUserAlert.Text = "System user '" + user.Name + "' access has been restored to Active in database.";
                    }
                    pnlUserAlert.Visible = true;
                    BindUsers();
                }
            }
            else if (e.CommandName == "DeleteUser")
            {
                if (user != null)
                {
                    string connectionstring = "Data Source=(localdb)\\MSSQLLocalDB;Initial Catalog=KhedutPlusDB;Integrated Security=True;";
                    SqlConnection con = new SqlConnection(connectionstring);
                    con.Open();
                    string query = "DELETE FROM AdminUsers WHERE FullName='" + user.Name.Replace("'", "''") + "'";
                    SqlCommand cmd = new SqlCommand(query, con);
                    cmd.ExecuteNonQuery();
                    con.Close();

                    DataStore.LoadFromDatabase();

                    pnlUserAlert.Visible = true;
                    lblUserAlert.Text = "System user '" + user.Name + "' account deleted from database successfully.";
                    BindUsers();
                }
            }
        }

        protected void btnCloseUserModal_Click(object sender, EventArgs e)
        {
            pnlUserModal.Visible = false;
        }
    }
}
