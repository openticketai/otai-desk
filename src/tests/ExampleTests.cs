using OtaiDesk.Data;
using OtaiDesk.Domain;
using OtaiDesk.Modules.Admin.Application;
using OtaiDesk.Modules.Admin.Infrastructure;
using OtaiDesk.Modules.Tickets.Application;
using OtaiDesk.Services;
using Xunit;

namespace OtaiDesk.Tests;

public sealed class ExampleTests
{
    [Fact]
    public async Task Development_examples_fill_the_catalogs_once()
    {
        await using var app = await TestDesk.Start("desk");
        var actor = await app.ApiActor();
        var examples = new DevExamples(app.Desk, Allow.Development);
        var tickets = new TicketExamples(app.Tickets, Allow.Development);
        var admin = new AdminExamples(new AdminUseCases(new AdminStore(app.Db), TimeProvider.System, new DeskDbGate()), Allow.Development);

        await examples.AddFaqs(actor);
        await examples.AddUsers(actor);
        await examples.AddAccounts(actor);
        await examples.AddAttributes(actor);
        await tickets.Add(actor);
        await admin.AddQueues(actor);
        await admin.AddSettings(actor);

        var faqs = await app.Desk.ListFaqs(actor);
        Assert.Equal(5, faqs.Count);
        Assert.Contains(faqs, faq => faq.Question == "How do I reset my password?" && faq.Answer.Contains("Forgot password", StringComparison.Ordinal));

        var users = await app.Desk.ListUsers(actor);
        Assert.Contains(users, user => user.Email == "mira.klein@example.test" && user.DisplayName == "Mira Klein");
        Assert.Contains(users, user => user.Email == "jonas.weber@example.test");

        var accounts = await app.Desk.ListAccounts(actor);
        Assert.Equal(["Harbor Logistics", "Northwind Clinic", "Stadtwerke Muster"], accounts.Select(account => account.Name).Order().ToArray());
        Assert.Equal("northwind.example", Assert.Single(accounts, account => account.Name == "Northwind Clinic").Domain);

        var definitions = await app.Desk.ListDefinitions(actor);
        Assert.Contains(definitions, definition => definition.Name == "floor" && definition.Label == "Floor");
        Assert.Contains(definitions, definition => definition.Name == "site_phone");
        Assert.Contains(definitions, definition => definition.Name == "office_city");

        var opened = await app.Tickets.Search(actor, new TicketFilter(null, null, null));
        Assert.Equal(5, opened.Count);
        var vpn = await app.Tickets.Get(actor, opened.Single(item => item.Ticket.Title == "VPN drops every hour").Ticket.Id);
        Assert.Equal("Network", vpn.Ticket.Queue);
        Assert.Equal("high", vpn.Ticket.Priority);
        Assert.Contains("Berlin", Assert.Single(vpn.Ticket.Articles).Body);
        Assert.Equal("manual", vpn.Attributes["source"]);

        await examples.AddFaqs(actor);
        await examples.AddUsers(actor);
        await examples.AddAccounts(actor);
        await examples.AddAttributes(actor);
        await tickets.Add(actor);
        await admin.AddQueues(actor);
        await admin.AddSettings(actor);

        Assert.Equal(5, (await app.Desk.ListFaqs(actor)).Count);
        Assert.Equal(users.Count, (await app.Desk.ListUsers(actor)).Count);
        Assert.Equal(3, (await app.Desk.ListAccounts(actor)).Count);
        Assert.Equal(definitions.Count, (await app.Desk.ListDefinitions(actor)).Count);
        Assert.Equal(5, (await app.Tickets.Search(actor, new TicketFilter(null, null, null))).Count);
        var snapshot = await new AdminUseCases(new AdminStore(app.Db), TimeProvider.System, new DeskDbGate()).Load(actor);
        Assert.Equal(["Accounts", "Network", "Office"], snapshot.Queues.Select(queue => queue.Name).Order().ToArray());
        Assert.Equal(13, snapshot.Settings.Count);
    }

    [Fact]
    public async Task Examples_are_refused_outside_development()
    {
        await using var app = await TestDesk.Start("desk");
        var actor = await app.ApiActor();
        var examples = new DevExamples(app.Desk, Allow.Production);

        var error = await Assert.ThrowsAsync<OtaiDeskRejectedException>(() => examples.AddFaqs(actor));

        Assert.Contains("development", error.Message);
        Assert.Empty(await app.Desk.ListFaqs(actor));
    }

    private sealed class Allow(bool development) : IDeskEnvironment
    {
        public static readonly Allow Development = new(true);
        public static readonly Allow Production = new(false);

        public bool IsDevelopment { get; } = development;
    }
}
