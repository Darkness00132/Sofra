using MediatR;
using Sofra.Application.Common.Results;
using Sofra.Application.Features.Restaurants.Dtos;

namespace Sofra.Application.Features.Restaurants.UpdateMyRestaurant;

public record UpdateMyRestaurantCommand(
    string Name,
    string Address,
    string Phone,
    string Description) : IRequest<Result<MyRestaurantResponse>>;


