using WebIndexerSearch.Shared.Middleware;

namespace WebIndexerSearch.Shared.Slices;

public static class EndpointRouteBuilderExtensions
{
    /// <summary>
    /// Maps all slice endpoints for modular API organization
    /// </summary>
    public static IEndpointRouteBuilder MapSliceEndpoints(this IEndpointRouteBuilder endpointRouteBuilder)
    {
        foreach (ISlice slice in endpointRouteBuilder.ServiceProvider.GetServices<ISlice>())
        {
            slice.AddEndpoint(endpointRouteBuilder);
        }

        return endpointRouteBuilder;
    }
}

public static class WebApplicationExtensions
{
    /// <summary>
    /// Configures the complete WebIndexer application pipeline
    /// </summary>
    public static WebApplication ConfigureWebIndexerPipeline(this WebApplication app)
    {
        app.UseMiddleware<GlobalExceptionMiddleware>();

        // Security and routing
        app.UseHttpsRedirection();
        app.UseAuthorization();

        // Map endpoints
        app.MapControllers();
        app.MapSliceEndpoints();

        return app;
    }
}
