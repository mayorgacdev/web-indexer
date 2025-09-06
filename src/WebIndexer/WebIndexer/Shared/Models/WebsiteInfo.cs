namespace WebIndexer.Shared.Models;

public record WebsiteInfo(string Url, string Title, string Description, string FaviconUrl, long PageCount, Guid Id);
public record CreateWebsiteRequest(string Url, string Title, string Description, string FaviconUrl);