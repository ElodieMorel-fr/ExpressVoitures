using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace ExpressVoitures.Models.Entities
{
    /// <summary>
    /// Représente une marque de véhicule.
    /// </summary>
    public class Brand
    {
        /// <summary>
        /// Identifiant unique de la marque.
        /// </summary>
        public int BrandID { get; set; }

        /// <summary>
        /// Nom de la marque.
        /// </summary>
        [StringLength(100)]
        public string BrandName { get; set; } = null!;


        /// <summary>
        /// Ensemble des modèles proposés par la marque.
        /// </summary>
        [JsonIgnore]
        public ICollection<Model> Models { get; set; } = null!;

        public override bool Equals(object? obj)
        {
            if (obj is Brand)
            {
                Brand brandToCheck = (Brand)obj;
                return brandToCheck.BrandName.Equals(BrandName, StringComparison.OrdinalIgnoreCase);
            }
            return base.Equals(obj);
        }

        public override int GetHashCode()
        {
            return HashCode.Combine(BrandName.ToUpper());            
        }

    }
}
