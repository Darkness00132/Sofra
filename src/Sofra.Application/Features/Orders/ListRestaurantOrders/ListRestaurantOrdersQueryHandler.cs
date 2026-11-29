using MediatR;
using Sofra.Application.Common.Interfaces;
using Sofra.Application.Common.Pagination;
using Sofra.Application.Common.Results;
using Sofra.Application.Features.Orders.Dtos;
using Sofra.Domain.Entities;

namespace Sofra.Application.Features.Orders.ListRestaurantOrders;

public class ListRestaurantOrdersQueryHandler(
    ICurrentUser currentUser,
    IRepository<Restaurant> restaurants,
    IOrderRepository orders) : IRequestHandler<ListRestaurantOrdersQuery, Result<PagedResult<OrderSummaryResponse>>>
{
    public async Task<Result<PagedResult<OrderSummaryResponse>>> Handle(
        ListRestaurantOrdersQuery request,
        CancellationToken cancellationToken)
    {
        var userId = currentUser.GetUserId();

        var restaurant = await restaurants.FirstOrDefaultAsync(r => r.OwnerId == userId, cancellationToken);

        if (restaurant is null)
            return Result<PagedResult<OrderSummaryResponse>>.Failure(
                Error.NotFound("RESTAURANT_NOT_FOUND", "You do not have an approved restaurant yet."));

        return await orders.ListForRestaurantAsync(
            restaurant.Id,
            request.Filter,
            request.Pagination,
            cancellationToken);
    }
}
