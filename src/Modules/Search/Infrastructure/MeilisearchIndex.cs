using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using OtaiDesk.Modules.Search.Contracts;

namespace OtaiDesk.Modules.Search.Infrastructure;

public sealed class MeilisearchIndex(HttpClient http) : ISearchIndex
{
    private const string Index = "indexes/desk";
    private static readonly string[] Searchable = ["title", "text"];
    private static readonly string[] Filterable = ["organizationId", "right", "internal"];
    private static readonly string[] Displayed = ["kind", "title", "href", "text"];
    private static readonly JsonSerializerOptions Json = new(JsonSerializerDefaults.Web);

    public async Task Ensure()
    {
        using var lookup = await http.GetAsync(Index);
        if (lookup.StatusCode == HttpStatusCode.NotFound)
        {
            using var created = await Send(HttpMethod.Post, "indexes", new { uid = "desk", primaryKey = "id" });
            await Wait(created);
        }
        else if (!lookup.IsSuccessStatusCode)
        {
            throw new InvalidOperationException("Meilisearch index lookup returned " + (int)lookup.StatusCode + ": " + await lookup.Content.ReadAsStringAsync());
        }
        using var settings = await Send(HttpMethod.Patch, Index + "/settings", new
        {
            searchableAttributes = Searchable,
            filterableAttributes = Filterable,
            displayedAttributes = Displayed,
        });
        await Wait(settings);
    }

    public async Task Replace(Guid organizationId, IReadOnlyList<SearchDocument> documents)
    {
        using var deleted = await Send(HttpMethod.Post, Index + "/documents/delete", new { filter = "organizationId = \"" + organizationId.ToString("D") + "\"" });
        await Wait(deleted);
        if (documents.Count == 0)
        {
            return;
        }
        var payload = documents.Select(document => new MeiliDocument(
            document.Id,
            organizationId.ToString("D"),
            document.Kind,
            document.Title,
            document.Text,
            document.Href,
            document.Right,
            document.Internal)).ToList();
        using var added = await Send(HttpMethod.Post, Index + "/documents?primaryKey=id", payload);
        await Wait(added);
    }

    public async Task<IReadOnlyList<SearchHit>> Find(Guid organizationId, string query, IReadOnlySet<string> rights, bool includeInternal)
    {
        var chosen = rights.Select(right => "\"" + right + "\"").ToArray();
        if (chosen.Length == 0)
        {
            return [];
        }
        var filter = "organizationId = \"" + organizationId.ToString("D") + "\" AND right IN [" + string.Join(", ", chosen) + "]";
        if (!includeInternal)
        {
            filter += " AND internal = false";
        }
        using var result = await Send(HttpMethod.Post, Index + "/search", new { q = query, filter, limit = SearchText.Limit });
        var hits = result.RootElement.GetProperty("hits");
        return hits.EnumerateArray().Select(hit => new SearchHit(
            hit.GetProperty("kind").GetString() ?? "",
            hit.GetProperty("title").GetString() ?? "",
            hit.GetProperty("href").GetString() ?? "",
            SearchText.Snippet(hit.GetProperty("text").GetString() ?? ""))).ToList();
    }

    private async Task<JsonDocument> Send(HttpMethod method, string path, object body)
    {
        using var request = new HttpRequestMessage(method, path) { Content = JsonContent.Create(body, options: Json) };
        using var response = await http.SendAsync(request);
        var payload = await response.Content.ReadAsStringAsync();
        if (!response.IsSuccessStatusCode)
        {
            throw new InvalidOperationException("Meilisearch " + method + " " + path + " returned " + (int)response.StatusCode + ": " + payload);
        }
        return JsonDocument.Parse(payload.Length == 0 ? "{}" : payload);
    }

    private async Task Wait(JsonDocument task)
    {
        var uid = task.RootElement.GetProperty("taskUid").GetInt64();
        for (var attempt = 0; attempt < 120; attempt++)
        {
            using var status = await Get("tasks/" + uid);
            var name = status.RootElement.GetProperty("status").GetString();
            if (name == "succeeded")
            {
                return;
            }
            if (name == "failed")
            {
                throw new InvalidOperationException("Meilisearch failed: " + status.RootElement.GetProperty("error"));
            }
            await Task.Delay(50);
        }
        throw new InvalidOperationException("Meilisearch did not finish the index update.");
    }

    private async Task<JsonDocument> Get(string path)
    {
        using var response = await http.GetAsync(path);
        var payload = await response.Content.ReadAsStringAsync();
        if (!response.IsSuccessStatusCode)
        {
            throw new InvalidOperationException("Meilisearch GET " + path + " returned " + (int)response.StatusCode + ": " + payload);
        }
        return JsonDocument.Parse(payload);
    }

    private sealed record MeiliDocument(string Id, string OrganizationId, string Kind, string Title, string Text, string Href, string Right, bool Internal);
}
