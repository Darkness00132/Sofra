using MediatR;
using Sofra.Application.Common.Interfaces;
using Sofra.Application.Common.Results;
using Sofra.Domain.Entities;

namespace Sofra.Application.Features.Orders.RestaurantDashboard;

public class RestaurantDashboardQueryHandler(
    ICurrentUser currentUser,
    IRepository<Restaurant> restaurants,
    IOrderRepository orders) : IRequestHandler<RestaurantDashboardQuery, Result<OwnerDashboardResponse>>
{
    public async Task<Result<OwnerDashboardResponse>> Handle(
        RestaurantDashboardQuery request,
        CancellationToken cancellationToken)
    {
        var userId = currentUser.GetUserId();

        var restaurant = await restaurants.FirstOrDefaultAsync(r => r.OwnerId == userId, cancellationToken);

        if (restaurant is null)
            return Result<OwnerDashboardResponse>.Failure(
                Error.NotFound("RESTAURANT_NOT_FOUND", "You do not have an approved restaurant yet."));

        var summary = await orders.GetRestaurantSalesSummaryAsync(restaurant.Id, cancellationToken);

        return new OwnerDashboardResponse(
            restaurant.Id,
            restaurant.Name,
            summary.TotalOrders,
            summary.PendingOrders,
            summary.CompletedOrders,
            summary.TotalRevenue);
    }
}
