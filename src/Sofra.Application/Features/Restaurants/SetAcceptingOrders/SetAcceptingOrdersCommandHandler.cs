using Mapster;
using MediatR;
using Sofra.Application.Common.Interfaces;
using Sofra.Application.Common.Results;
using Sofra.Application.Features.Restaurants.Dtos;
using Sofra.Domain.Entities;
using Sofra.Domain.Enums;

namespace Sofra.Application.Features.Restaurants.SetAcceptingOrders;

public class SetAcceptingOrdersCommandHandler(
    ICurrentUser currentUser,
    IRepository<Restaurant> restaurants,
    IUnitOfWork unitOfWork) : IRequestHandler<SetAcceptingOrdersCommand, Result<MyRestaurantResponse>>
{
    public async Task<Result<MyRestaurantResponse>> Handle(
        SetAcceptingOrdersCommand request,
        CancellationToken cancellationToken)
    {
        var userId = currentUser.GetUserId();

        var restaurant = await restaurants.FirstOrDefaultAsync(r => r.OwnerId == userId, cancellationToken);

        if (restaurant is null)
            return Result<MyRestaurantResponse>.Failure(
                Error.NotFound("RESTAURANT_NOT_FOUND", "You do not have an approved restaurant yet."));

        if (request.AcceptingOrders && restaurant.Status != RestaurantStatus.Approved)
            return Result<MyRestaurantResponse>.Failure(
                Error.BusinessRule(
                    "RESTAURANT_NOT_APPROVED",
                    "Suspended restaurants cannot accept orders."));

        restaurant.SetAcceptingOrders(request.AcceptingOrders);

        await unitOfWork.SaveChangesAsync(cancellationToken);

        var response = await restaurants.ProjectToAsync<MyRestaurantResponse>(r => r.Id == restaurant.Id, cancellationToken);

        return response!;
    }
}
