namespace Sofra.Application.Features.Carts.Dtos;

public record CartItemResponse(
    Guid FoodItemId,
    string FoodItemName,
    decimal UnitPrice,
    int Quantity,
    decimal LineTotal);


