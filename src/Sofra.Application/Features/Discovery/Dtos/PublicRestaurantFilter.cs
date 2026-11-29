namespace Sofra.Application.Features.Discovery.Dtos;

public record PublicRestaurantFilter(
    string? Search,
    Guid? CategoryId,
    bool? AcceptingOrders);


