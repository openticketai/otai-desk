using OtaiDesk.Domain;
using OtaiDesk.Modules.Search.Contracts;
using OtaiDesk.Shared;

namespace OtaiDesk.Modules.Search.Application;

public interface ISearchCorpus
{
    Task<SearchCorpus> Collect(Guid organizationId);
}

public sealed record SearchCorpus(IReadOnlyList<SearchDocument> Records, IReadOnlySet<string> InstalledPackages);

public static class SearchScreens
{
    public static IEnumerable<SearchDocument> For(IEnumerable<IDeskModule> modules, IReadOnlySet<string> installed, Guid organizationId)
    {
        foreach (var link in DeskNavigation.Shell(modules, Rights.All.ToHashSet(StringComparer.Ordinal), installed))
        {
            yield return new SearchDocument(
                SearchIds.Screen(organizationId, link.Href),
                "screen",
                link.Label,
                link.Label,
                link.Href,
                link.Right ?? "",
                false);
        }
    }
}

public sealed class SearchUseCases(ISearchIndex index, ISearchCorpus corpus, IEnumerable<IDeskModule> modules)
{
    public async Task<IReadOnlyList<SearchHit>> Find(Actor actor, string query)
    {
        var text = query.Trim();
        if (text.Length == 0)
        {
            throw new OtaiDeskRejectedException("Type a search.");
        }
        var collected = await corpus.Collect(actor.OrganizationId);
        var documents = collected.Records.Concat(SearchScreens.For(modules, collected.InstalledPackages, actor.OrganizationId)).ToList();
        await index.Replace(actor.OrganizationId, documents);
        return await index.Find(actor.OrganizationId, text, actor.Rights, actor.Rights.Contains(Rights.TicketsWrite));
    }
}
