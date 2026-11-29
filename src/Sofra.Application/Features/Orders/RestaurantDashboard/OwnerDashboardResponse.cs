namespace Sofra.Application.Features.Orders.RestaurantDashboard;

public record OwnerDashboardResponse(
    Guid RestaurantId,
    string RestaurantName,
    int TotalOrders,
    int PendingOrders,
    int CompletedOrders,
    decimal TotalRevenue);


