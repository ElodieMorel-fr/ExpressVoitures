using ExpressVoitures.Models.Entities;
using ExpressVoitures.Models.Validation;
using ExpressVoitures.Models.ViewModels.Enums;
using Microsoft.AspNetCore.Mvc.Rendering;
using System.ComponentModel.DataAnnotations;

namespace ExpressVoitures.Models.ViewModels
{
    public class VehicleFormViewModel
    {
        public VehicleFormViewModel()
        {
            VINCode = string.Empty;
            Brands = new List<SelectListItem>();
            Models = new List<SelectListItem>();
            Trims = new List<SelectListItem>();
        }

        public VehicleFormViewModel(Vehicle? vehicle, IEnumerable<Brand> brands, IEnumerable<Model>? models, IEnumerable<Trim>? trims, FormAction formAction = FormAction.Create, decimal? salePrice=null) : this()
        {            
            FormAction = formAction;

            VINCode = vehicle?.VINCode ?? string.Empty;
            Year = vehicle?.Year > 0 ? vehicle?.Year : null;            
            PurchaseDate = vehicle?.VehicleFile?.PurchaseDate;
            PurchasePrice = vehicle?.VehicleFile?.PurchasePrice.ToString();
            RepairDetails = vehicle?.VehicleFile?.RepairDetails;
            SaleAvailabilityDate = vehicle?.VehicleFile?.SaleAvailabilityDate;
            RepairCost = vehicle?.VehicleFile?.RepairCost.ToString();
            SaleDate = vehicle?.VehicleFile?.SaleDate;
            VehicleFileID = vehicle?.VehicleFile?.VehicleFileID ?? 0;
            SelectedTrimID = vehicle?.TrimID;
            SelectedModelID = vehicle?.Trim?.Model?.ModelID;
            SelectedBrandID = vehicle?.Trim?.Model?.Brand?.BrandID;
            SalePrice = salePrice;
                        
            LoadSelectLists(brands, models, trims);

        }        

        public FormAction FormAction { get; internal set; }

        [Required(ErrorMessage = "Code VIN obligatoire")]
        [StringLength(17, MinimumLength = 17, ErrorMessage = "Le code VIN doit contenir 17 caractères")]
        [Display(Name = "Code VIN*")]
        public string VINCode { get; set; }

        [Required(ErrorMessage = "Année obligatoire")]
        [Range(1900,2100, ErrorMessage ="Année incorrecte'")]
        [VehicleYearValidationAttribute]
        [Display(Name = "Année*")]        
        public int? Year { get; set; }

        #region Gestion de la finition
        [Required(ErrorMessage = "Finition obligatoire")]
        [Range(1, int.MaxValue, ErrorMessage = "Finition obligatoire")]
        [Display(Name = "Finition*")]
        public int? SelectedTrimID { get; set; }

        public List<SelectListItem> Trims { get; set; }

        #endregion

        [Required(ErrorMessage = "Date d'achat obligatoire")]
        [Display(Name = "Date d'achat*")]
        public DateOnly? PurchaseDate { get; set; }

        [Required(ErrorMessage = "Prix d'achat obligatoire")]                
        [DecimalByCultureAttribute(ErrorMessage = "Prix d'achat incorrecte")]
        [NotNegativeValidationAttribute(ErrorMessage = "Le prix d'achat ne peut pas être négatif")]
        [Display(Name = "Prix d'achat*")]
        public string? PurchasePrice { get; set; }

        [Display(Name = "Réparations")]
        public string? RepairDetails { get; set; }

        [Display(Name = "Coûts de réparation")]        
        [DecimalByCultureAttribute(ErrorMessage = "Coûts de réparation incorrecte")]
        [NotNegativeValidationAttribute(ErrorMessage = "Le coût de réparation ne peut pas être négatif")]
        public string? RepairCost { get; set; }

        [Display(Name = "Date de disponibilité à la vente")]
        public DateOnly? SaleAvailabilityDate { get; set; }

        [Display(Name = "Date de vente")]
        public DateOnly? SaleDate { get; set; }

        public int VehicleFileID { get; init; }

        #region Gestion de la Marque

        [Required(ErrorMessage = "Marque obligatoire")]
        [Range(1, int.MaxValue, ErrorMessage = "Marque obligatoire")]
        [Display(Name = "Marque*")]
        public int? SelectedBrandID { get; set; }


        public List<SelectListItem> Brands { get; set; }

        #endregion

        #region Gestion du modèle
        [Required(ErrorMessage = "Modèle obligatoire")]
        [Range(1, int.MaxValue, ErrorMessage = "Modèle obligatoire")]
        [Display(Name = "Modèle*")]
        public int? SelectedModelID { get; set; }
        public List<SelectListItem> Models { get; set; }

        #endregion

        [Display(Name = "Prix de vente")]
        [DisplayFormat(DataFormatString = "{0:C2}")]
        public decimal? SalePrice { get; internal set; }

        public void LoadSelectLists(IEnumerable<Brand> brands, IEnumerable<Model>? models, IEnumerable<Trim>? trims)
        {
            LoadBrands(brands);
            LoadModels(models);
            LoadTrims(trims);
        }

        private void LoadBrands(IEnumerable<Brand> brands)
        {
            Brands.Add(new SelectListItem("Sélectionnez une marque", "0"));
            foreach (var brand in brands)
            {
                Brands.Add(new SelectListItem(brand.BrandName, brand.BrandID.ToString()));
            }
        }

        private void LoadModels(IEnumerable<Model>? models)
        {
            if (models is not null && models.Any())
            {
                Models.Add(new SelectListItem("Sélectionnez un modèle", "0"));
                foreach (var model in models)
                {
                    Models.Add(new SelectListItem(model.ModelName, model.ModelID.ToString()));
                }
            }
        }
        private void LoadTrims(IEnumerable<Trim>? trims)
        {

            if (trims is not null && trims.Any())
            {
                Trims.Add(new SelectListItem("Sélectionnez une finition", "0"));
                foreach (var trim in trims)
                {
                    Trims.Add(new SelectListItem(trim.TrimName, trim.TrimID.ToString()));
                }
            }
        }

    }
}
