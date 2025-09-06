using WebIndexerSearch.Shared.Models;
using WebIndexerSearch.Shared.Services;
using WebIndexerSearch.Shared.Slices;

namespace WebIndexerSearch.Feature;

public class SearchSlice : ISlice
{
    public void AddEndpoint(IEndpointRouteBuilder endpointRouteBuilder)
    {
        var group = endpointRouteBuilder.MapGroup("/api/search")
            .WithTags("Search");

        group.MapGet("", async (
            [AsParameters] SearchRequest request,
            ISearchService searchService,
            ILogger<SearchSlice> logger) =>
        {
            if (string.IsNullOrWhiteSpace(request.Query))
            {
                return Results.BadRequest("Query parameter is required");
            }

            var page = Math.Max(1, request.Page);
            var perPage = Math.Clamp(request.PerPage, 1, 100);

            logger.LogInformation("Searching for: {Query}, Page: {Page}, PerPage: {PerPage}",
                request.Query, page, perPage);

            var result = await searchService.SearchAsync(request.Query, page, perPage);

            return Results.Ok(new
            {
                query = request.Query,
                results = result.Hits,
                pagination = new
                {
                    page = result.Page,
                    perPage = result.PerPage,
                    total = result.Found,
                    totalPages = result.TotalPages
                }
            });
        })
        .WithName("SearchWebsites")
        .WithSummary("Busca sitios web indexados")
        .WithDescription("Realiza una búsqueda en el índice de sitios web con paginación")
        .Produces<SearchResponse>()
        .Produces(400)
        .Produces(500);

        // Obtener estadísticas
        group.MapGet("/stats", async (
            ISearchService searchService,
            ILogger<SearchSlice> logger) =>
        {
            try
            {
                var result = await searchService.SearchAsync("*", 1, 1);

                return Results.Ok(new
                {
                    totalDocuments = result.Found,
                    lastUpdated = DateTime.UtcNow
                });
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Error getting search stats");
                return Results.Problem("An error occurred while getting stats");
            }
        })
        .WithName("GetSearchStats")
        .WithSummary("Obtiene estadísticas de búsqueda")
        .WithDescription("Devuelve estadísticas del índice de búsqueda")
        .Produces<StatsResponse>()
        .Produces(500);
    }
}

public record SearchRequest(
    string Query,
    int Page = 1,
    int PerPage = 10
);

public record SearchResponse(
    string Query,
    List<WebsiteDocument> Results,
    PaginationInfo Pagination
);

public record PaginationInfo(
    int Page,
    int PerPage,
    int Total,
    int TotalPages
);

public record StatsResponse(
    int TotalDocuments,
    DateTime LastUpdated
);
