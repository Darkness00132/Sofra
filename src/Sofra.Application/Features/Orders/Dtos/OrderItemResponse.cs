namespace Sofra.Application.Features.Orders.Dtos;

public record OrderItemResponse(
    Guid FoodItemId,
    string FoodItemName,
    decimal UnitPrice,
    int Quantity,
    decimal LineTotal);


