namespace WebIndexer.Shared.Domain;

public class Website : AuditableEntity
{
    public required string Url { get; set; }
    public required string Title { get; set; }
    public required string Description { get; set; }
    public required string FaviconUrl { get; set; }
    public required long PageCount { get; set; }

    public static Website Create(string url, string title, string description, string faviconUrl, long pageCount = 0) => new Website
    {
        Url = url,
        Title = title,
        Description = description,
        FaviconUrl = faviconUrl,
        PageCount = pageCount,
    };

}
