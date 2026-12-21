using OtaiDesk.Modules.Search.Contracts;

namespace OtaiDesk.Modules.Search.Infrastructure;

public sealed class MemorySearchIndex : ISearchIndex
{
    private readonly List<Stored> rows = [];

    public Task Ensure() => Task.CompletedTask;

    public Task Replace(Guid organizationId, IReadOnlyList<SearchDocument> documents)
    {
        rows.RemoveAll(row => row.OrganizationId == organizationId);
        rows.AddRange(documents.Select(document => new Stored(organizationId, document)));
        return Task.CompletedTask;
    }

    public Task<IReadOnlyList<SearchHit>> Find(Guid organizationId, string query, IReadOnlySet<string> rights, bool includeInternal)
    {
        var tokens = query.Split(' ', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
        var hits = rows
            .Where(row => row.OrganizationId == organizationId && Allowed(row.Document, rights, includeInternal) && Matches(row.Document, tokens))
            .Take(SearchText.Limit)
            .Select(row => new SearchHit(row.Document.Kind, row.Document.Title, row.Document.Href, SearchText.Snippet(row.Document.Text)))
            .ToList();
        return Task.FromResult<IReadOnlyList<SearchHit>>(hits);
    }

    private static bool Allowed(SearchDocument document, IReadOnlySet<string> rights, bool includeInternal)
    {
        if (document.Internal && !includeInternal)
        {
            return false;
        }
        return document.Right.Length == 0 || rights.Contains(document.Right);
    }

    private static bool Matches(SearchDocument document, string[] tokens)
    {
        var haystack = document.Title + " " + document.Text;
        return tokens.All(token => haystack.Contains(token, StringComparison.OrdinalIgnoreCase));
    }

    private sealed record Stored(Guid OrganizationId, SearchDocument Document);
}
