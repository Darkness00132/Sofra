namespace Sofra.Application.Features.Orders.Dtos;

public record OrderSummaryResponse(
    Guid Id,
    Guid RestaurantId,
    string RestaurantName,
    string Status,
    string FulfilmentType,
    string DeliveryStatus,
    string PaymentMethod,
    decimal Total,
    DateTime CreatedAt);


