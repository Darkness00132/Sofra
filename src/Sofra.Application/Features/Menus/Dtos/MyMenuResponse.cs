namespace Sofra.Application.Features.Menus.Dtos;

public record MyMenuResponse(Guid RestaurantId, IReadOnlyList<MenuTypeResponse> MenuTypes);


