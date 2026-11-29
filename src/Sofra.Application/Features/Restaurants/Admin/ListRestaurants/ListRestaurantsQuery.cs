using MediatR;
using Sofra.Application.Common.Pagination;
using Sofra.Application.Common.Results;
using Sofra.Application.Features.Restaurants.Dtos;

namespace Sofra.Application.Features.Restaurants.Admin.ListRestaurants;

public record ListRestaurantsQuery(RestaurantListFilter Filter, PaginationRequest Pagination) : IRequest<Result<PagedResult<RestaurantResponse>>>;


