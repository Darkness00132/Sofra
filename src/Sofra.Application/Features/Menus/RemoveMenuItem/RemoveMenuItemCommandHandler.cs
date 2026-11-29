using MediatR;
using Sofra.Application.Common.Interfaces;
using Sofra.Application.Common.Results;
using Sofra.Domain.Entities;

namespace Sofra.Application.Features.Menus.RemoveMenuItem;

public class RemoveMenuItemCommandHandler(
    ICurrentUser currentUser,
    IRepository<Restaurant> restaurants,
    IRepository<FoodItem> menuItems,
    IOrderRepository orders,
    IUnitOfWork unitOfWork) : IRequestHandler<RemoveMenuItemCommand, Result>
{
    public async Task<Result> Handle(
        RemoveMenuItemCommand request,
        CancellationToken cancellationToken)
    {
        var userId = currentUser.GetUserId();

        var restaurant = await restaurants.FirstOrDefaultAsync(r => r.OwnerId == userId, cancellationToken);

        if (restaurant is null)
            return Result.Failure(
                Error.NotFound("RESTAURANT_NOT_FOUND", "You do not have an approved restaurant yet."));

        var item = await menuItems.FirstOrDefaultAsync(
            i => i.Id == request.FoodItemId && i.FoodType.RestaurantId == restaurant.Id,
            cancellationToken);

        if (item is null)
            return Result.Failure(
                Error.NotFound("MENU_ITEM_NOT_FOUND", "The food item was not found on your menu."));

        if (await orders.HasOrdersForFoodItemAsync(item.Id, cancellationToken))
            return Result.Failure(
                Error.Conflict(
                    "MENU_ITEM_HAS_ORDER_HISTORY",
                    "This item is part of past orders and cannot be removed; mark it unavailable instead."));

        menuItems.Delete(item);

        await unitOfWork.SaveChangesAsync(cancellationToken);

        return Result.Success();
    }
}
