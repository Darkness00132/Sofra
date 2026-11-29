namespace Sofra.Application.Features.Admin.ListPayments;

public record PaymentResponse(
    Guid Id,
    Guid OrderId,
    decimal Amount,
    string PaymentMethod,
    string Status,
    DateTime? PaidAt);


