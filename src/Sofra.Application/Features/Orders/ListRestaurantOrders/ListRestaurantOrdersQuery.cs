using MediatR;
using Sofra.Application.Common.Pagination;
using Sofra.Application.Common.Results;
using Sofra.Application.Features.Orders.Dtos;

namespace Sofra.Application.Features.Orders.ListRestaurantOrders;

public record ListRestaurantOrdersQuery(RestaurantOrdersFilter Filter, PaginationRequest Pagination) : IRequest<Result<PagedResult<OrderSummaryResponse>>>;


