namespace Sofra.Application.Features.Orders.Dtos;

public record PlaceOrderResponse(
    Guid Id,
    string Status,
    string FulfilmentType,
    string PaymentMethod,
    decimal Subtotal,
    decimal Tax,
    decimal DeliveryFee,
    decimal Total,
    string? DeliveryAddress,
    DateTime CreatedAt);


