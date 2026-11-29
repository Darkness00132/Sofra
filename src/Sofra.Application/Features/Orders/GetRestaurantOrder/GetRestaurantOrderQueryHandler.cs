using MediatR;
using Sofra.Application.Common.Interfaces;
using Sofra.Application.Common.Results;
using Sofra.Application.Features.Orders.Dtos;
using Sofra.Domain.Entities;

namespace Sofra.Application.Features.Orders.GetRestaurantOrder;

public class GetRestaurantOrderQueryHandler(
    ICurrentUser currentUser,
    IRepository<Restaurant> restaurants,
    IOrderRepository orders) : IRequestHandler<GetRestaurantOrderQuery, Result<OrderDetailsResponse>>
{
    public async Task<Result<OrderDetailsResponse>> Handle(
        GetRestaurantOrderQuery request,
        CancellationToken cancellationToken)
    {
        var userId = currentUser.GetUserId();

        var restaurant = await restaurants.FirstOrDefaultAsync(r => r.OwnerId == userId, cancellationToken);

        if (restaurant is null)
            return Result<OrderDetailsResponse>.Failure(
                Error.NotFound("RESTAURANT_NOT_FOUND", "You do not have an approved restaurant yet."));

        var order = await orders.GetDetailsAsync(request.OrderId, cancellationToken);

        if (order is null || order.RestaurantId != restaurant.Id)
            return Result<OrderDetailsResponse>.Failure(
                Error.NotFound("ORDER_NOT_FOUND", "The order was not found."));

        return order;
    }
}
