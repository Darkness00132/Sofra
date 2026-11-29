using MediatR;
using Sofra.Application.Common.Results;
using Sofra.Application.Features.Restaurants.Dtos;

namespace Sofra.Application.Features.Restaurants.RemoveRestaurantImage;

public record RemoveRestaurantImageCommand : IRequest<Result<MyRestaurantResponse>>;


