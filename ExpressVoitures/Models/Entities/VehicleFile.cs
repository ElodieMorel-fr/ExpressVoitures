using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace ExpressVoitures.Models.Entities
{   
    /// <summary>
    /// Représente un dossier pour un véhicule.
    /// </summary>
    public class VehicleFile
    {
        /// <summary>
        /// Identifiant unique du dossier.
        /// </summary>
        public int VehicleFileID { get; set; }

        /// <summary>
        /// Date d'achat du véhicule
        /// </summary>
        public DateOnly PurchaseDate { get; set; }

        /// <summary>
        /// Prix d'achat du véhicule
        /// </summary>
        public decimal PurchasePrice { get; set; }

        /// <summary>
        /// Détails des réparations effectuées sur le véhicule
        /// </summary>
        [StringLength(500)]
        public string? RepairDetails { get; set; }

        /// <summary>
        /// Coûts des réparations
        /// </summary>
        public decimal? RepairCost { get; set; }

        /// <summary>
        /// Date de disponibilité de vente du véhicule.
        /// </summary>
        public DateOnly? SaleAvailabilityDate { get; set; }

        /// <summary>
        /// Date de vente du véhicule.
        /// </summary>
        public DateOnly? SaleDate { get; set; }

        
        /// <summary>
        /// Identifiant du véhicule associé au dossier (code VIN).
        /// </summary>
        [StringLength(17)]
        public string VINCode { get; set; } = null!;


        /// <summary>
        /// Véhicule associé au dossier.
        /// </summary>
        [JsonIgnore]
        public Vehicle Vehicle { get; set; } = null!;

        /// <summary>
        /// Annonce associée au dossier.
        /// </summary>
        public Listing Listing { get; set; } = null!;

        /// <summary>
        /// Prix de vente calculé automatiquement à partir du prix d'achat, du coût des réparations
        /// et d'une marge fixe
        /// </summary>
        public decimal? SalePrice => RepairCost != null ? RepairCost + PurchasePrice +  500 : null;

    }
}
