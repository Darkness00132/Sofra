using MediatR;
using Sofra.Application.Common.Pagination;
using Sofra.Application.Common.Results;
using Sofra.Application.Features.Admin.Dtos;

namespace Sofra.Application.Features.Admin.ListAccounts;

public record ListAccountsQuery(AdminAccountFilter Filter, PaginationRequest Pagination) : IRequest<Result<PagedResult<AdminAccountResponse>>>;


