using MediatR;
using Sofra.Application.Common.Pagination;
using Sofra.Application.Common.Results;
using Sofra.Application.Features.Discovery.Dtos;
using Sofra.Application.Features.Restaurants.Dtos;

namespace Sofra.Application.Features.Discovery.ListRestaurants;

public record ListRestaurantsQuery(PublicRestaurantFilter? Filter, PaginationRequest Pagination) : IRequest<Result<PagedResult<PublicRestaurantResponse>>>;


