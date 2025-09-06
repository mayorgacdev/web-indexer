using MassTransit;
using SharedKernel.IntegrationEvents.WebIndexer;
using WebIndexerSearch.Shared.Models;
using WebIndexerSearch.Shared.Services;

namespace WebIndexerSearch.Shared.Consumers;

public class WebsiteCreatedConsumer : IConsumer<WebsiteCreated>
{
    private readonly ISearchService _searchService;
    private readonly ILogger<WebsiteCreatedConsumer> _logger;

    public WebsiteCreatedConsumer(ISearchService searchService, ILogger<WebsiteCreatedConsumer> logger)
    {
        _searchService = searchService;
        _logger = logger;
    }

    public async Task Consume(ConsumeContext<WebsiteCreated> context)
    {
        try
        {
            var message = context.Message;
            _logger.LogInformation("Processing WebsiteCreated event for URL: {Url}", message.Url);

            var document = new WebsiteDocument
            {
                Id = message.Id.ToString(),
                Url = message.Url,
                Title = message.Title,
                Description = message.Description,
                FaviconUrl = message.FaviconUrl,
                PageCount = message.PageCount,
                CreatedAt = message.CreatedAt,
                CreatedBy = message.CreatedBy
            };

            await _searchService.IndexWebsiteAsync(document);

            _logger.LogInformation("Successfully indexed website: {Url}", message.Url);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error processing WebsiteCreated event for URL: {Url}", context.Message.Url);
            throw;
        }
    }

}
