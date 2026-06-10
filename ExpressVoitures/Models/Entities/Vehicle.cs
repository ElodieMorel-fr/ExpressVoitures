using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ExpressVoitures.Models.Entities
{
    /// <summary>
    /// Représente un véhicule.
    /// </summary>
    public class Vehicle
    {
        /// <summary>
        /// Identifiant unique du véhicule.
        /// </summary>
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        [StringLength(17)]
        public string VINCode { get; set; } = null!;

        /// <summary>
        /// Année du véhicule
        /// </summary>
        public int Year { get; set; }                

        /// <summary>
        /// Identifiant de la finition du véhicule.
        /// </summary>
        public int TrimID { get; set; }

       
        /// <summary>
        /// Finition associée au véhicule.
        /// </summary>
        public Trim Trim { get; set; } = null!;

        /// <summary>
        /// Dossier associé au véhicule.
        /// </summary>
        public VehicleFile VehicleFile { get; set; } = null!;

        public override string ToString()
        {
            return $"{Trim?.Model?.Brand?.BrandName.ToUpper()} {Trim?.Model?.ModelName.ToUpper()} {Trim?.TrimName.ToUpper()} {VINCode.ToUpper()}";
            
        }

    }
}
