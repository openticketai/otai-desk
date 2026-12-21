using System.Text.Json;
using OtaiDesk.Cache;
using OtaiDesk.Data;

namespace OtaiDesk.Localization;

public sealed class WordingShare(WordingCache wording, IDeskCache cache)
{
    public const string Key = "wording";

    private static readonly TimeSpan Life = TimeSpan.FromMinutes(2);

    public async Task Refresh(Func<Task<List<TextOverrideRow>>> load)
    {
        var stored = await cache.Read(Key);
        if (stored is not null)
        {
            try
            {
                wording.Import(stored);
                return;
            }
            catch (JsonException)
            {
                await cache.Drop(Key);
            }
        }
        wording.Replace(await load());
        await Publish();
    }

    public async Task Publish() => await cache.Write(Key, wording.Export(), Life);
}

public static class WordingSnapshot
{
    private static readonly JsonSerializerOptions Json = new(JsonSerializerDefaults.Web);

    public static string Write(IReadOnlyList<TextOverrideRow> rows) => JsonSerializer.Serialize(rows.Select(Entry.From), Json);

    public static IReadOnlyList<Entry> Read(string json) =>
        JsonSerializer.Deserialize<List<Entry>>(json, Json) ?? throw new JsonException("Wording cache was empty");

    public sealed record Entry(Guid OrganizationId, string Culture, string Name, string Value)
    {
        public static Entry From(TextOverrideRow row) => new(row.OrganizationId, row.Culture, row.Name, row.Value);
    }
}
