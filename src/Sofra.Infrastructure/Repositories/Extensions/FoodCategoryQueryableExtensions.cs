using Sofra.Application.Features.FoodCategories.Dtos;
using Sofra.Domain.Entities;

namespace Sofra.Infrastructure.Repositories.Extensions;

public static class FoodCategoryQueryableExtensions
{
    public static IQueryable<FoodCategory> ApplyFilter(
        this IQueryable<FoodCategory> query,
        FoodCategoryFilter filter)
    {
        if (!string.IsNullOrWhiteSpace(filter.Search))
            query = query.Where(c => c.Name.Contains(filter.Search));

        return query.OrderBy(c => c.Name);
    }
}


