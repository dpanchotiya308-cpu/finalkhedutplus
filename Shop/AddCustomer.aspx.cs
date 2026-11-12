using System;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web.UI;
using KhedutPlus.Models;

namespace KhedutPlus.Shop
{
    public partial class AddCustomer : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                txtCustomerId.Text = "#C-49" + (DataStore.Customers.Count + 26);
            }
        }

        protected void btnSaveCustomer_Click(object sender, EventArgs e)
        {
            Page.Validate("vgAddCustomer");
            if (Page.IsValid)
            {
                string custId = !string.IsNullOrEmpty(txtCustomerId.Text) 
                    ? txtCustomerId.Text.Trim() 
                    : (Request.Form[txtCustomerId.UniqueID] ?? ("#C-49" + (DataStore.Customers.Count + 26)));
                string name = txtCustomerName.Text.Trim();
                string phone = txtPhone.Text.Trim();
                string email = !string.IsNullOrWhiteSpace(txtEmail.Text) 
                    ? txtEmail.Text.Trim() 
                    : (name.ToLower().Replace(" ", ".") + "@example.com");

                string storeId = "kisan-agro";
                if (Session["StoreName"] != null)
                {
                    var store = DataStore.Stores.FirstOrDefault(s => s.Name.Equals(Session["StoreName"].ToString(), StringComparison.OrdinalIgnoreCase));
                    if (store != null) storeId = store.Id;
                }
                else if (Session["ShopId"] != null)
                {
                    int sid = 0;
                    if (int.TryParse(Session["ShopId"].ToString(), out sid) && sid > 0)
                    {
                        var store = DataStore.Stores.FirstOrDefault(s => s.StoreOwnerId == sid);
                        if (store != null) storeId = store.Id;
                        else storeId = "store-" + sid;
                    }
                }

                string connectionstring = "Data Source=(localdb)\\MSSQLLocalDB;Initial Catalog=KhedutPlusDB;Integrated Security=True;";
                using (SqlConnection con = new SqlConnection(connectionstring))
                {
                    con.Open();
                    string query = @"INSERT INTO Customers (Id, StoreId, FullName, Mobile, Email, Address, Village, TotalOrders, TotalSpent, Status, LandSize, AvatarUrl, LastOrderDate, IsActive, CreatedAt) 
                                     VALUES (@Id, @StoreId, @FullName, @Mobile, @Email, @Address, @Village, 0, 0.00, @Status, @LandSize, '/Images/avatars/rajesh_kumar_shop.jpg', @LastOrderDate, 1, GETDATE())";
                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        cmd.Parameters.AddWithValue("@Id", custId);
                        cmd.Parameters.AddWithValue("@StoreId", storeId);
                        cmd.Parameters.AddWithValue("@FullName", name);
                        cmd.Parameters.AddWithValue("@Mobile", phone);
                        cmd.Parameters.AddWithValue("@Email", email);
                        cmd.Parameters.AddWithValue("@Address", txtAddress.Text.Trim());
                        cmd.Parameters.AddWithValue("@Village", ddlLocation.SelectedValue);
                        cmd.Parameters.AddWithValue("@Status", ddlStatus.SelectedValue);
                        cmd.Parameters.AddWithValue("@LandSize", txtLandSize.Text.Trim());
                        cmd.Parameters.AddWithValue("@LastOrderDate", DateTime.Now.ToString("MMM dd, yyyy"));
                        cmd.ExecuteNonQuery();
                    }
                    con.Close();
                }

                DataStore.LoadFromDatabase();

                pnlCustomerSuccess.Visible = true;
                lblCustomerSuccess.Text = "Customer '" + name + "' (" + custId + ") registered successfully!";
            }
        }

        protected void btnDiscard_Click(object sender, EventArgs e)
        {
            Response.Redirect("/Shop/Customers.aspx");
        }
    }
}
