using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Sofra.Application.Constants;
using Sofra.Domain.Entities;

namespace Sofra.Infrastructure.Identity;

public class RolesSeedingService(
    IServiceScopeFactory scopeFactory,
    ILogger<RolesSeedingService> logger) : IHostedService
{
    public async Task StartAsync(CancellationToken cancellationToken)
    {
        using var scope = scopeFactory.CreateScope();
        var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<AppRole>>();

        var existingRoleNames = await roleManager
            .Roles.Where(r => r.Name != null)
            .Select(r => r.Name!)
            .ToListAsync(cancellationToken);

        foreach (var roleName in Roles.All.Except(existingRoleNames, StringComparer.Ordinal))
        {
            await roleManager.CreateAsync(new AppRole { Name = roleName });

            logger.LogInformation("Seeded role {RoleName}", roleName);
        }
    }

    public Task StopAsync(CancellationToken cancellationToken) => Task.CompletedTask;
}


