namespace Nop.Core.Domain.Shipping;

/// <summary>
/// Represents the shipping methods' sorting
/// </summary>
public enum ShippingSortingEnum
{
    /// <summary>
    /// Position (display order)
    /// </summary>
    Position = 1,

    /// <summary>
    /// Shipping Cost
    /// </summary>
    ShippingCost = 2,

    /// <summary>
    /// Shipping Cost then Pickup //XD Update
    /// </summary>
    ShippingCostThenPickup = 10
}