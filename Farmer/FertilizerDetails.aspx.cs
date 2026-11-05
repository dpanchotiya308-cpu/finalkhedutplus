using System;
using System.Linq;
using System.Web.UI;
using KhedutPlus.Models;

namespace KhedutPlus.Farmer
{
    public partial class FertilizerDetails : System.Web.UI.Page
    {
        public Fertilizer CurrentFertilizer { get; set; }

        protected void Page_Load(object sender, EventArgs e)
        {
            DataStore.LoadFromDatabase();
            string fertId = Request.QueryString["id"] ?? "urea-46";
            CurrentFertilizer = DataStore.Fertilizers.FirstOrDefault(f => f.Id.Equals(fertId, StringComparison.OrdinalIgnoreCase));
            if (CurrentFertilizer == null)
            {
                CurrentFertilizer = DataStore.Fertilizers.FirstOrDefault(f => f.Id == "urea-46") ?? DataStore.Fertilizers.FirstOrDefault();
            }

            if (!IsPostBack)
            {
                if (CurrentFertilizer != null)
                {
                    bool isSaved = DbHelper.IsItemSaved("fert-" + CurrentFertilizer.Id);
                    if (isSaved)
                    {
                        btnSaveGuide.Text = "✓ Saved Usage Guide";
                        btnSaveGuide.CssClass = "btn btn-success";
                    }
                    else
                    {
                        btnSaveGuide.Text = "Save Usage Guide";
                        btnSaveGuide.CssClass = "btn btn-secondary";
                    }
                }
            }
        }

        protected void btnSaveGuide_Click(object sender, EventArgs e)
        {
            if (CurrentFertilizer == null) return;

            string savedId = "fert-" + CurrentFertilizer.Id;
            int farmerId = Session["FarmerId"] != null ? Convert.ToInt32(Session["FarmerId"]) : 1;
            bool isSaved = DbHelper.IsItemSaved(savedId);

            if (isSaved)
            {
                DbHelper.RemoveSavedItem(savedId);
                btnSaveGuide.Text = "Save Usage Guide";
                btnSaveGuide.CssClass = "btn btn-secondary";
                pnlFeedback.Visible = true;
                lblFeedback.Text = CurrentFertilizer.Name + " Usage Guide has been removed from your Saved Information and updated in database.";
            }
            else
            {
                string desc = CurrentFertilizer.KeyFeature1 + " | " + CurrentFertilizer.KeyFeature2 + " (Price: " + CurrentFertilizer.Price + ")";
                string img = !string.IsNullOrEmpty(CurrentFertilizer.ImageUrl) ? CurrentFertilizer.ImageUrl : "/Images/saved/wheat_tips.jpg";
                DbHelper.SaveItem(farmerId, "Fertilizer", savedId, CurrentFertilizer.Name + " Usage Guide", "FERTILIZER GUIDE", "Fertilizers", desc, img);
                btnSaveGuide.Text = "✓ Saved Usage Guide";
                btnSaveGuide.CssClass = "btn btn-success";
                pnlFeedback.Visible = true;
                lblFeedback.Text = CurrentFertilizer.Name + " Usage Guide has been successfully saved to your Saved Information and recorded in database!";
            }
        }
    }
}
