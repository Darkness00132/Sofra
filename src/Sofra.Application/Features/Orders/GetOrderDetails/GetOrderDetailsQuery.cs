using MediatR;
using Sofra.Application.Common.Results;
using Sofra.Application.Features.Orders.Dtos;

namespace Sofra.Application.Features.Orders.GetOrderDetails;

public record GetOrderDetailsQuery(Guid OrderId) : IRequest<Result<OrderDetailsResponse>>;


