using Sofra.Domain.Common;
using Sofra.Domain.Entities;
using Sofra.Domain.Exceptions;

namespace Sofra.DomainTests;

public class CartTests
{
    private static readonly Guid CustomerId = Guid.NewGuid();

    [Fact]
    public void A_cart_can_hold_items_from_a_single_restaurant()
    {
        var restaurant = RestaurantId();
        var cart = CartFor(restaurant);

        cart.AddItem(Source(Burger(restaurant)), quantity: 2);

        cart.IsEmpty.Should().BeFalse();
        cart.CartItems.Should().ContainSingle();
        cart.CartItems.Single().Quantity.Should().Be(2);
    }

    [Fact]
    public void Adding_items_from_a_different_restaurant_is_rejected()
    {
        var restaurant = RestaurantId();
        var cart = CartFor(restaurant);
        cart.AddItem(Source(Burger(restaurant)), quantity: 1);

        Action addItem = () => cart.AddItem(Source(Burger(RestaurantId())), quantity: 1);

        addItem.Should().Throw<DomainException>();
    }

    [Fact]
    public void Adding_the_same_item_again_increases_its_quantity_instead_of_duplicating_it()
    {
        var restaurant = RestaurantId();
        var cart = CartFor(restaurant);
        var item = Burger(restaurant);
        cart.AddItem(Source(item), quantity: 2);

        cart.AddItem(Source(item), quantity: 3);

        cart.CartItems.Should().ContainSingle();
        cart.CartItems.Single().Quantity.Should().Be(5);
    }

    [Fact]
    public void An_unavailable_food_item_cannot_be_added_to_the_cart()
    {
        var restaurant = RestaurantId();
        var cart = CartFor(restaurant);
        var item = Burger(restaurant);
        item.MakeUnavailable();

        Action addItem = () => cart.AddItem(Source(item), quantity: 1);

        addItem.Should().Throw<DomainException>();
    }

    [Fact]
    public void A_cart_item_quantity_must_be_greater_than_zero()
    {
        var cart = CartFor(RestaurantId());

        Action addItem = () => cart.AddItem(Source(Burger(RestaurantId())), quantity: 0);

        addItem.Should().Throw<DomainException>();
    }

    [Fact]
    public void Removing_the_last_item_detaches_the_cart_from_its_restaurant()
    {
        var restaurant = RestaurantId();
        var cart = CartFor(restaurant);
        var item = Burger(restaurant);
        cart.AddItem(Source(item), quantity: 1);

        cart.RemoveItem(item.Id);

        cart.IsEmpty.Should().BeTrue();
        cart.RestaurantId.Should().BeNull();
    }

    [Fact]
    public void Changing_a_cart_item_quantity_updates_its_quantity()
    {
        var restaurant = RestaurantId();
        var cart = CartFor(restaurant);
        var item = Burger(restaurant);
        cart.AddItem(Source(item), quantity: 2);

        cart.UpdateItemQuantity(item.Id, quantity: 7);

        cart.CartItems.Should().ContainSingle();
        cart.CartItems.Single().Quantity.Should().Be(7);
    }

    [Fact]
    public void Changing_the_quantity_of_an_item_that_is_not_in_the_cart_is_rejected()
    {
        var cart = CartFor(RestaurantId());

        Action update = () => cart.UpdateItemQuantity(Guid.NewGuid(), quantity: 3);

        update.Should().Throw<DomainException>();
    }

    [Fact]
    public void Clearing_the_cart_removes_all_items_and_detaches_the_restaurant()
    {
        var restaurant = RestaurantId();
        var cart = CartFor(restaurant);
        cart.AddItem(Source(Burger(restaurant)), quantity: 1);
        cart.AddItem(Source(Burger(restaurant)), quantity: 2);

        cart.Clear();

        cart.IsEmpty.Should().BeTrue();
        cart.RestaurantId.Should().BeNull();
    }

    [Fact]
    public void An_item_that_is_not_in_the_cart_cannot_be_removed()
    {
        var cart = CartFor(RestaurantId());

        Action remove = () => cart.RemoveItem(Guid.NewGuid());

        remove.Should().Throw<DomainException>();
    }

    private static Guid RestaurantId() => Guid.NewGuid();

    private static CartItemSource Source(FoodItem item) =>
        new(item.Id, item.FoodType.RestaurantId, item.Name, item.IsAvailable);

    private static Cart CartFor(Guid restaurantId) => Cart.Create(CustomerId, restaurantId);

    private static FoodItem Burger(Guid restaurantId, decimal price = 50m) =>
        FoodItem.Create(
            FoodType.Create(restaurantId, Guid.NewGuid(), "Burgers"),
            "Burger",
            "Beef burger",
            price);
}
