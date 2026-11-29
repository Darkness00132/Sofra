using Sofra.Domain.Enums;

namespace Sofra.Domain.Services;

public record OrderCharges(decimal Tax, decimal DeliveryFee, decimal Total);

public static class OrderPricing
{
    public static OrderCharges Calculate(
        decimal subtotal,
        FulfilmentType fulfilmentType,
        OrderFeesOptions fees)
    {
        var deliveryFee = fulfilmentType == FulfilmentType.Delivery ? fees.DeliveryFee : 0m;

        var tax = Math.Round(subtotal * fees.TaxRate, 2);

        return new OrderCharges(tax, deliveryFee, subtotal + tax + deliveryFee);
    }
}

public class OrderFeesOptions
{
    public const string SectionName = "OrderFees";

    public decimal TaxRate { get; set; } = 0m;

    public decimal DeliveryFee { get; set; } = 0m;
}
