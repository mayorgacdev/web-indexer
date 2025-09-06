using WebIndexer.Shared.Domain;
using WebIndexer.Shared.Slices;
using WebIndexer.Shared.Services;
using WebIndexer.Shared.Models;
using WebIndexer.Shared.Extensions;

namespace WebIndexer.Features.Websites;

public sealed class CreateWebsite : ISlice
{
    public void AddEndpoint(IEndpointRouteBuilder endpointRouteBuilder)
    {
        endpointRouteBuilder.MapPost("/websites", async (CreateWebsiteRequest request, IWebsiteService websiteService) =>
        {
            var website = Website.Create(request.Url, request.Title, request.Description, request.FaviconUrl);

            var result = await websiteService.CreateWebsiteAsync(website);

            return result.IsSuccess
                ? Results.Ok(result.ToApiResponse())
                : Results.BadRequest(result.ToApiResponse());
        })
        .Produces<ApiResponse<WebsiteInfo>>(200)
        .Produces<ApiResponse<WebsiteInfo>>(400);
    }
}
