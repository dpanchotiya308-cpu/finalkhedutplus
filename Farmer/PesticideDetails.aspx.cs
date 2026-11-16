using System;
using System.Linq;
using System.Web.UI;
using KhedutPlus.Models;

namespace KhedutPlus.Farmer
{
    public partial class PesticideDetails : System.Web.UI.Page
    {
        public Pesticide CurrentPesticide { get; set; }

        protected void Page_Load(object sender, EventArgs e)
        {
            DataStore.LoadFromDatabase();
            string pestId = Request.QueryString["id"] ?? "chlorpyrifos";
            CurrentPesticide = DataStore.Pesticides.FirstOrDefault(p => p.Id.Equals(pestId, StringComparison.OrdinalIgnoreCase));
            if (CurrentPesticide == null)
            {
                CurrentPesticide = DataStore.Pesticides.FirstOrDefault(p => p.Id == "chlorpyrifos") ?? DataStore.Pesticides.FirstOrDefault();
            }

            if (!IsPostBack)
            {
                if (CurrentPesticide != null)
                {
                    bool isSaved = DbHelper.IsItemSaved("pest-" + CurrentPesticide.Id);
                    if (isSaved)
                    {
                        btnSaveGuide.Text = "✓ Saved Safety Guide";
                        btnSaveGuide.CssClass = "btn btn-success";
                    }
                    else
                    {
                        btnSaveGuide.Text = "Save Safety Guide";
                        btnSaveGuide.CssClass = "btn btn-secondary";
                    }
                }
            }
        }

        protected void btnSaveGuide_Click(object sender, EventArgs e)
        {
            if (CurrentPesticide == null) return;

            string savedId = "pest-" + CurrentPesticide.Id;
            int farmerId = Session["FarmerId"] != null ? Convert.ToInt32(Session["FarmerId"]) : 1;
            bool isSaved = DbHelper.IsItemSaved(savedId);

            if (isSaved)
            {
                DbHelper.RemoveSavedItem(savedId);
                btnSaveGuide.Text = "Save Safety Guide";
                btnSaveGuide.CssClass = "btn btn-secondary";
                pnlFeedback.Visible = true;
                lblFeedback.Text = CurrentPesticide.Name + " Safety Guide has been removed from your Saved Information and updated in database.";
            }
            else
            {
                string desc = "Targets: " + CurrentPesticide.Targets + " | Dosage: " + CurrentPesticide.Dosage;
                string img = !string.IsNullOrEmpty(CurrentPesticide.ImageUrl) ? CurrentPesticide.ImageUrl : "/Images/saved/wheat_tips.jpg";
                DbHelper.SaveItem(farmerId, "Pesticide", savedId, CurrentPesticide.Name + " Safety & Details Guide", "PESTICIDE SAFETY", "Pesticides", desc, img);
                btnSaveGuide.Text = "✓ Saved Safety Guide";
                btnSaveGuide.CssClass = "btn btn-success";
                pnlFeedback.Visible = true;
                lblFeedback.Text = CurrentPesticide.Name + " Safety Guide has been successfully saved to your Saved Information and recorded in database!";
            }
        }
    }
}
