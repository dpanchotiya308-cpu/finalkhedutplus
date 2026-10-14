using System;
using System.Web.UI;
using KhedutPlus.Models;

namespace KhedutPlus.Admin
{
    public partial class Dashboard : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                DataStore.LoadFromDatabase();
                litFarmersCount.Text = DataStore.AdminFarmers.Count.ToString("N0");
                litShopsCount.Text = DataStore.AdminShops.Count.ToString("N0");
                litProductsCount.Text = DataStore.ShopProducts.Count.ToString("N0");
                litSchemesCount.Text = DataStore.Schemes.Count.ToString("N0");

                rptActivities.DataSource = DataStore.AdminActivities;
                rptActivities.DataBind();
            }
        }
    }
}
