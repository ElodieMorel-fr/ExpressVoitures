using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace ExpressVoitures.Models.Entities
{
    /// <summary>
    /// Représente un modèle de véhicule.
    /// </summary>
    public class Model
    {
        /// <summary>
        /// Identifiant unique du modèle.
        /// </summary>
        public int ModelID { get; set; }

        /// <summary>
        /// Nom du modèle.
        /// </summary>
        [StringLength(150)]
        public string ModelName { get; set; } = null!;

        /// <summary>
        /// Identfiant de la marque concernée.
        /// </summary>
        public int BrandID { get; set; }


        /// <summary>
        /// Marque associée au modèle.
        /// </summary>
        public Brand Brand { get; set; } = null!;

        /// <summary>
        /// Ensemble des finitions déclinant ce modèle.
        /// </summary>
        [JsonIgnore]
        public ICollection<Trim> Trims { get; set; } = null!;

        public override bool Equals(object? obj)
        {            
            if(obj is Model)
            {
                Model modelToCheck = (Model) obj;
                return modelToCheck.ModelName.Equals(ModelName,StringComparison.OrdinalIgnoreCase) && modelToCheck.BrandID.Equals(BrandID);

            }

            return base.Equals(obj);
        }

        public override int GetHashCode()
        {
            return HashCode.Combine(ModelName.ToUpper(), BrandID);
        }

    }
}
