using MediatR;
using Sofra.Application.Common.Results;
using Sofra.Application.Features.Orders.Dtos;
using Sofra.Domain.Enums;

namespace Sofra.Application.Features.Orders.CancelOrder;

public record CancelOrderCommand(Guid OrderId, OrderCancellationReason Reason, string? Note) : IRequest<Result<OrderDetailsResponse>>;


