using MediatR;
using Sofra.Application.Common.Interfaces;
using Sofra.Application.Common.Results;
using Sofra.Application.Features.Discovery.Dtos;

namespace Sofra.Application.Features.Discovery.GetRestaurantDetails;

public class GetRestaurantDetailsQueryHandler(IRestaurantRepository restaurants)
    : IRequestHandler<GetRestaurantDetailsQuery, Result<PublicRestaurantResponse>>
{
    public async Task<Result<PublicRestaurantResponse>> Handle(
        GetRestaurantDetailsQuery request,
        CancellationToken cancellationToken)
    {
        // an existing restaurant is returned with its real state so the
        // discovery list and the details view stay consistent — only a truly
        // missing restaurant is a 404
        var restaurant = await restaurants.ProjectToAsync<PublicRestaurantResponse>(
            r => r.Id == request.RestaurantId,
            cancellationToken);

        if (restaurant is null)
            return Result<PublicRestaurantResponse>.Failure(
                Error.NotFound("RESTAURANT_NOT_FOUND", "The restaurant was not found."));

        return restaurant;
    }
}


