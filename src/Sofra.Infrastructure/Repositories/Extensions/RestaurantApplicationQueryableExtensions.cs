using Sofra.Application.Features.Restaurants.Dtos;
using Sofra.Domain.Entities;

namespace Sofra.Infrastructure.Repositories.Extensions;

public static class RestaurantApplicationQueryableExtensions
{
    public static IQueryable<RestaurantApplication> ApplyFilter(
        this IQueryable<RestaurantApplication> query,
        ApplicationListFilter filter)
    {
        if (!string.IsNullOrWhiteSpace(filter.Search))
            query = query.Where(a => a.RestaurantName.Contains(filter.Search));

        if (filter.Status is not null)
            query = query.Where(a => a.Status == filter.Status);

        return query.OrderByDescending(a => a.CreatedAt);
    }
}


