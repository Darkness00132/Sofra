using Sofra.Domain.Enums;

namespace Sofra.Application.Features.Admin.Dtos;

public record PaymentListFilter(PaymentStatus? Status, PaymentMethod? Method);


