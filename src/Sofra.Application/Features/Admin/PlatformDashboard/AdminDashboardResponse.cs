namespace Sofra.Application.Features.Admin.PlatformDashboard;

public record AdminDashboardResponse(
    int TotalRestaurants,
    int ApprovedRestaurants,
    int SuspendedRestaurants,
    int PendingApplications,
    int TotalCustomers,
    int TotalOrders,
    int PendingOrders,
    decimal TotalRevenue);


