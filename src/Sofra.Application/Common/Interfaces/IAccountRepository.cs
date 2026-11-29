using Sofra.Application.Common.Pagination;
using Sofra.Application.Features.Admin.Dtos;
using Sofra.Application.Features.Admin.ListAccounts;

namespace Sofra.Application.Common.Interfaces;

public interface IAccountRepository
{
    Task<PagedResult<AdminAccountResponse>> ListAsync(
        AdminAccountFilter filter,
        PaginationRequest pagination,
        CancellationToken cancellationToken = default);

    Task<int> CountInRoleAsync(string role, CancellationToken cancellationToken = default);

    Task<string?> GetEmailAsync(Guid userId, CancellationToken cancellationToken = default);
}


