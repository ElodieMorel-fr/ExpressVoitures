namespace ExpressVoitures.Models.Services
{
    public interface IPricingService
    {
        /// <summary>
        /// Retourne le prix de vente calculé automatiquement à partir du prix d'achat, du coût des réparations et d'une marge fixe
        /// </summary>
        /// <param name="purchasePrice">prix d'achat</param>
        /// <param name="repairCost">prix de réparation</param>
        /// <returns>prix de vente</returns>
        decimal GetSalePrice(decimal purchasePrice, decimal repairCost);

        /// <summary>
        /// Retourne le prix de vente calculé automatiquement à partir du prix d'achat, du coût des réparations et d'une marge fixe
        /// </summary>
        /// <param name="purchasePrice">prix d'achat</param>
        /// <param name="repairCost">prix de réparation</param>
        /// <returns>prix de vente ou null si le format d'un des paramètres est incorrecte</returns>
        decimal? GetSalePrice(string purchasePrice, string repairCost);
    }
}
