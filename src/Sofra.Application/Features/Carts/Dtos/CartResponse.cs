namespace Sofra.Application.Features.Carts.Dtos;

public record CartResponse(
    Guid? RestaurantId,
    string? RestaurantName,
    IReadOnlyList<CartItemResponse> Items,
    decimal Subtotal);


