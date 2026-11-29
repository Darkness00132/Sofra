using Mapster;
using MediatR;
using Sofra.Application.Common.Interfaces;
using Sofra.Application.Common.Results;
using Sofra.Application.Features.Menus.Dtos;
using Sofra.Domain.Entities;

namespace Sofra.Application.Features.Menus.AddMenuItem;

public class AddMenuItemCommandHandler(
    ICurrentUser currentUser,
    IRepository<Restaurant> restaurants,
    IRepository<FoodType> menuTypes,
    IRepository<FoodItem> menuItems,
    IUnitOfWork unitOfWork) : IRequestHandler<AddMenuItemCommand, Result<MenuItemResponse>>
{
    public async Task<Result<MenuItemResponse>> Handle(
        AddMenuItemCommand request,
        CancellationToken cancellationToken)
    {
        var userId = currentUser.GetUserId();

        var restaurant = await restaurants.FirstOrDefaultAsync(r => r.OwnerId == userId, cancellationToken);

        if (restaurant is null)
            return Result<MenuItemResponse>.Failure(
                Error.NotFound("RESTAURANT_NOT_FOUND", "You do not have an approved restaurant yet."));

        var menuType = await menuTypes.FirstOrDefaultAsync(
            t => t.Id == request.MenuTypeId && t.RestaurantId == restaurant.Id,
            cancellationToken);

        if (menuType is null)
            return Result<MenuItemResponse>.Failure(
                Error.NotFound("MENU_TYPE_NOT_FOUND", "The menu type was not found on your menu."));

        var item = FoodItem.Create(
            request.MenuTypeId,
            request.Name,
            request.Description,
            request.Price,
            request.Availability);

        await menuItems.AddAsync(item, cancellationToken);

        await unitOfWork.SaveChangesAsync(cancellationToken);

        var response = await menuItems.ProjectToAsync<MenuItemResponse>(i => i.Id == item.Id, cancellationToken);

        return response!;
    }
}
