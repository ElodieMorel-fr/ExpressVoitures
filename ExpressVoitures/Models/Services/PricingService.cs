using System.Globalization;

namespace ExpressVoitures.Models.Services
{
    public class PricingService : IPricingService
    {
        public decimal? GetSalePrice(decimal? purchasePrice, decimal? repairCost)
        {
            if (purchasePrice is null || repairCost is null)
                return null;

            return purchasePrice + repairCost + 500;
        }

        public decimal? GetSalePrice(string purchasePriceText, string repairCostText)
        {
            if (!decimal.TryParse(purchasePriceText, NumberStyles.Number, CultureInfo.CurrentCulture, out decimal purchasePrice))
                return null;

            if (!decimal.TryParse(repairCostText, NumberStyles.Number, CultureInfo.CurrentCulture, out decimal repairCost))
                return null;

            return GetSalePrice(purchasePrice, repairCost);
        }
    }
}
