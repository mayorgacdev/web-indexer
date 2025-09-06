using System.Reflection;
using Microsoft.EntityFrameworkCore;
using FluentValidation;
using WebIndexer.Shared.Persistence;
using WebIndexer.Shared.Repositories;
using WebIndexer.Shared.Services;
using WebIndexer.Shared.Validators;
using MassTransit;
using WebIndexer.Shared.Consumers;

namespace WebIndexer.Shared.Slices;

public static class ServiceCollectionExtensions
{
    /// <summary>
    /// Adds core WebIndexer services (HTTP, Controllers, Swagger)
    /// </summary>
    public static IServiceCollection AddWebIndexerServices(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddControllers();
        services.AddEndpointsApiExplorer();

        services.AddHttpContextAccessor();

        return services;
    }

    /// <summary>
    /// Adds WebIndexer infrastructure services (Database, Repositories, Unit of Work)
    /// </summary>
    public static IServiceCollection AddWebIndexerInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        // Add Entity Framework DbContext
        services.AddDbContext<WebIndexerDbContext>((serviceProvider, options) =>
        {
            options.UseNpgsql(configuration.GetConnectionString("DefaultConnection"));
        });

        services.AddScoped<IUnitOfWork, WebIndexerDbContext>();
        services.AddScoped(typeof(IStore<>), typeof(Store<>));

        return services;
    }

    /// <summary>
    /// Adds WebIndexer application services (Business Logic, Validators, Slices)
    /// </summary>
    public static IServiceCollection AddWebIndexerApplication(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddScoped<IWebsiteService, WebsiteService>();
        services.AddValidatorsFromAssemblyContaining<WebsiteValidator>();
        services.RegisterSlices();
        services.AddMassTransit(x =>
        {
            x.AddEntityFrameworkOutbox<WebIndexerDbContext>(o =>
            {
                o.QueryDelay = TimeSpan.FromSeconds(10);

                o.UsePostgres();
                o.UseBusOutbox();
            });

            x.AddConsumersFromNamespaceContaining<WebsiteCreatedFaultConsumer>();

            x.SetEndpointNameFormatter(new KebabCaseEndpointNameFormatter("auction", false));

            x.UsingRabbitMq((context, cfg) =>
            {
                cfg.UseMessageRetry(r =>
                {
                    r.Handle<RabbitMqConnectionException>();
                    r.Interval(5, TimeSpan.FromSeconds(10));
                });

                cfg.Host(configuration["RabbitMq:Host"], "/", h =>
                {
                    h.Username(configuration.GetValue("RabbitMq:Username", "guest"));
                    h.Password(configuration.GetValue("RabbitMq:Password", "guest"));
                });
                cfg.ConfigureEndpoints(context);
            });
        });
        return services;
    }

    /// <summary>
    /// Registers all slice implementations for modular endpoints
    /// </summary>
    private static IServiceCollection RegisterSlices(this IServiceCollection services)
    {
        var currentAssembly = Assembly.GetExecutingAssembly();

        var slices = currentAssembly.GetTypes().Where(t =>
            typeof(ISlice).IsAssignableFrom(t) &&
            t != typeof(ISlice) &&
            t.IsPublic &&
            !t.IsAbstract);

        foreach (var slice in slices)
        {
            services.AddSingleton(typeof(ISlice), slice);
        }

        return services;
    }
}