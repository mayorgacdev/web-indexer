using WebIndexerSearch.Shared.Models;

namespace WebIndexerSearch.Shared.Services;

public interface ISearchService
{
    Task IndexWebsiteAsync(WebsiteDocument document);
    Task<SearchResult<WebsiteDocument>> SearchAsync(string query, int page = 1, int perPage = 10);
    Task DeleteWebsiteAsync(string id);
    Task<bool> CreateCollectionIfNotExistsAsync();
}

public class SearchResult<T>
{
    public List<T> Hits { get; set; } = new();
    public int Found { get; set; }
    public int Page { get; set; }
    public int PerPage { get; set; }
    public int TotalPages => (int)Math.Ceiling((double)Found / PerPage);
}
