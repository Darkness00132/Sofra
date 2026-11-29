namespace Sofra.Application.Features.Orders.Dtos;

public record OrderStatusHistoryResponse(
    string Status,
    Guid? ChangedByUserId,
    string? Reason,
    DateTime ChangedAt);


