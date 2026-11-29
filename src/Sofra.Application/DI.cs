using FluentValidation;
using Mapster;
using Microsoft.Extensions.DependencyInjection;
using Sofra.Application.Behaviours;
using Sofra.Application.Common.Interfaces;

namespace Sofra.Application;

public static class DI
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        var assembly = typeof(DI).Assembly;

        services.AddMediatR(cfg =>
        {
            cfg.RegisterServicesFromAssembly(assembly);

            cfg.AddOpenBehavior(typeof(ValidationBehavior<,>));
        });

        services.AddValidatorsFromAssembly(assembly);


        services.AddMapster();

        TypeAdapterConfig.GlobalSettings.Scan(typeof(DI).Assembly);

        return services;
    }
}


