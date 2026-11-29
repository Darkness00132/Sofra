using Mapster;
using MediatR;
using Sofra.Application.Common.Interfaces;
using Sofra.Application.Common.Results;
using Sofra.Application.Features.Menus.Dtos;
using Sofra.Domain.Entities;

namespace Sofra.Application.Features.Menus.UploadMenuItemImage;

public class UploadMenuItemImageCommandHandler(
    ICurrentUser currentUser,
    IRepository<Restaurant> restaurants,
    IRepository<FoodItem> menuItems,
    IFileStorage fileStorage,
    IUnitOfWork unitOfWork) : IRequestHandler<UploadMenuItemImageCommand, Result<MenuItemResponse>>
{
    public async Task<Result<MenuItemResponse>> Handle(
        UploadMenuItemImageCommand request,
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

        var previousImagePublicId = item.ImagePublicId;

        var stored = await fileStorage.UploadAsync(request.Image, cancellationToken);

        item.SetImage(stored.Url, stored.StorageId);

        await unitOfWork.SaveChangesAsync(cancellationToken);

        if (previousImagePublicId is not null)
            await fileStorage.DeleteAsync(previousImagePublicId, cancellationToken);

        var response = await menuItems.ProjectToAsync<MenuItemResponse>(i => i.Id == item.Id, cancellationToken);

        return response!;
    }
}
