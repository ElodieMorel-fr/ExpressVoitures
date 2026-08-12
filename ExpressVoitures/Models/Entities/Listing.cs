using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

namespace ExpressVoitures.Models.Entities
{
    /// <summary>
    /// Représente une annonce de véhicule
    /// </summary>
    public class Listing
    {
        /// <summary>
        /// Identifiant unique de l'annonce. 
        /// Correspond également à l'identifiant du dossier associé.
        /// </summary>
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public int VehicleFileID { get; set; }

        /// <summary>
        /// Description de l'annonce.
        /// </summary>
        [StringLength(2000)]
        public string Description { get; set; } = null!;

        /// <summary>
        /// URL de la photo illustrant l'annonce.
        /// </summary>
        [StringLength(256)]
        public string? PhotoUrl { get; set; }

        /// <summary>
        /// Indique si l'annonce est actuellement disponible.
        /// </summary>
        public bool IsAvailable { get; set; } = true;

        /// <summary>
        /// Dossier du véhicule associé à l'annonce.
        /// </summary>
        [JsonIgnore]
        public VehicleFile VehicleFile { get; set; } = null!;

        public override string ToString()
        {
            if (VehicleFile is not null)
                return VehicleFile.ToString();
            else
                return $"identifiant {VehicleFileID}";
        }

    }
}
