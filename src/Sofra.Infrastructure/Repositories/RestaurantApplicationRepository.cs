using Mapster;
using Microsoft.EntityFrameworkCore;
using Sofra.Application.Common.Interfaces;
using Sofra.Application.Common.Pagination;
using Sofra.Application.Features.Restaurants.Dtos;
using Sofra.Domain.Entities;
using Sofra.Domain.Enums;
using Sofra.Infrastructure.Persistent;
using Sofra.Infrastructure.Repositories.Extensions;

namespace Sofra.Infrastructure.Repositories;

public class RestaurantApplicationRepository(SofraDbContext context) : Repository<RestaurantApplication>(context),
        IRestaurantApplicationRepository
{
    public async Task<PagedResult<ApplicationResponse>> ListAsync(
        ApplicationListFilter filter,
        PaginationRequest pagination,
        CancellationToken cancellationToken = default)
    {
        var query = Context
            .RestaurantApplications.ApplyFilter(filter)
            .ProjectToType<ApplicationResponse>(TypeAdapterConfig.GlobalSettings);

        return await this.ToPagedResultAsync(query, pagination, cancellationToken);
    }

    public async Task<IReadOnlyList<ApplicationResponse>> ListForApplicantAsync(
        Guid applicantId,
        CancellationToken cancellationToken = default)
   =>
        await Context
            .RestaurantApplications
            .Where(a => a.ApplicantId == applicantId)
            .OrderByDescending(a => a.CreatedAt)
            .ProjectToType<ApplicationResponse>(TypeAdapterConfig.GlobalSettings)
            .ToListAsync(cancellationToken);

    public Task<RestaurantApplication?> FindWithApplicantAsync(
        Guid id,
        CancellationToken cancellationToken = default)
   =>
        Context
            .RestaurantApplications.Include(a => a.Applicant)
            .FirstOrDefaultAsync(a => a.Id == id, cancellationToken);

    public Task<int> CountPendingAsync(CancellationToken cancellationToken = default) =>
        Context.RestaurantApplications.CountAsync(
            a => a.Status == RestaurantStatus.PendingApproval,
            cancellationToken);
}


