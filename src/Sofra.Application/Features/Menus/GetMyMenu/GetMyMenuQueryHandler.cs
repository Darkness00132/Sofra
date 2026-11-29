using MediatR;
using Sofra.Application.Common.Interfaces;
using Sofra.Application.Common.Results;
using Sofra.Application.Features.Menus.Dtos;
using Sofra.Domain.Entities;

namespace Sofra.Application.Features.Menus.GetMyMenu;

public class GetMyMenuQueryHandler(
    ICurrentUser currentUser,
    IRepository<Restaurant> restaurants,
    IMenuRepository menus) : IRequestHandler<GetMyMenuQuery, Result<MyMenuResponse>>
{
    public async Task<Result<MyMenuResponse>> Handle(
        GetMyMenuQuery request,
        CancellationToken cancellationToken)
    {
        var userId = currentUser.GetUserId();

        var restaurant = await restaurants.FirstOrDefaultAsync(r => r.OwnerId == userId, cancellationToken);

        if (restaurant is null)
            return Result<MyMenuResponse>.Failure(
                Error.NotFound("RESTAURANT_NOT_FOUND", "You do not have an approved restaurant yet."));

        return Result<MyMenuResponse>.Success(
            await menus.GetMyMenuAsync(restaurant.Id, cancellationToken));
    }
}
