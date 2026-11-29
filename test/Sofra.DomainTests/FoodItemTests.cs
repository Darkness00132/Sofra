using Sofra.Domain.Entities;
using Sofra.Domain.Exceptions;

namespace Sofra.DomainTests;

public class FoodItemTests
{
    [Fact]
    public void A_food_item_price_cannot_be_negative()
    {
        Action create = () => Burger(price: -1m);

        create.Should().Throw<DomainException>();
    }

    [Fact]
    public void A_food_item_cannot_be_updated_to_a_negative_price()
    {
        var item = Burger();

        Action update = () => item.UpdateInfo("Burger", "Beef burger", -5m);

        update.Should().Throw<DomainException>();
    }

    [Fact]
    public void Marking_a_food_item_unavailable_makes_it_unorderable_until_it_is_available_again()
    {
        var item = Burger();

        item.MakeUnavailable();

        item.IsAvailable.Should().BeFalse();

        item.MakeAvailable();

        item.IsAvailable.Should().BeTrue();
    }

    [Fact]
    public void A_food_item_picture_can_be_set_and_cleared()
    {
        var item = Burger();

        item.SetImage("https://res.cloudinary.com/sofra/burger.png", "burger-public-id");

        item.ImageUrl.Should().Be("https://res.cloudinary.com/sofra/burger.png");
        item.ImagePublicId.Should().Be("burger-public-id");

        item.ClearImage();

        item.ImageUrl.Should().BeNull();
        item.ImagePublicId.Should().BeNull();
    }

    private static FoodItem Burger(decimal price = 50m) =>
        FoodItem.Create(Guid.NewGuid(), "Burger", "Beef burger", price);
}
