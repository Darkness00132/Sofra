using MediatR;
using Sofra.Application.Common.Interfaces;
using Sofra.Application.Common.Results;
using Sofra.Application.Features.Restaurants.Dtos;

namespace Sofra.Application.Features.Restaurants.GetMyRestaurant;

public class GetMyRestaurantQueryHandler(
    ICurrentUser currentUser,
    IRestaurantRepository restaurants) : IRequestHandler<GetMyRestaurantQuery, Result<MyRestaurantResponse>>
{
    public async Task<Result<MyRestaurantResponse>> Handle(
        GetMyRestaurantQuery request,
        CancellationToken cancellationToken)
    {
        var userId = currentUser.GetUserId();

        var restaurant = await restaurants.ProjectToAsync<MyRestaurantResponse>(
            r => r.OwnerId == userId,
            cancellationToken);

        if (restaurant is null)
            return Result<MyRestaurantResponse>.Failure(
                Error.NotFound("RESTAURANT_NOT_FOUND", "You do not have an approved restaurant yet."));

        return restaurant;
    }
}
