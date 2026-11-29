using Sofra.Application.Common.Pagination;
using Sofra.Application.Features.Discovery.Dtos;
using Sofra.Application.Features.Restaurants.Dtos;
using Sofra.Domain.Entities;

namespace Sofra.Application.Common.Interfaces;

public interface IRestaurantRepository : IRepository<Restaurant>
{
    Task<PagedResult<RestaurantResponse>> ListAsync(
        RestaurantListFilter filter,
        PaginationRequest pagination,
        CancellationToken cancellationToken = default);

    Task<PagedResult<PublicRestaurantResponse>> ListPublicAsync(
        PublicRestaurantFilter filter,
        PaginationRequest pagination,
        CancellationToken cancellationToken = default);

    Task<Restaurant?> FindWithOwnerAsync(Guid id, CancellationToken cancellationToken = default);

    Task<RestaurantStatusCounts> GetStatusCountsAsync(
        CancellationToken cancellationToken = default);
}

public record RestaurantStatusCounts(int Total, int Approved, int Suspended);


