using System.ComponentModel.DataAnnotations;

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
        public ICollection<Model> Models { get; set; } = null!;

    }
}
