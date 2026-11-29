using Sofra.Domain.Enums;
using Sofra.Domain.Services;

namespace Sofra.DomainTests;

public class OrderPricingTests
{
    [Fact]
    public void A_pickup_order_is_charged_tax_but_no_delivery_fee()
    {
        var charges = ChargesFor(subtotal: 100m);

        charges.Tax.Should().Be(14m);
        charges.DeliveryFee.Should().Be(0m);
        charges.Total.Should().Be(114m);
    }

    [Fact]
    public void A_delivery_order_is_charged_tax_and_the_delivery_fee()
    {
        var charges = ChargesFor(subtotal: 100m, fulfilmentType: FulfilmentType.Delivery);

        charges.Tax.Should().Be(14m);
        charges.DeliveryFee.Should().Be(15m);
        charges.Total.Should().Be(129m);
    }

    [Fact]
    public void The_tax_is_rounded_to_two_decimal_places()
    {
        var charges = ChargesFor(subtotal: 19.99m);

        charges.Tax.Should().Be(2.80m);
        charges.Total.Should().Be(22.79m);
    }

    [Fact]
    public void A_zero_subtotal_produces_no_charges()
    {
        var charges = ChargesFor(subtotal: 0m);

        charges.Tax.Should().Be(0m);
        charges.DeliveryFee.Should().Be(0m);
        charges.Total.Should().Be(0m);
    }

    private static OrderCharges ChargesFor(
        decimal subtotal,
        FulfilmentType fulfilmentType = FulfilmentType.Pickup,
        decimal taxRate = 0.14m,
        decimal deliveryFee = 15m) =>
        OrderPricing.Calculate(
            subtotal,
            fulfilmentType,
            new OrderFeesOptions { TaxRate = taxRate, DeliveryFee = deliveryFee });
}
