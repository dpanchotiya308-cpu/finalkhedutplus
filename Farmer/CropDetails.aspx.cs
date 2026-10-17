using System;
using System.Collections.Generic;
using System.Linq;
using System.Web.UI;
using KhedutPlus.Models;

namespace KhedutPlus.Farmer
{
    public partial class CropDetails : System.Web.UI.Page
    {
        public Crop CurrentCrop { get; set; }

        protected void Page_Load(object sender, EventArgs e)
        {
            DataStore.LoadFromDatabase();
            string cropId = Request.QueryString["id"] ?? "wheat";
            CurrentCrop = DataStore.Crops.FirstOrDefault(c => c.Id.Equals(cropId, StringComparison.OrdinalIgnoreCase));
            if (CurrentCrop == null)
            {
                CurrentCrop = DataStore.Crops.FirstOrDefault(c => c.Id == "wheat") ?? DataStore.Crops.FirstOrDefault();
            }

            if (!IsPostBack)
            {
                if (CurrentCrop != null)
                {
                    bool isSaved = DbHelper.IsItemSaved("crop-" + CurrentCrop.Id);
                    if (isSaved)
                    {
                        btnSaveCrop.Text = "✓ Saved to My Crops";
                        btnSaveCrop.CssClass = "btn btn-success";
                    }
                    else
                    {
                        btnSaveCrop.Text = "Save to My Crops";
                        btnSaveCrop.CssClass = "btn btn-secondary";
                    }
                }

                BindLists();
            }
        }

        private void BindLists()
        {
            if (CurrentCrop == null) return;

            string id = (CurrentCrop.Id ?? "").ToLower();

            if (CurrentCrop.Varieties == null || CurrentCrop.Varieties.Count == 0)
            {
                CurrentCrop.Varieties = new List<CropVariety>();
                if (id.Contains("tomato"))
                {
                    CurrentCrop.Varieties.Add(new CropVariety { Name = "Gujarat Tomato-1 (GT-1)", Yield = "32 t/ha", Notes = "Bred for high total soluble solids and disease resistance." });
                    CurrentCrop.Varieties.Add(new CropVariety { Name = "Abhinav Seminis F1 Hybrid", Yield = "38 t/ha", Notes = "Excellent firmness and long transport shelf-life." });
                    CurrentCrop.Varieties.Add(new CropVariety { Name = "Arka Rakshak (Triple Resistant)", Yield = "45 t/ha", Notes = "Resistant to ToLCV, bacterial wilt, and early blight." });
                }
                else if (id.Contains("mango"))
                {
                    CurrentCrop.Varieties.Add(new CropVariety { Name = "Gir Kesar (GI Tagged)", Yield = "10 t/ha", Notes = "Signature saffron-colored sweet pulp, high export demand." });
                    CurrentCrop.Varieties.Add(new CropVariety { Name = "Valsadi Alphonso (Hapus)", Yield = "8 t/ha", Notes = "Rich aromatic flavor, excellent canning quality." });
                    CurrentCrop.Varieties.Add(new CropVariety { Name = "Sonpari (Hybrid)", Yield = "12 t/ha", Notes = "Regular bearer with firm non-fibrous pulp." });
                }
                else if (id.Contains("cotton"))
                {
                    CurrentCrop.Varieties.Add(new CropVariety { Name = "G.Cot.Hy-8 (Bt Cotton)", Yield = "3.2 t/ha", Notes = "Long staple length, drought tolerant." });
                    CurrentCrop.Varieties.Add(new CropVariety { Name = "RCH-2 BG-II (Bollgard II)", Yield = "3.5 t/ha", Notes = "Broad spectrum bollworm protection and high ginning outturn." });
                    CurrentCrop.Varieties.Add(new CropVariety { Name = "Gujarat Cotton 16", Yield = "2.8 t/ha", Notes = "Suitable for rainfed black cotton soils." });
                }
                else if (id.Contains("chili"))
                {
                    CurrentCrop.Varieties.Add(new CropVariety { Name = "GVC-111 (Gujarat Vegetable Chilli)", Yield = "14 t/ha", Notes = "High pungent dark green pods, virus tolerant." });
                    CurrentCrop.Varieties.Add(new CropVariety { Name = "Jwalamukhi Hot Hybrid", Yield = "16 t/ha", Notes = "Continuous bearing hybrid for high commercial returns." });
                }
                else if (id.Contains("rice"))
                {
                    CurrentCrop.Varieties.Add(new CropVariety { Name = "Gurjari (GR-11)", Yield = "5.5 t/ha", Notes = "Semi-dwarf variety popular in central Gujarat paddy belts." });
                    CurrentCrop.Varieties.Add(new CropVariety { Name = "Gujarat Basmati (GAR-13)", Yield = "4.8 t/ha", Notes = "Aromatic slender grains with excellent cooking quality." });
                }
                else if (id.Contains("onion"))
                {
                    CurrentCrop.Varieties.Add(new CropVariety { Name = "Gujarat White Onion-1", Yield = "28 t/ha", Notes = "Major dehydration processing variety of Saurashtra." });
                    CurrentCrop.Varieties.Add(new CropVariety { Name = "Pilipatti Red Hybrid", Yield = "32 t/ha", Notes = "Globular red bulbs with superior storage longevity." });
                }
                else if (id.Contains("groundnut"))
                {
                    CurrentCrop.Varieties.Add(new CropVariety { Name = "GG-20 (Gujarat Groundnut 20)", Yield = "2.8 t/ha", Notes = "Leading semi-spreading variety with 51% oil content." });
                    CurrentCrop.Varieties.Add(new CropVariety { Name = "TG-37A (Trombay Gujarat)", Yield = "3.2 t/ha", Notes = "Early maturity (100 days) with high shelling turnover." });
                }
                else
                {
                    CurrentCrop.Varieties.Add(new CropVariety { Name = "Standard Certified Variety", Yield = CurrentCrop.AvgYield ?? "High Yield", Notes = "Widely adaptable, certified high-germination seed." });
                    CurrentCrop.Varieties.Add(new CropVariety { Name = "Improved Hybrid F1", Yield = "Superior", Notes = "Enhanced disease resistance and climate resilience." });
                }
            }

            if (CurrentCrop.PestDiseases == null || CurrentCrop.PestDiseases.Count == 0)
            {
                CurrentCrop.PestDiseases = new List<CropPestDisease>();
                if (id.Contains("tomato"))
                {
                    CurrentCrop.PestDiseases.Add(new CropPestDisease { Name = "Early / Late Blight", Kind = "Disease", Subtitle = "Dark concentric rings on lower leaves during humid days.", Treatment = "Spray Mancozeb @ 2g/L or Metalaxyl + Mancozeb @ 1.5g/L." });
                    CurrentCrop.PestDiseases.Add(new CropPestDisease { Name = "Fruit Borer", Kind = "Pest", Subtitle = "Caterpillars bore holes in green and ripening fruits.", Treatment = "Install pheromone traps (5/acre); spray Coragen @ 0.4ml/L." });
                }
                else if (id.Contains("cotton"))
                {
                    CurrentCrop.PestDiseases.Add(new CropPestDisease { Name = "Pink Bollworm", Kind = "Pest", Subtitle = "Larvae bore into squares and bolls, ruining fiber quality.", Treatment = "Install light traps; spray Profenofos @ 2ml/L or Emamectin Benzoate." });
                    CurrentCrop.PestDiseases.Add(new CropPestDisease { Name = "Whitefly / Aphids", Kind = "Pest", Subtitle = "Sucking pests transmit cotton leaf curl virus.", Treatment = "Spray Neem oil 5ml/L or Acetamiprid 20SP @ 0.5g/L." });
                }
                else if (id.Contains("groundnut"))
                {
                    CurrentCrop.PestDiseases.Add(new CropPestDisease { Name = "Tikka Leaf Spot", Kind = "Disease", Subtitle = "Circular dark brown spots on foliage leading to defoliation.", Treatment = "Spray Carbendazim @ 1g/L or Hexaconazole 5% EC @ 1ml/L." });
                    CurrentCrop.PestDiseases.Add(new CropPestDisease { Name = "White Grub", Kind = "Pest", Subtitle = "Soil grubs feed on taproots causing wilting.", Treatment = "Soil application of Phorate 10G or Chlorpyrifos 20EC with irrigation." });
                }
                else
                {
                    CurrentCrop.PestDiseases.Add(new CropPestDisease { Name = "Common Blight / Rot", Kind = "Disease", Subtitle = "Fungal infection during high humidity periods.", Treatment = "Spray Mancozeb @ 2.5g/L or copper oxychloride." });
                    CurrentCrop.PestDiseases.Add(new CropPestDisease { Name = "Sucking Pests / Aphids", Kind = "Pest", Subtitle = "Insects feeding on tender foliage and shoots.", Treatment = "Apply Neem oil @ 5ml/L or Imidacloprid @ 0.3ml/L." });
                }
            }

            rptVarieties.DataSource = CurrentCrop.Varieties;
            rptVarieties.DataBind();

            rptPestDiseases.DataSource = CurrentCrop.PestDiseases;
            rptPestDiseases.DataBind();
        }

