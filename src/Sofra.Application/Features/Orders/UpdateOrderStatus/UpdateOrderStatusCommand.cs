using MediatR;
using Sofra.Application.Common.Results;
using Sofra.Application.Features.Orders.Dtos;
using Sofra.Domain.Enums;

namespace Sofra.Application.Features.Orders.UpdateOrderStatus;

public record UpdateOrderStatusCommand(Guid OrderId, OrderStatus Status, string? Reason) : IRequest<Result<OrderDetailsResponse>>;


