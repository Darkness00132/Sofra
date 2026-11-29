using MediatR;
using Sofra.Application.Common.Results;
using Sofra.Application.Features.Discovery.Dtos;

namespace Sofra.Application.Features.Discovery.GetRestaurantDetails;

public record GetRestaurantDetailsQuery(Guid RestaurantId) : IRequest<Result<PublicRestaurantResponse>>;


