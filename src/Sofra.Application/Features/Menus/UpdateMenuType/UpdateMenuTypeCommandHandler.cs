using Mapster;
using MediatR;
using Sofra.Application.Common.Interfaces;
using Sofra.Application.Common.Results;
using Sofra.Application.Features.Menus.Dtos;
using Sofra.Domain.Entities;
using Sofra.Domain.Exceptions;

namespace Sofra.Application.Features.Menus.UpdateMenuType;

public class UpdateMenuTypeCommandHandler(
    ICurrentUser currentUser,
    IRepository<Restaurant> restaurants,
    IRepository<FoodType> menuTypes,
    IUnitOfWork unitOfWork) : IRequestHandler<UpdateMenuTypeCommand, Result<MenuTypeResponse>>
{
    public async Task<Result<MenuTypeResponse>> Handle(
        UpdateMenuTypeCommand request,
        CancellationToken cancellationToken)
    {
        var userId = currentUser.GetUserId();

        var restaurant = await restaurants.FirstOrDefaultAsync(r => r.OwnerId == userId, cancellationToken);

        if (restaurant is null)
            return Result<MenuTypeResponse>.Failure(
                Error.NotFound("RESTAURANT_NOT_FOUND", "You do not have an approved restaurant yet."));

        var menuType = await menuTypes.FirstOrDefaultAsync(
            t => t.Id == request.MenuTypeId && t.RestaurantId == restaurant.Id,
            cancellationToken);

        if (menuType is null)
            return Result<MenuTypeResponse>.Failure(
                Error.NotFound("MENU_TYPE_NOT_FOUND", "The menu type was not found on your menu."));

        try
        {
            menuType.UpdateInfo(request.Name, request.Description);
        }
        catch (DomainException ex)
        {
            return Result<MenuTypeResponse>.Failure(
                Error.BusinessRule("MENU_TYPE_INFO_INVALID", ex.Message));
        }

        await unitOfWork.SaveChangesAsync(cancellationToken);

        var response = await menuTypes.ProjectToAsync<MenuTypeResponse>(t => t.Id == menuType.Id, cancellationToken);

        return response!;
    }
}
