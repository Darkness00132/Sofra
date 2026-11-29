using Microsoft.EntityFrameworkCore;
using Sofra.Application.Common.Interfaces;
using Sofra.Application.Common.Pagination;
using Sofra.Application.Features.Admin.Dtos;
using Sofra.Application.Features.Admin.ListAccounts;
using Sofra.Domain.Entities;
using Sofra.Infrastructure.Persistent;
using Sofra.Infrastructure.Repositories.Extensions;

namespace Sofra.Infrastructure.Repositories;

public class AccountRepository(SofraDbContext context) : Repository<AppUser>(context),
        IAccountRepository
{
    public async Task<PagedResult<AdminAccountResponse>> ListAsync(
        AdminAccountFilter filter,
        PaginationRequest pagination,
        CancellationToken cancellationToken = default)
    {
        var query = context.Users.AsQueryable();

        if (filter.Role is not null)
        {
            var roleIds = context.Roles.Where(r => r.Name == filter.Role).Select(r => r.Id);

            var userIds = context
                .UserRoles.Where(ur => roleIds.Contains(ur.RoleId))
                .Select(ur => ur.UserId);

            query = query.Where(u => userIds.Contains(u.Id));
        }

        if (!string.IsNullOrWhiteSpace(filter.Search))
            query = query.Where(u => u.Email != null && u.Email.Contains(filter.Search));

        var page = await this.ToPagedResultAsync(
            query
                .OrderBy(u => u.Email)
                .Select(u => new AdminAccountResponse(
                    u.Id,
                    u.Email ?? string.Empty,
                    u.PhoneNumber,
                    u.LockoutEnd > DateTimeOffset.UtcNow,
                    context.UserRoles
                        .Where(ur => ur.UserId == u.Id)
                        .Join(
                            context.Roles,
                            userRole => userRole.RoleId,
                            role => role.Id,
                            (userRole, role) => role.Name)
                        .Where(name => name != null)
                        .Select(name => name!)
                        .ToList())),
            pagination,
            cancellationToken);

        // role names are ordered with StringComparer.Ordinal, which SQL collation
        // cannot express — so the ordering stays client-side, as before
        var items = page
            .Items.Select(user => user with
            {
                Roles = user.Roles.OrderBy(name => name, StringComparer.Ordinal).ToList()
            })
            .ToList();

        return new PagedResult<AdminAccountResponse>(
            items,
            page.PageNumber,
            page.PageSize,
            page.TotalCount);
    }

    public Task<int> CountInRoleAsync(string role, CancellationToken cancellationToken = default)
    {
        var roleIds = context.Roles.Where(r => r.Name == role).Select(r => r.Id);

        var userIds = context
            .UserRoles.Where(ur => roleIds.Contains(ur.RoleId))
            .Select(ur => ur.UserId);

        return userIds.Distinct().CountAsync(cancellationToken);
    }

    public Task<string?> GetEmailAsync(
        Guid userId,
        CancellationToken cancellationToken = default)
   =>
        context
            .Users.Where(u => u.Id == userId)
            .Select(u => u.Email)
            .FirstOrDefaultAsync(cancellationToken);
}
