using System.Text.Json.Serialization;
using WebIndexerSearch.Shared.Converters;

namespace WebIndexerSearch.Shared.Models;

public class WebsiteDocument
{
    [JsonPropertyName("id")]
    public string Id { get; set; } = string.Empty;

    [JsonPropertyName("url")]
    public string Url { get; set; } = string.Empty;

    [JsonPropertyName("title")]
    public string Title { get; set; } = string.Empty;

    [JsonPropertyName("description")]
    public string Description { get; set; } = string.Empty;

    [JsonPropertyName("favicon_url")]
    public string FaviconUrl { get; set; } = string.Empty;

    [JsonPropertyName("page_count")]
    public long PageCount { get; set; }

    [JsonPropertyName("created_at")]
    [JsonConverter(typeof(UnixTimestampConverter))]
    public DateTime CreatedAt { get; set; }

    [JsonPropertyName("created_by")]
    public string CreatedBy { get; set; } = string.Empty;
}
