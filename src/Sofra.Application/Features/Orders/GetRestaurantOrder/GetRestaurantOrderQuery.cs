using MediatR;
using Sofra.Application.Common.Results;
using Sofra.Application.Features.Orders.Dtos;

namespace Sofra.Application.Features.Orders.GetRestaurantOrder;

public record GetRestaurantOrderQuery(Guid OrderId) : IRequest<Result<OrderDetailsResponse>>;


