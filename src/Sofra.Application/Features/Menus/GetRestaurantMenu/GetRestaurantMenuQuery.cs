using MediatR;
using Sofra.Application.Common.Results;
using Sofra.Application.Features.Menus.Dtos;

namespace Sofra.Application.Features.Menus.GetRestaurantMenu;

public record GetRestaurantMenuQuery(Guid RestaurantId) : IRequest<Result<RestaurantMenuResponse>>;


