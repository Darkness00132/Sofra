namespace Sofra.Application.Features.Menus.Dtos;

public record MenuItemResponse(
    Guid Id,
    string Name,
    string Description,
    decimal Price,
    string Availability,
    bool IsAvailable,
    string? ImageUrl);


