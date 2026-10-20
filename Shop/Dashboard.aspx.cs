using System;
using System.Linq;
using KhedutPlus.Models;

namespace KhedutPlus.Shop
{
    public partial class Dashboard : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                DataStore.LoadFromDatabase();

                string greetingName = (Session["ShopOwnerName"] ?? Session["StoreName"] ?? Session["ShopName"] ?? "Rajesh Patel").ToString();
                litShopOwnerGreeting.Text = greetingName;

                decimal totalSales = DataStore.ShopOrders.Sum(o => o.TotalAmount);
                litTotalSales.Text = totalSales.ToString("N2");
                litTotalOrders.Text = DataStore.ShopOrders.Count.ToString("N0");
                litNewCustomers.Text = DataStore.Customers.Count.ToString("N0");
                litLowStockAlerts.Text = DataStore.ShopProducts.Count(p => p.Status != null && p.Status.IndexOf("Low", StringComparison.OrdinalIgnoreCase) >= 0).ToString();

                rptRecentOrders.DataSource = DataStore.ShopOrders.Take(5).ToList();
                rptRecentOrders.DataBind();
            }
        }

        protected void btnExportReport_Click(object sender, EventArgs e)
        {
            pnlAlert.Visible = true;
            lblAlert.Text = "Store Performance Report (Last 30 Days) generated and ready for download.";
        }
    }
}
