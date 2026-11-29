using Sofra.Application.Common.Pagination;
using Sofra.Application.Features.Restaurants.Dtos;
using Sofra.Domain.Entities;

namespace Sofra.Application.Common.Interfaces;

public interface IRestaurantApplicationRepository : IRepository<RestaurantApplication>
{
    Task<PagedResult<ApplicationResponse>> ListAsync(
        ApplicationListFilter filter,
        PaginationRequest pagination,
        CancellationToken cancellationToken = default);

    Task<IReadOnlyList<ApplicationResponse>> ListForApplicantAsync(
        Guid applicantId,
        CancellationToken cancellationToken = default);

    Task<RestaurantApplication?> FindWithApplicantAsync(
        Guid id,
        CancellationToken cancellationToken = default);

    Task<int> CountPendingAsync(CancellationToken cancellationToken = default);
}


