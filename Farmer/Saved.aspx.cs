using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web.UI;
using System.Web.UI.WebControls;
using KhedutPlus.Models;

namespace KhedutPlus.Farmer
{
    public partial class Saved : System.Web.UI.Page
    {
        private string CurrentCategory
        {
            get { return ViewState["CurrentCategory"] as string ?? "All"; }
            set { ViewState["CurrentCategory"] = value; }
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                DataStore.LoadFromDatabase();
                CurrentCategory = "All";
                BindSaved("All", "");
            }
        }

        private void BindSaved(string category, string query)
        {
            DataStore.LoadFromDatabase();
            var items = DataStore.SavedItems.AsEnumerable();

            if (category != "All" && !string.IsNullOrEmpty(category))
            {
                items = items.Where(x => x.Category != null && x.Category.IndexOf(category, StringComparison.OrdinalIgnoreCase) >= 0);
            }
            if (!string.IsNullOrWhiteSpace(query))
            {
                items = items.Where(x => (x.Title != null && x.Title.IndexOf(query, StringComparison.OrdinalIgnoreCase) >= 0) 
                                      || (x.Description != null && x.Description.IndexOf(query, StringComparison.OrdinalIgnoreCase) >= 0));
            }

            var list = items.ToList();
            if (list.Count > 0)
            {
                rptSavedItems.Visible = true;
                pnlEmptySaved.Visible = false;
                rptSavedItems.DataSource = list;
                rptSavedItems.DataBind();
            }
            else
            {
                rptSavedItems.Visible = false;
                pnlEmptySaved.Visible = true;
            }
        }

        protected void FilterSaved_Click(object sender, EventArgs e)
        {
            var btn = (LinkButton)sender;
            string category = btn.CommandArgument;
            CurrentCategory = category;

            btnTabAll.CssClass = "filter-tab";
            btnTabCrops.CssClass = "filter-tab";
            btnTabArticles.CssClass = "filter-tab";
            btnTabGuides.CssClass = "filter-tab";
            btnTabDisease.CssClass = "filter-tab";

            btn.CssClass = "filter-tab active";
            BindSaved(category, txtSearchSaved.Text);
        }

        protected void btnSearchSaved_Click(object sender, EventArgs e)
        {
            BindSaved(CurrentCategory, txtSearchSaved.Text);
        }

        protected void btnRemoveSaved_Click(object sender, EventArgs e)
        {
            var btn = (LinkButton)sender;
            string itemId = btn.CommandArgument;
            if (!string.IsNullOrEmpty(itemId))
            {
                bool ok = DbHelper.RemoveSavedItem(itemId);
                if (ok)
                {
                    pnlFeedback.Visible = true;
                    lblFeedback.Text = "Item has been removed from your saved list and updated in database. (માહિતી સંગ્રહમાંથી સફળતાપૂર્વક દૂર કરવામાં આવી.)";
                }
                BindSaved(CurrentCategory, txtSearchSaved.Text);
            }
        }

        protected void btnCloseFeedback_Click(object sender, EventArgs e)
        {
            pnlFeedback.Visible = false;
        }
    }
}
