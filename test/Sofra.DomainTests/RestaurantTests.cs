using Sofra.Domain.Entities;
using Sofra.Domain.Enums;
using Sofra.Domain.Exceptions;

namespace Sofra.DomainTests;

public class RestaurantTests
{
    [Fact]
    public void Cannot_be_created_from_an_application_that_is_not_approved()
    {
        var application = PendingApplication();

        Action create = () => Restaurant.FromApprovedApplication(application);

        create.Should().Throw<DomainException>();
    }

    [Fact]
    public void A_restaurant_created_from_an_approved_application_accepts_orders()
    {
        var restaurant = ApprovedRestaurant();

        restaurant.Status.Should().Be(RestaurantStatus.Approved);
        restaurant.IsAcceptingOrders.Should().BeTrue();
        restaurant.CanAcceptNewOrders.Should().BeTrue();
    }

    [Fact]
    public void Suspending_a_restaurant_stops_it_from_accepting_orders()
    {
        var restaurant = ApprovedRestaurant();

        restaurant.Suspend();

        restaurant.Status.Should().Be(RestaurantStatus.Suspended);
        restaurant.IsAcceptingOrders.Should().BeFalse();
        restaurant.CanAcceptNewOrders.Should().BeFalse();
    }

    [Fact]
    public void Cannot_suspend_a_restaurant_that_is_already_suspended()
    {
        var restaurant = ApprovedRestaurant();
        restaurant.Suspend();

        Action suspendAgain = () => restaurant.Suspend();

        suspendAgain.Should().Throw<DomainException>();
    }

    [Fact]
    public void Reinstating_a_suspended_restaurant_restores_order_acceptance()
    {
        var restaurant = ApprovedRestaurant();
        restaurant.Suspend();

        restaurant.Reinstate();

        restaurant.Status.Should().Be(RestaurantStatus.Approved);
        restaurant.IsAcceptingOrders.Should().BeTrue();
        restaurant.CanAcceptNewOrders.Should().BeTrue();
    }

    [Fact]
    public void Cannot_reinstate_a_restaurant_that_is_not_suspended()
    {
        var restaurant = ApprovedRestaurant();

        Action reinstate = () => restaurant.Reinstate();

        reinstate.Should().Throw<DomainException>();
    }

    [Fact]
    public void Restaurant_name_cannot_be_updated_to_an_empty_value()
    {
        var restaurant = ApprovedRestaurant();

        Action update = () => restaurant.UpdateInfo("   ", Address, Phone, Description);

        update.Should().Throw<DomainException>();
    }

    private const string Address = "12 Nile St, Cairo";

    private const string Phone = "01000000000";

    private const string Description = "Family kitchen";

    private static RestaurantApplication PendingApplication() =>
        RestaurantApplication.Create(Guid.NewGuid(), "Sofra Kitchen", Address, Phone, Description);

    private static Restaurant ApprovedRestaurant()
    {
        var application = PendingApplication();

        application.Approve(Guid.NewGuid());

        return Restaurant.FromApprovedApplication(application);
    }
}
