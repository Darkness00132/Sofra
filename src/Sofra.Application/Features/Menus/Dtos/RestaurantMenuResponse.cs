namespace Sofra.Application.Features.Menus.Dtos;

public record RestaurantMenuResponse(
    Guid RestaurantId,
    string RestaurantName,
    IReadOnlyList<MenuTypeResponse> MenuTypes);


