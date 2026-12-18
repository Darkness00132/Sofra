using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Sofra.Domain.Entities;
using Sofra.Infrastructure.Persistent;

namespace Sofra.Infrastructure.Persistent;

public class FoodCategorySeedingService(
    IServiceScopeFactory scopeFactory,
    ILogger<FoodCategorySeedingService> logger) : IHostedService
{
    private static readonly (string Name, string Description)[] DefaultCategories =
    [
        ("Burgers", "Beef, chicken, and plant-based burgers"),
        ("Pizza", "Classic and artisan pizzas"),
        ("Grills", "Charcoal-grilled meats, kebabs, and platters"),
        ("Seafood", "Fresh fish, shrimp, and seafood platters"),
        ("Pasta", "Italian and baked pasta dishes"),
        ("Sandwiches", "Wraps, subs, and toasted sandwiches"),
        ("Salads", "Fresh greens, bowls, and sides"),
        ("Desserts", "Cakes, pastries, and traditional sweets"),
        ("Beverages", "Juices, soft drinks, coffee, and tea"),
    ];

    public async Task StartAsync(CancellationToken cancellationToken)
    {
        using var scope = scopeFactory.CreateScope();
        var dbContext = scope.ServiceProvider.GetRequiredService<SofraDbContext>();

        if (await dbContext.FoodCategories.AnyAsync(cancellationToken))
            return;

        foreach (var (name, description) in DefaultCategories)
            await dbContext.FoodCategories.AddAsync(
                FoodCategory.Create(name, description),
                cancellationToken);

        await dbContext.SaveChangesAsync(cancellationToken);

        logger.LogInformation("Seeded {Count} default food categories", DefaultCategories.Length);
    }

    public Task StopAsync(CancellationToken cancellationToken) => Task.CompletedTask;
}
