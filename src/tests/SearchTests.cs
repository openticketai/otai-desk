using OtaiDesk.Domain;
using OtaiDesk.Modules.Search.Application;
using OtaiDesk.Modules.Search.Contracts;
using OtaiDesk.Modules.Search.Infrastructure;
using OtaiDesk.Modules.Tickets.Application;
using OtaiDesk.Modules.Tickets.Domain;
using Xunit;

namespace OtaiDesk.Tests;

public sealed class SearchTests
{
    private static readonly TicketFields Fields = new("Network", "high", "incident", "vpn");

    [Fact]
    public async Task A_search_opens_the_ticket_the_article_and_the_screen()
    {
        await using var app = await TestDesk.Start("desk");
        var actor = await app.ApiActor();
        var created = await app.Tickets.Create(actor, new NewTicket("Quartz relay failed", "open", Fields, new Dictionary<string, string>()));
        await app.Tickets.Reply(actor, created.Ticket.Id, new ArticleDraft("public-quartz-note", "Public note", "ada@example.com", "text/plain", "agent", false));
        await app.Tickets.Reply(actor, created.Ticket.Id, new ArticleDraft("secret-quartz-note", "Internal note", "ada@example.com", "text/plain", "agent", true));
        await app.Index.Replace(Guid.NewGuid(), [new SearchDocument("foreign", "ticket", "zz-foreign-quartz", "zz-foreign-quartz", "/tickets/foreign", Rights.TicketsRead, false)]);

        var ticket = Assert.Single(await app.Search.Find(actor, "Quartz relay"), hit => hit.Kind == "ticket");
        Assert.Equal("/tickets/" + created.Ticket.Id.ToString("D"), ticket.Href);
        var article = Assert.Single(await app.Search.Find(actor, "public-quartz-note"));
        Assert.Equal(ticket.Href, article.Href);
        var secret = Assert.Single(await app.Search.Find(actor, "secret-quartz-note"));
        Assert.Equal("article", secret.Kind);
        var screen = Assert.Single(await app.Search.Find(actor, "Data retention"), hit => hit.Kind == "screen");
        Assert.Equal("/admin/retention", screen.Href);
        Assert.Empty(await app.Search.Find(actor, "zz-foreign-quartz"));

        var reader = actor with { Rights = new HashSet<string>(StringComparer.Ordinal) { Rights.TicketsRead } };
        Assert.Empty(await app.Search.Find(reader, "secret-quartz-note"));
        Assert.Empty(await app.Search.Find(reader, "Data retention"));
        Assert.Single(await app.Search.Find(reader, "public-quartz-note"));

        await app.Tickets.Archive(actor, created.Ticket.Id);
        Assert.DoesNotContain(await app.Search.Find(actor, "Quartz relay"), hit => hit.Kind == "ticket");
    }

    [Fact]
    public async Task An_empty_search_is_rejected()
    {
        await using var app = await TestDesk.Start("desk");
        var actor = await app.ApiActor();
        var error = await Assert.ThrowsAsync<OtaiDeskRejectedException>(() => app.Search.Find(actor, "  "));
        Assert.Contains("search", error.Message);
    }
}
