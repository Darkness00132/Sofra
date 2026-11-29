using MediatR;
using Sofra.Application.Common.Pagination;
using Sofra.Application.Common.Results;
using Sofra.Application.Features.Orders.Dtos;

namespace Sofra.Application.Features.Orders.ListMyOrders;

public record ListMyOrdersQuery(MyOrdersFilter Filter, PaginationRequest Pagination) : IRequest<Result<PagedResult<OrderSummaryResponse>>>;


