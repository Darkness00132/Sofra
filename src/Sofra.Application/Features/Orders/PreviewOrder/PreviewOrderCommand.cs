using MediatR;
using Sofra.Application.Common.Results;
using Sofra.Domain.Enums;

namespace Sofra.Application.Features.Orders.PreviewOrder;

public record PreviewOrderCommand(FulfilmentType FulfilmentType, string? DeliveryAddress) : IRequest<Result<OrderPreviewResponse>>;


