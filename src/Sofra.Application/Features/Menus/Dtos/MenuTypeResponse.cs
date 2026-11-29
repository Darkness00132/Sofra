namespace Sofra.Application.Features.Menus.Dtos;

public record MenuTypeResponse(
    Guid Id,
    Guid FoodCategoryId,
    string Name,
    string? Description,
    IReadOnlyList<MenuItemResponse> Items);


