using Mapster;
using MediatR;
using Sofra.Application.Common.Interfaces;
using Sofra.Application.Common.Results;
using Sofra.Application.Features.Menus.Dtos;
using Sofra.Domain.Entities;

namespace Sofra.Application.Features.Menus.AddMenuType;

public class AddMenuTypeCommandHandler(
    ICurrentUser currentUser,
    IRepository<Restaurant> restaurants,
    IRepository<FoodCategory> categories,
    IRepository<FoodType> menuTypes,
    IUnitOfWork unitOfWork) : IRequestHandler<AddMenuTypeCommand, Result<MenuTypeResponse>>
{
    public async Task<Result<MenuTypeResponse>> Handle(
        AddMenuTypeCommand request,
        CancellationToken cancellationToken)
    {
        var userId = currentUser.GetUserId();

        var restaurant = await restaurants.FirstOrDefaultAsync(r => r.OwnerId == userId, cancellationToken);

        if (restaurant is null)
            return Result<MenuTypeResponse>.Failure(
                Error.NotFound("RESTAURANT_NOT_FOUND", "You do not have an approved restaurant yet."));

        if (await categories.FindAsync(request.FoodCategoryId, cancellationToken) is null)
            return Result<MenuTypeResponse>.Failure(
                Error.NotFound("FOOD_CATEGORY_NOT_FOUND", "The food category was not found."));

        var menuType = FoodType.Create(
            restaurant.Id,
            request.FoodCategoryId,
            request.Name,
            request.Description);

        await menuTypes.AddAsync(menuType, cancellationToken);

        await unitOfWork.SaveChangesAsync(cancellationToken);

        var response = await menuTypes.ProjectToAsync<MenuTypeResponse>(t => t.Id == menuType.Id, cancellationToken);

        return response!;
    }
}
