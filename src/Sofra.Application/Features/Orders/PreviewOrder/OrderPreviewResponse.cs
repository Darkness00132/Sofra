namespace Sofra.Application.Features.Orders.PreviewOrder;

public record OrderPreviewResponse(
    Guid RestaurantId,
    string RestaurantName,
    decimal Subtotal,
    decimal Tax,
    decimal DeliveryFee,
    decimal Total);


