using System;
using System.Linq;
using System.Web.UI;
using KhedutPlus.Models;

namespace KhedutPlus.Farmer
{
    public partial class DiseaseDetails : System.Web.UI.Page
    {
        public DiseaseSolution CurrentDisease { get; set; }

        protected void Page_Load(object sender, EventArgs e)
        {
            DataStore.LoadFromDatabase();
            string diseaseId = Request.QueryString["id"] ?? "blast-paddy";
            CurrentDisease = DataStore.Diseases.FirstOrDefault(d => d.Id.Equals(diseaseId, StringComparison.OrdinalIgnoreCase));
            if (CurrentDisease == null)
            {
                CurrentDisease = DataStore.Diseases.FirstOrDefault(d => d.Id == "blast-paddy") ?? DataStore.Diseases.FirstOrDefault();
            }

            if (!IsPostBack)
            {
                if (CurrentDisease != null)
                {
                    bool isSaved = DbHelper.IsItemSaved("disease-" + CurrentDisease.Id);
                    if (isSaved)
                    {
                        btnSaveGuide.Text = "✓ Saved to My Guides";
                        btnSaveGuide.CssClass = "btn btn-success";
                    }
                    else
                    {
                        btnSaveGuide.Text = "Save to My Guides";
                        btnSaveGuide.CssClass = "btn btn-secondary";
                    }
                }
            }
        }

        protected void btnSaveGuide_Click(object sender, EventArgs e)
        {
            if (CurrentDisease == null) return;

            string savedId = "disease-" + CurrentDisease.Id;
            int farmerId = Session["FarmerId"] != null ? Convert.ToInt32(Session["FarmerId"]) : 1;
            bool isSaved = DbHelper.IsItemSaved(savedId);

            if (isSaved)
            {
                DbHelper.RemoveSavedItem(savedId);
                btnSaveGuide.Text = "Save to My Guides";
                btnSaveGuide.CssClass = "btn btn-secondary";
                pnlFeedback.Visible = true;
                lblFeedback.Text = CurrentDisease.Name + " Treatment Guide has been removed from your Saved Information and updated in database.";
            }
            else
            {
                string desc = CurrentDisease.Symptom + " | Treatment: " + CurrentDisease.Treatment;
                string img = !string.IsNullOrEmpty(CurrentDisease.ImageUrl) ? CurrentDisease.ImageUrl : "/Images/saved/wheat_tips.jpg";
                DbHelper.SaveItem(farmerId, "Disease", savedId, CurrentDisease.Name + " Treatment Guide", "DISEASE GUIDE", "Disease Info", desc, img);
                btnSaveGuide.Text = "✓ Saved to My Guides";
                btnSaveGuide.CssClass = "btn btn-success";
                pnlFeedback.Visible = true;
                lblFeedback.Text = CurrentDisease.Name + " Treatment Guide has been successfully saved to your Saved Information and recorded in database!";
            }
        }
    }
}
