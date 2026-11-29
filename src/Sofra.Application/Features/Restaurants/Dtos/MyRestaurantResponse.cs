namespace Sofra.Application.Features.Restaurants.Dtos;

public record MyRestaurantResponse(
    Guid Id,
    string Name,
    string Address,
    string Phone,
    string Description,
    string Status,
    bool AcceptingOrders,
    string? ImageUrl);


