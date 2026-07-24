using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace ExpressVoitures.Models.Entities
{
    /// <summary>
    /// Représente une finition de véhicule.
    /// </summary>
    public class Trim
    {
        /// <summary>
        /// Identifiant unique de la finition.
        /// </summary>
        public int TrimID { get; set; }

        /// <summary>
        /// Nom de la finition.
        /// </summary>
        [StringLength(200)]
        public string TrimName { get; set; } = null!;

        /// <summary>
        /// Identifiant du modèle concerné.
        /// </summary>
        public int ModelID { get; set; }


        /// <summary>
        /// Modèle associé à cette finition.
        /// </summary>
        public Model Model { get; set; } = null!;

        /// <summary>
        /// Ensemble des véhicules associés à cette finition.
        /// </summary>
        [JsonIgnore]
        public ICollection<Vehicle> Vehicles { get; set; } = new List<Vehicle>();

    }
}
