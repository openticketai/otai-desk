using System.Globalization;
using OtaiDesk.Data;
using OtaiDesk.Domain;
using OtaiDesk.Localization;
using OtaiDesk.Shared;
using Xunit;

namespace OtaiDesk.Tests;

public sealed class WordingTests
{
    [Fact]
    public void A_package_translates_its_own_strings()
    {
        var german = WordingLookup.Resolve("Knowledge", CultureInfo.GetCultureInfo("de"), null);
        var english = WordingLookup.Resolve("Knowledge", CultureInfo.GetCultureInfo("en"), null);
        Assert.Equal("Wissensdatenbank", german.Value);
        Assert.True(german.Found);
        Assert.Equal("Knowledge", english.Value);
        Assert.Equal(
            "Konfigurationselemente. Eine Klasse, ein Name, eine Nummer und benutzerdefinierte Attribute.",
            PackageCatalog.German("Configuration items. A class, a name, a number, and custom attributes."));
        Assert.True(DeskTextCatalog.Has("CMDB"));
    }

    [Fact]
    public async Task An_override_belongs_to_one_organization_and_can_be_cleared()
    {
        await using var app = await TestDesk.Start("desk");
        var admin = await app.ApiActor();
        var otherId = Guid.NewGuid();
        app.Db.Organizations.Add(new OrganizationRow { Id = otherId, Name = "Other", Slug = "other" });
        await app.Db.SaveChangesAsync();
        var other = new Actor(Guid.NewGuid(), otherId, "other@example.com", "Other", admin.Rights, Designs.LightForrest);

        var before = await app.Desk.Wording(admin);
        Assert.Contains(before, line => line.Name == "Knowledge" && line.German == "Wissensdatenbank");

        await app.Desk.SaveWording(admin, "Queue", "Team", "Gruppe");
        await app.Desk.SaveWording(other, "Queue", "Line", "Schlange");

        var adminQueue = One(await app.Desk.Wording(admin), "Queue");
        var otherQueue = One(await app.Desk.Wording(other), "Queue");
        Assert.Equal("Team", adminQueue.English);
        Assert.Equal("Gruppe", adminQueue.German);
        Assert.Equal("Line", otherQueue.English);
        Assert.Equal("Schlange", otherQueue.German);
        Assert.Equal("Team", app.Wording.Find(admin.OrganizationId, "en", "Queue"));
        var snapshot = await app.Cache.Read(WordingShare.Key);
        Assert.NotNull(snapshot);
        var shared = new WordingCache();
        shared.Import(snapshot);
        Assert.Equal("Team", shared.Find(admin.OrganizationId, "en", "Queue"));
        Assert.Equal("Line", shared.Find(other.OrganizationId, "en", "Queue"));

        var shown = WordingLookup.Resolve("Queue", CultureInfo.GetCultureInfo("de"), app.Wording.Find(admin.OrganizationId, "de", "Queue"));
        Assert.Equal("Gruppe", shown.Value);

        await app.Desk.SaveWording(admin, "Queue", "", "");
        var cleared = One(await app.Desk.Wording(admin), "Queue");
        Assert.Equal("Queue", cleared.English);
        Assert.Equal("Warteschlange", cleared.German);
        Assert.Equal("Line", One(await app.Desk.Wording(other), "Queue").English);
        Assert.Null(app.Wording.Find(admin.OrganizationId, "en", "Queue"));
        var afterClear = await app.Cache.Read(WordingShare.Key);
        Assert.NotNull(afterClear);
        var sharedAfterClear = new WordingCache();
        sharedAfterClear.Import(afterClear);
        Assert.Null(sharedAfterClear.Find(admin.OrganizationId, "en", "Queue"));
        Assert.Equal("Line", sharedAfterClear.Find(other.OrganizationId, "en", "Queue"));
    }

    [Fact]
    public async Task An_agent_cannot_change_wording_and_an_unknown_string_is_rejected()
    {
        await using var app = await TestDesk.Start("desk");
        var admin = await app.ApiActor();
        await app.Desk.CreateUser(admin, "ada@example.com", "Ada", "agent", Designs.LightForrest);
        var agent = await app.Desk.PersonFromOidc("ada-subject", "ada@example.com", "Ada");

        var denied = await Assert.ThrowsAsync<OtaiDeskRejectedException>(() => app.Desk.SaveWording(agent, "Queue", "Team", "Gruppe"));
        Assert.Equal("You cannot change wording", denied.Message);
        var unknown = await Assert.ThrowsAsync<OtaiDeskRejectedException>(() => app.Desk.SaveWording(admin, "Not a string", "X", "Y"));
        Assert.Equal("Unknown string: Not a string", unknown.Message);
    }

    private static WordingLine One(IReadOnlyList<WordingLine> lines, string name)
    {
        return lines.Single(line => line.Name == name);
    }
}
