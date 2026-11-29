namespace Sofra.Application.Features.Discovery.Dtos;

public record PublicRestaurantResponse(Guid Id, string Name, string Address, string Phone, string Description, string Status, bool AcceptingOrders, string? ImageUrl);


