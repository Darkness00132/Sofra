using Sofra.Application.Common.Pagination;
using Sofra.Application.Features.FoodCategories.Dtos;
using Sofra.Domain.Entities;

namespace Sofra.Application.Common.Interfaces;

public interface IFoodCategoryRepository : IRepository<FoodCategory>
{
    Task<PagedResult<FoodCategoryResponse>> ListAsync(
        FoodCategoryFilter filter,
        PaginationRequest pagination,
        CancellationToken cancellationToken = default);
}


