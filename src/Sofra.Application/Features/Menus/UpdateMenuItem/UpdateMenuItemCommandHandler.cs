using Mapster;
using MediatR;
using Sofra.Application.Common.Interfaces;
using Sofra.Application.Common.Results;
using Sofra.Application.Features.Menus.Dtos;
using Sofra.Domain.Entities;
using Sofra.Domain.Exceptions;

namespace Sofra.Application.Features.Menus.UpdateMenuItem;

public class UpdateMenuItemCommandHandler(
    ICurrentUser currentUser,
    IRepository<Restaurant> restaurants,
    IRepository<FoodItem> menuItems,
    IUnitOfWork unitOfWork) : IRequestHandler<UpdateMenuItemCommand, Result<MenuItemResponse>>
{
    public async Task<Result<MenuItemResponse>> Handle(
        UpdateMenuItemCommand request,
        CancellationToken cancellationToken)
    {
        var userId = currentUser.GetUserId();

        var restaurant = await restaurants.FirstOrDefaultAsync(r => r.OwnerId == userId, cancellationToken);

        if (restaurant is null)
            return Result<MenuItemResponse>.Failure(
                Error.NotFound("RESTAURANT_NOT_FOUND", "You do not have an approved restaurant yet."));

        var item = await menuItems.FirstOrDefaultAsync(
            i => i.Id == request.FoodItemId && i.FoodType.RestaurantId == restaurant.Id,
            cancellationToken);

        if (item is null)
            return Result<MenuItemResponse>.Failure(
                Error.NotFound("MENU_ITEM_NOT_FOUND", "The food item was not found on your menu."));

        try
        {
            item.UpdateInfo(request.Name, request.Description, request.Price);
        }
        catch (DomainException ex)
        {
            return Result<MenuItemResponse>.Failure(
                Error.BusinessRule("MENU_ITEM_INFO_INVALID", ex.Message));
        }

        await unitOfWork.SaveChangesAsync(cancellationToken);

        var response = await menuItems.ProjectToAsync<MenuItemResponse>(i => i.Id == item.Id, cancellationToken);

        return response!;
    }
}
