using FluentAssertions;
using Microsoft.AspNetCore.Identity;
using Sofra.Application.Common.Interfaces;
using Sofra.Application.Common.Results;
using Sofra.Application.Features.Carts.AddCartItem;
using Sofra.Application.Features.Carts.Dtos;
using Sofra.ApplicationTests.Setup;
using Sofra.Domain.Entities;
using Sofra.Domain.Enums;
using Sofra.Infrastructure.Persistent;
using Sofra.Infrastructure.Repositories;

namespace Sofra.ApplicationTests.Carts;

public class CartGuardTests : IDisposable
{
    private readonly SofraDbContext _context;
    private readonly UserManager<AppUser> _userManager;
    private readonly IUnitOfWork _unitOfWork;

    public CartGuardTests()
    {
        ServicesFactory.EnsureApplicationMappings();

        _context = ServicesFactory.CreateDbContext();
        _context.Database.EnsureDeleted();
        _context.Database.EnsureCreated();
        _userManager = ServicesFactory.CreateUserManager(_context);
        _unitOfWork = new UnitOfWork(_context);
    }

    public void Dispose()
    {
        _userManager.Dispose();
        _context.Dispose();
    }

    [Fact]
    public async Task add_to_cart_rejects_items_from_a_paused_restaurant()
    {
        var scenario = await BuildScenarioAsync();
        var addToCart = NewAddToCartHandler(scenario.User);

        var result = await addToCart.Handle(new AddCartItemCommand(scenario.PausedItem.Id, 1), CancellationToken.None);

        result.IsFailure.Should().BeTrue();
        result.Error!.Code.Should().Be("RESTAURANT_NOT_ACCEPTING_ORDERS");
        result.Error!.Type.Should().Be(ErrorType.BusinessRule);
    }

    [Fact]
    public async Task add_to_cart_rejects_out_of_stock_items()
    {
        var scenario = await BuildScenarioAsync();
        var addToCart = NewAddToCartHandler(scenario.User);

        var result = await addToCart.Handle(new AddCartItemCommand(scenario.SoldOutItem.Id, 1), CancellationToken.None);

        result.IsFailure.Should().BeTrue();
        result.Error!.Code.Should().Be("FOOD_ITEM_UNAVAILABLE");
        result.Error!.Type.Should().Be(ErrorType.BusinessRule);
    }

    [Fact]
    public async Task add_to_cart_accepts_available_items_from_an_open_restaurant()
    {
        var scenario = await BuildScenarioAsync();
        var addToCart = NewAddToCartHandler(scenario.User);

        var result = await addToCart.Handle(new AddCartItemCommand(scenario.FreshItem.Id, 2), CancellationToken.None);

        result.IsSuccess.Should().BeTrue();
        result.Response!.RestaurantId.Should().Be(scenario.OpenRestaurant.Id);
        result.Response!.RestaurantName.Should().Be(scenario.OpenRestaurant.Name);
        result.Response!.Items.Should().ContainSingle();
        result.Response!.Items[0].FoodItemName.Should().Be("Fresh Item");
        result.Response!.Items[0].Quantity.Should().Be(2);
    }

    private AddCartItemCommandHandler NewAddToCartHandler(AppUser user) =>
        new(new TestCurrentUser(user.Id), new FoodItemRepository(_context), new CartRepository(_context), _unitOfWork);

    private async Task<CartScenario> BuildScenarioAsync()
    {
        var user = await TestDataFactory.CreateUserAsync(_userManager, email: $"cart.guard.{Guid.NewGuid():N}@sofra.test");

        var pausedRestaurant = ApprovedRestaurant(user.Id, acceptingOrders: false);
        var openRestaurant = ApprovedRestaurant(user.Id, acceptingOrders: true);

        var category = FoodCategory.Create($"Guard Cat {Guid.NewGuid():N}");
        category.Id = Guid.NewGuid();

        var pausedType = FoodType.Create(pausedRestaurant.Id, category.Id, "Paused Types");
        pausedType.Id = Guid.NewGuid();
        var openType = FoodType.Create(openRestaurant.Id, category.Id, "Open Types");
        openType.Id = Guid.NewGuid();

        var pausedItem = FoodItem.Create(pausedType, "Paused Item", "sold while paused", 10m);
        var soldOutItem = FoodItem.Create(openType, "Sold Out Item", "temporarily unavailable", 12m, FoodAvailability.Unavailable);
        var freshItem = FoodItem.Create(openType, "Fresh Item", "available", 15m);

        _context.Restaurants.AddRange(pausedRestaurant, openRestaurant);
        _context.FoodCategories.Add(category);
        await _unitOfWork.SaveChangesAsync(CancellationToken.None);
        _context.FoodTypes.AddRange(pausedType, openType);
        await _unitOfWork.SaveChangesAsync(CancellationToken.None);
        _context.FoodItems.AddRange(pausedItem, soldOutItem, freshItem);
        await _unitOfWork.SaveChangesAsync(CancellationToken.None);

        return new CartScenario(user, pausedRestaurant, openRestaurant, pausedItem, soldOutItem, freshItem);
    }

    private static Restaurant ApprovedRestaurant(Guid ownerId, bool acceptingOrders)
    {
        var application = RestaurantApplication.Create(
            ownerId,
            $"Guard Probe {Guid.NewGuid():N}",
            "1 Test St",
            "0100000000",
            "guard probe restaurant");

        application.Approve(ownerId);

        var restaurant = Restaurant.FromApprovedApplication(application);
        restaurant.Id = Guid.NewGuid();
        restaurant.SetAcceptingOrders(acceptingOrders);

        return restaurant;
    }

    private sealed record CartScenario(
        AppUser User,
        Restaurant PausedRestaurant,
        Restaurant OpenRestaurant,
        FoodItem PausedItem,
        FoodItem SoldOutItem,
        FoodItem FreshItem);
}
