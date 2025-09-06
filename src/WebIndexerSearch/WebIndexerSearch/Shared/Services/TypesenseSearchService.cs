using Typesense;
using WebIndexerSearch.Shared.Models;
using System.Text.Json;

namespace WebIndexerSearch.Shared.Services;

public class TypesenseSearchService : ISearchService
{
    private readonly ITypesenseClient _typesenseClient;
    private readonly ILogger<TypesenseSearchService> _logger;
    private const string CollectionName = "websites";

    public TypesenseSearchService(ITypesenseClient typesenseClient, ILogger<TypesenseSearchService> logger)
    {
        _typesenseClient = typesenseClient;
        _logger = logger;
    }

    public async Task<bool> CreateCollectionIfNotExistsAsync()
    {
        try
        {
            try
            {
                await _typesenseClient.RetrieveCollection(CollectionName);
                _logger.LogInformation("Collection {CollectionName} already exists", CollectionName);
                return true;
            }
            catch
            {
                // La colección no existe, continuar con la creación
            }

            var schema = new Schema(
                CollectionName,
                new List<Field>
                {
                    new Field("id", FieldType.String, false),
                    new Field("url", FieldType.String, false),
                    new Field("title", FieldType.String, false),
                    new Field("description", FieldType.String, false),
                    new Field("favicon_url", FieldType.String, false),
                    new Field("page_count", FieldType.Int64, false),
                    new Field("created_at", FieldType.Int64, false),
                    new Field("created_by", FieldType.String, false)
                },
                "created_at"
            );

            await _typesenseClient.CreateCollection(schema);
            _logger.LogInformation("Collection {CollectionName} created successfully", CollectionName);
            return true;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error creating collection {CollectionName}", CollectionName);
            return false;
        }
    }

    public async Task IndexWebsiteAsync(WebsiteDocument document)
    {
        try
        {
            await CreateCollectionIfNotExistsAsync();

            var documentToIndex = new
            {
                id = document.Id,
                url = document.Url,
                title = document.Title,
                description = document.Description,
                favicon_url = document.FaviconUrl,
                page_count = document.PageCount,
                created_at = ((DateTimeOffset)document.CreatedAt).ToUnixTimeSeconds(),
                created_by = document.CreatedBy
            };

            await _typesenseClient.CreateDocument(CollectionName, documentToIndex);
            _logger.LogInformation("Document {DocumentId} indexed successfully", document.Id);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error indexing document {DocumentId}", document.Id);
            throw;
        }
    }

    public async Task<SearchResult<WebsiteDocument>> SearchAsync(string query, int page = 1, int perPage = 10)
    {
        try
        {
            var searchParameters = new SearchParameters(
                query,
                "title,description,url"
            )
            {
                Page = page,
                PerPage = perPage,
                SortBy = "created_at:desc"
            };

            var searchResult = await _typesenseClient.Search<object>(CollectionName, searchParameters);

            var jsonOptions = new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            };
            jsonOptions.Converters.Add(new Converters.UnixTimestampConverter());

            var hits = new List<WebsiteDocument>();
            if (searchResult.Hits != null)
            {
                foreach (var hit in searchResult.Hits)
                {
                    var documentJson = JsonSerializer.Serialize(hit.Document);
                    var document = JsonSerializer.Deserialize<WebsiteDocument>(documentJson, jsonOptions);
                    if (document != null)
                    {
                        hits.Add(document);
                    }
                }
            }

            return new SearchResult<WebsiteDocument>
            {
                Hits = hits,
                Found = searchResult.Found,
                Page = page,
                PerPage = perPage
            };
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error searching with query: {Query}", query);
            throw;
        }
    }

    public async Task DeleteWebsiteAsync(string id)
    {
        try
        {
            await _typesenseClient.DeleteDocument<object>(CollectionName, id);
            _logger.LogInformation("Document {DocumentId} deleted successfully", id);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error deleting document {DocumentId}", id);
            throw;
        }
    }
}
