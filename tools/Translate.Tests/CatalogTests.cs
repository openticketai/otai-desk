using System.Text.Json;
using Xunit;

namespace OtaiDesk.Translate.Tests;

public sealed class CatalogTests
{
    [Fact]
    public void A_new_English_string_is_translated_and_an_existing_German_string_stays()
    {
        var english = new Dictionary<string, string>(StringComparer.Ordinal) { ["Sign out"] = "Sign out", ["Save"] = "Save" };
        var german = new Dictionary<string, string>(StringComparer.Ordinal) { ["Sign out"] = "Abmelden" };

        var missing = StringCatalog.Missing(english, german);
        var applied = StringCatalog.Apply(english, german, new Dictionary<string, string>(StringComparer.Ordinal) { ["Save"] = " Speichern " });

        Assert.Equal(["Save"], missing);
        Assert.Equal("Abmelden", applied["Sign out"]);
        Assert.Equal("Speichern", applied["Save"]);
    }

    [Fact]
    public void A_fenced_model_reply_is_read_as_the_German_map()
    {
        const string content = """
            ```json
            {"Sign out":"Abmelden"}
            ```
            """;
        using var document = JsonDocument.Parse(GermanTranslator.JsonBody(content));

        var map = GermanTranslator.ReadMap(document.RootElement, ["Sign out"]);

        Assert.Equal("Abmelden", map["Sign out"]);
    }
}
