#nullable enable

using System.Collections.Generic;

namespace MudSharp.Economy;

public interface IShopPriceCalculation
{
    IShop Shop { get; }
    IMerchandise Merchandise { get; }
    ShopDealApplicability Applicability { get; }
    int Quantity { get; }
    decimal BaseUnitPrice { get; }
    decimal AdjustedUnitPrice { get; }
    /// <summary>Minimum tax-exclusive price per retail unit, when protected by a replacement-cost goal.</summary>
    decimal? MinimumUnitPrice { get; }
    /// <summary>A non-null reason prevents settlement. The shop cannot currently establish a safe price.</summary>
    string? UnavailableReason { get; }
    decimal UnitTax { get; }
    decimal TotalPretaxPrice { get; }
    decimal IncludedTax { get; }
    decimal TotalPrice { get; }
    decimal TotalPriceAdjustmentPercentage { get; }
    bool VolumeDealsExist { get; }
    IEnumerable<IShopDeal> AppliedDeals { get; }
}
