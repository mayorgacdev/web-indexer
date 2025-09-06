using WebIndexerSearch.Shared.Services;
using WebIndexerSearch.Shared.Slices;

namespace WebIndexerSearch.Shared.Extensions;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection RegisterSlices(this IServiceCollection services)
    {
        var currentAssembly = System.Reflection.Assembly.GetExecutingAssembly();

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

    public static IServiceCollection AddWebIndexerServices(this IServiceCollection services)
    {
        services.AddScoped<ISearchService, TypesenseSearchService>();
        services.RegisterSlices();

        return services;
    }
}
