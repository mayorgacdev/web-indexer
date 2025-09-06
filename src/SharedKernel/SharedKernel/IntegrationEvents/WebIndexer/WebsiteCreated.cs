namespace SharedKernel.IntegrationEvents.WebIndexer;

public record WebsiteCreated(
    Guid Id,
    string Url,
    string Title,
    string Description,
    string FaviconUrl,
    long PageCount,
    DateTime CreatedAt,
    string CreatedBy
);
