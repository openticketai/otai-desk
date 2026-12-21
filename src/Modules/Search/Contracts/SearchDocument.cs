namespace OtaiDesk.Modules.Search.Contracts;

public sealed record SearchDocument(string Id, string Kind, string Title, string Text, string Href, string Right, bool Internal);

public sealed record SearchHit(string Kind, string Title, string Href, string Snippet);

public interface ISearchIndex
{
    Task Ensure();

    Task Replace(Guid organizationId, IReadOnlyList<SearchDocument> documents);

    Task<IReadOnlyList<SearchHit>> Find(Guid organizationId, string query, IReadOnlySet<string> rights, bool includeInternal);
}

public static class SearchIds
{
    public static string For(Guid organizationId, string kind, string key) => organizationId.ToString("N") + "-" + kind + "-" + key;

    public static string Screen(Guid organizationId, string href)
    {
        var body = href.Trim('/').Replace('/', '-');
        return For(organizationId, "screen", body.Length == 0 ? "dashboard" : body);
    }
}

public static class SearchText
{
    public const int Limit = 20;

    public static string Snippet(string text)
    {
        var trimmed = text.Trim();
        return trimmed.Length <= 140 ? trimmed : trimmed[..140];
    }
}
