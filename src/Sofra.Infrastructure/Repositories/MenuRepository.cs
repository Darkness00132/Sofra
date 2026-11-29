using Mapster;
using Microsoft.EntityFrameworkCore;
using Sofra.Application.Common.Interfaces;
using Sofra.Application.Features.Menus.Dtos;
using Sofra.Domain.Enums;
using Sofra.Infrastructure.Persistent;

namespace Sofra.Infrastructure.Repositories;

public class MenuRepository(SofraDbContext context) : IMenuRepository
{
    public async Task<MyMenuResponse> GetMyMenuAsync(
        Guid restaurantId,
        CancellationToken cancellationToken = default)
    {
        var types = await context
            .FoodTypes.AsNoTracking()
            .Where(t => t.RestaurantId == restaurantId)
            .OrderBy(t => t.Name)
            .ProjectToType<MenuTypeResponse>(TypeAdapterConfig.GlobalSettings)
            .ToListAsync(cancellationToken);

        return new MyMenuResponse(restaurantId, types);
    }

    public async Task<IReadOnlyList<MenuTypeResponse>> GetPublicMenuTypesAsync(
        Guid restaurantId,
        CancellationToken cancellationToken = default)
    {
        // the server-side Any filter drops types that have nothing available
        var types = await context
            .FoodTypes.AsNoTracking()
            .Where(t => t.RestaurantId == restaurantId
                     && t.FoodItems.Any(i => i.Availability == FoodAvailability.Available))
            .OrderBy(t => t.Name)
            .ProjectToType<MenuTypeResponse>(TypeAdapterConfig.GlobalSettings)
            .ToListAsync(cancellationToken);

        // unavailable items are hidden on the projected DTOs; the projection's
        // OrderBy(name) already fixed the item order in SQL, and Where preserves it
        return types
            .Select(t => t with { Items = t.Items.Where(i => i.IsAvailable).ToList() })
            .ToList();
    }
}
