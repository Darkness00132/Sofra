using MediatR;
using Sofra.Application.Common.Results;
using Sofra.Application.Features.Restaurants.Dtos;

namespace Sofra.Application.Features.Restaurants.GetMyRestaurant;

public record GetMyRestaurantQuery : IRequest<Result<MyRestaurantResponse>>;


