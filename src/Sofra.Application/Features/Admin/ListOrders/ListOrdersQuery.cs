using MediatR;
using Sofra.Application.Common.Pagination;
using Sofra.Application.Common.Results;
using Sofra.Application.Features.Orders.Dtos;

namespace Sofra.Application.Features.Admin.ListOrders;

public record ListOrdersQuery(AdminOrderListFilter Filter, PaginationRequest Pagination) : IRequest<Result<PagedResult<OrderSummaryResponse>>>;


