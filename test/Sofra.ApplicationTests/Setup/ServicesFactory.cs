using Mapster;
using Microsoft.AspNetCore.DataProtection;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Options;
using Sofra.Domain.Entities;
using Sofra.Infrastructure.Persistent;

namespace Sofra.ApplicationTests.Setup;

public static class ServicesFactory
{
    private static string ConnectionString =>
        "Server=localhost;Database=SofraTests;Trusted_Connection=True;TrustServerCertificate=True;";

    // mirrors the API's Identity wiring (AddDefaultTokenProviders + the same
    // password policy) so handlers like ResetPassword can generate the
    // Identity-internal reset tokens they depend on
    private static readonly IServiceProvider IdentityServices = BuildIdentityServices();

    private static IServiceProvider BuildIdentityServices()
    {
        var services = new ServiceCollection();

        services.AddLogging();
        services.AddDataProtection();
        services.AddIdentityCore<AppUser>().AddDefaultTokenProviders();

        // same password policy the API configures in Infrastructure DI
        services.Configure<IdentityOptions>(options =>
        {
            options.Password.RequiredLength = 6;
            options.Password.RequireDigit = false;
            options.Password.RequireLowercase = false;
            options.Password.RequireUppercase = false;
            options.Password.RequireNonAlphanumeric = false;
        });

        return services.BuildServiceProvider();
    }

    private static bool _mappingsScanned;

    public static void EnsureApplicationMappings()
    {
        if (_mappingsScanned)
            return;

        TypeAdapterConfig.GlobalSettings.Scan(typeof(Sofra.Application.DI).Assembly);

        _mappingsScanned = true;
    }

    public static SofraDbContext CreateDbContext()
    {
        var options = new DbContextOptionsBuilder<SofraDbContext>()
            .UseSqlServer(ConnectionString)
            .Options;

        return new SofraDbContext(options);
    }

    public static UserManager<AppUser> CreateUserManager(SofraDbContext? context = null)
    {
        context ??= CreateDbContext();

        var store = new UserStore<AppUser, AppRole, SofraDbContext, Guid>(context);

        var userManager = new UserManager<AppUser>(
            store,
            IdentityServices.GetRequiredService<IOptions<IdentityOptions>>(),
            passwordHasher: new PasswordHasher<AppUser>(),
            [],
            [],
            new UpperInvariantLookupNormalizer(),
            new IdentityErrorDescriber(),
            IdentityServices,
            NullLogger<UserManager<AppUser>>.Instance);

        return userManager;
    }
}
