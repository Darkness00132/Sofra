using MediatR;
using Sofra.Application.Common.Results;
using Sofra.Application.Features.Restaurants.Dtos;

namespace Sofra.Application.Features.Restaurants.SetAcceptingOrders;

public record SetAcceptingOrdersCommand(bool AcceptingOrders) : IRequest<Result<MyRestaurantResponse>>;