        public string GetCropBannerUrl()
        {
            if (CurrentCrop == null) return "/Images/crops/wheat_banner.jpg";
            if (CurrentCrop.Id.ToLower() == "wheat") return "/Images/crops/wheat_banner.jpg";
            return !string.IsNullOrEmpty(CurrentCrop.ImageUrl) ? CurrentCrop.ImageUrl : "/Images/crops/wheat_banner.jpg";
        }

        protected void btnSaveCrop_Click(object sender, EventArgs e)
        {
            if (CurrentCrop == null) return;

            string savedId = "crop-" + CurrentCrop.Id;
            int farmerId = Session["FarmerId"] != null ? Convert.ToInt32(Session["FarmerId"]) : 1;
            bool isSaved = DbHelper.IsItemSaved(savedId);

            if (isSaved)
            {
                // Remove from Saved
                DbHelper.RemoveSavedItem(savedId);
                btnSaveCrop.Text = "Save to My Crops";
                btnSaveCrop.CssClass = "btn btn-secondary";
                pnlFeedback.Visible = true;
                lblFeedback.Text = CurrentCrop.Name + " (" + (string.IsNullOrEmpty(CurrentCrop.LocalName) ? CurrentCrop.Name : CurrentCrop.LocalName) + ") has been removed from your Saved Information and updated in database.";
            }
            else
            {
                // Save to Saved in Database
                string title = CurrentCrop.Name + " (" + (string.IsNullOrEmpty(CurrentCrop.LocalName) ? CurrentCrop.Name : CurrentCrop.LocalName) + ") Guide";
                DbHelper.SaveItem(farmerId, "Crop", savedId, title, "MY CROPS", "Crops", CurrentCrop.Description, GetCropBannerUrl());
                btnSaveCrop.Text = "✓ Saved to My Crops";
                btnSaveCrop.CssClass = "btn btn-success";
                pnlFeedback.Visible = true;
                lblFeedback.Text = CurrentCrop.Name + " (" + (string.IsNullOrEmpty(CurrentCrop.LocalName) ? CurrentCrop.Name : CurrentCrop.LocalName) + ") has been successfully saved to your Saved Information and recorded in database!";
            }
        }
    }
}
