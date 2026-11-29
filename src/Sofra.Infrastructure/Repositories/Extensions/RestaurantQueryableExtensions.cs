using Sofra.Application.Features.Discovery.Dtos;
using Sofra.Application.Features.Restaurants.Dtos;
using Sofra.Domain.Entities;

namespace Sofra.Infrastructure.Repositories.Extensions;

public static class RestaurantQueryableExtensions
{
    public static IQueryable<Restaurant> ApplyFilter(
        this IQueryable<Restaurant> query,
        RestaurantListFilter filter)
    {
        if (!string.IsNullOrWhiteSpace(filter.Search))
            query = query.Where(r => r.Name.Contains(filter.Search));

        if (filter.Status is not null)
            query = query.Where(r => r.Status == filter.Status);

        return query.OrderBy(r => r.Name);
    }

    public static IQueryable<Restaurant> ApplyFilter(
        this IQueryable<Restaurant> query,
        PublicRestaurantFilter filter)
    {
        if (!string.IsNullOrWhiteSpace(filter.Search))
            query = query.Where(r =>
                r.Name.Contains(filter.Search)
                || r.Description.Contains(filter.Search)
                || r.FoodTypes.Any(t => t.FoodItems.Any(i => i.Name.Contains(filter.Search))));

        if (filter.CategoryId is not null)
            query = query.Where(r => r.FoodTypes.Any(t => t.FoodCategoryId == filter.CategoryId));

        if (filter.AcceptingOrders is not null)
            query = query.Where(r => r.IsAcceptingOrders == filter.AcceptingOrders);

        return query.OrderBy(r => r.Name);
    }
}


