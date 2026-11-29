using Sofra.Application.Common.Pagination;
using Sofra.Application.Features.Orders.Dtos;
using Sofra.Domain.Entities;

namespace Sofra.Application.Common.Interfaces;

public interface IOrderRepository : IRepository<Order>
{
    Task<Order?> FindWithDetailsAsync(Guid id, CancellationToken cancellationToken = default);

    Task<OrderDetailsResponse?> GetDetailsAsync(
        Guid id,
        CancellationToken cancellationToken = default);

    Task<PagedResult<OrderSummaryResponse>> ListForCustomerAsync(
        Guid customerId,
        MyOrdersFilter filter,
        PaginationRequest pagination,
        CancellationToken cancellationToken = default);

    Task<PagedResult<OrderSummaryResponse>> ListForRestaurantAsync(
        Guid restaurantId,
        RestaurantOrdersFilter filter,
        PaginationRequest pagination,
        CancellationToken cancellationToken = default);

    Task<PagedResult<OrderSummaryResponse>> ListForAdminAsync(
        AdminOrderListFilter filter,
        PaginationRequest pagination,
        CancellationToken cancellationToken = default);

    Task<OrderSalesSummary> GetRestaurantSalesSummaryAsync(
        Guid restaurantId,
        CancellationToken cancellationToken = default);

    Task<OrderSalesSummary> GetPlatformSalesSummaryAsync(
        CancellationToken cancellationToken = default);

    Task<bool> HasOrdersForFoodItemAsync(
        Guid foodItemId,
        CancellationToken cancellationToken = default);
}

public record OrderSalesSummary(
    int TotalOrders,
    int PendingOrders,
    int CompletedOrders,
    decimal TotalRevenue);


