using OtaiDesk.Data;
using OtaiDesk.Domain;
using OtaiDesk.Modules.Admin.Application;
using OtaiDesk.Modules.Admin.Infrastructure;
using OtaiDesk.Modules.Tickets.Application;
using OtaiDesk.Modules.Tickets.Domain;
using OtaiDesk.Shared;
using Xunit;

namespace OtaiDesk.Tests;

public sealed class OtaiDeskRulesTests
{
    [Fact]
    public async Task A_mismatched_field_pair_is_rejected()
    {
        await using var app = await TestDesk.Start("desk");
        var actor = await app.ApiActor();
        await Assert.ThrowsAsync<OtaiDeskRejectedException>(() => app.Desk.CreateDefinition(actor, "note", "Note", "A note", "string", "checkbox", "text", "Details", false, null));
    }

    [Fact]
    public async Task A_standard_field_keeps_a_real_value_and_rejects_a_bad_one()
    {
        await using var app = await TestDesk.Start("desk");
        var actor = await app.ApiActor();
        var fields = new (string Name, string Kind, string Input, string View, string Good, string Bad)[]
        {
            ("mail", "email", "email", "email", "ada@example.com", "not-an-email"),
            ("secret", "password", "password", "password", "correct horse", "line\nbreak"),
            ("site", "url", "url", "url", "https://example.com", "javascript:alert(1)"),
            ("phone", "phone", "tel", "tel", "+49 30 1234567", "call me"),
            ("when", "time", "time", "time", "09:30", "noon"),
            ("spent", "duration", "duration", "duration", "1h 30m", "soon"),
            ("pin", "location", "location", "location", "52.52, 13.40", "Berlin"),
            ("town", "city", "city", "city", "Berlin", "!!!"),
            ("region", "state", "state", "state", "Berlin", "###"),
            ("land", "country", "country", "country", "DE", "Germany"),
            ("tongue", "language", "language", "language", "de", "elvish"),
        };
        foreach (var field in fields)
        {
            await app.Desk.CreateDefinition(actor, field.Name, field.Name, field.Name, field.Kind, field.Input, field.View, "Person", false, null);
        }

        actor = await app.ApiActor();
        var posted = fields.ToDictionary(field => field.Name, field => field.Good);
        var ticket = new TicketFields("Network", "high", "incident", "vpn");
        var created = await app.Tickets.Create(actor, new NewTicket("Field check", "open", ticket, posted));
        foreach (var field in fields)
        {
            Assert.Equal(field.Good, created.Attributes[field.Name]);
        }

        var badMail = new Dictionary<string, string> { ["mail"] = "not-an-email" };
        var mailError = await Assert.ThrowsAsync<OtaiDeskRejectedException>(() => app.Tickets.Create(actor, new NewTicket("Field check", "open", ticket, badMail)));
        Assert.Contains("mail", mailError.Message);

        var badSecret = new Dictionary<string, string> { ["secret"] = "line\nbreak" };
        var secretError = await Assert.ThrowsAsync<OtaiDeskRejectedException>(() => app.Tickets.Create(actor, new NewTicket("Field check", "open", ticket, badSecret)));
        Assert.DoesNotContain("line", secretError.Message);
    }

    [Fact]
    public async Task Desk_core_creates_a_ticket_and_keeps_designs_personal()
    {
        await using var app = await TestDesk.Start("desk");
        var desk = app.Desk;
        var created = await desk.CreateUser(await app.ApiActor(), "ada@example.com", "Ada", "agent", Designs.LightForrest);
        var actor = await desk.PersonFromOidc("ada-subject", "ada@example.com", "Ada");
        Assert.Equal(created.Id, actor.Id);
        var fields = new TicketFields("Hardware", "low", "incident", null);
        var ticket = await app.Tickets.Create(actor, new NewTicket("Printer jam", "open", fields, new Dictionary<string, string>()));
        Assert.StartsWith("IT-", ticket.Ticket.TicketNumber);
        await Assert.ThrowsAsync<OtaiDeskRejectedException>(() => desk.CreateDesign(actor, "Paint", DesignColors.Parse("green", "#ffffff", "#ffffff", "#ffffff", "#ffffff", "#ffffff", "0.5rem", "0.25rem")));
        await Assert.ThrowsAsync<OtaiDeskRejectedException>(() => desk.CreateDesign(actor, "Wide", DesignColors.Parse("#102010", "#203020", "#304030", "#e0f0e0", "#90a090", "#3a7a4a", "0.5rem", "2rem")));
        var own = await desk.CreateDesign(actor, "Moss", DesignColors.Parse("#102010", "#203020", "#304030", "#e0f0e0", "#90a090", "#3a7a4a", "0px", "0.2rem"));
        Assert.Equal("0px", own.Radius);
        Assert.Equal("0.2rem", own.Space);
        await desk.SelectDesign(actor, own.Id);
        await Assert.ThrowsAsync<OtaiDeskRejectedException>(() => desk.SelectDesign(actor, "missing-skin"));
        var other = await desk.CreateUser(await app.ApiActor(), "bea@example.com", "Bea", "employee", Designs.DarkForrest);
        var bea = await desk.PersonFromOidc("bea-subject", "bea@example.com", "Bea");
        await Assert.ThrowsAsync<OtaiDeskRejectedException>(() => desk.SelectDesign(bea, own.Id));
        Assert.Equal(Designs.DarkForrest, (await desk.ActorById(other.Id))!.DesignId);
        var hired = await desk.PersonFromOidc("new-subject", "new@example.com", "New Person");
        Assert.DoesNotContain(Rights.UsersManage, hired.Rights);
        await desk.ArchiveUser(await app.ApiActor(), hired.Id);
        await Assert.ThrowsAsync<OtaiDeskRejectedException>(() => desk.PersonFromOidc("new-subject", "new@example.com", "New Person"));
    }

    [Fact]
    public async Task Archiving_hides_an_account_and_keeps_the_row()
    {
        await using var app = await TestDesk.Start("desk");
        var actor = await app.ApiActor();
        var created = await app.Desk.CreateAccount(actor, "Acme", "acme.test");
        await app.Desk.UpdateAccount(actor, created.Id, "Acme GmbH", "acme.test");
        await app.Desk.ArchiveAccount(actor, created.Id);
        Assert.Empty(await app.Desk.ListAccounts(actor));
        var stored = await app.Db.CustomerAccounts.FindAsync(created.Id);
        Assert.NotNull(stored);
        Assert.Equal("Acme GmbH", stored!.Name);
        Assert.NotNull(stored.ArchivedAt);
    }

    [Fact]
    public async Task External_provider_fails_loud()
    {
        await using var app = await TestDesk.Start("otobo");
        var actor = await app.ApiActor();
        var filter = new TicketFilter(null, null, null);
        var error = await Assert.ThrowsAsync<ConnectorUnwiredException>(() => app.Tickets.Search(actor, filter));
        Assert.Contains("otobo", error.Message);
    }

    [Fact]
    public async Task Each_screen_attribute_and_faq_action_has_a_described_privilege()
    {
        await using var app = await TestDesk.Start("desk");
        var actor = await app.ApiActor();
        await app.Desk.CreateDefinition(actor, "badge", "Badge", "A badge", "string", "text", "text", "Details", false, null);
        var admin = new AdminUseCases(new AdminStore(app.Db), TimeProvider.System, new DeskDbGate());
        var privileges = (await admin.Load(actor)).Privileges;

        Assert.Contains(privileges, item => item.Name == Rights.ScreenTickets && item.Description == "Open Tickets.");
        Assert.Contains(privileges, item => item.Name == "ticket:description:read" && item.Description == "Read the Description attribute.");
        Assert.Contains(privileges, item => item.Name == "ticket:description:write" && item.Description == "Change the Description attribute.");
        Assert.Contains(privileges, item => item.Name == "ticket:badge:read" && item.Description == "Read the Badge attribute.");
        Assert.Contains(privileges, item => item.Name == "ticket:badge:write" && item.Description == "Change the Badge attribute.");
        Assert.Contains(privileges, item => item.Name == Rights.FaqRead && item.Description == "Read FAQ entries.");
        Assert.Contains(privileges, item => item.Name == Rights.FaqCreate && item.Description == "Create FAQ entries.");
        Assert.Contains(privileges, item => item.Name == Rights.FaqEdit && item.Description == "Edit FAQ entries.");
        Assert.All(privileges, item => Assert.False(string.IsNullOrWhiteSpace(item.Description)));

        var blocked = new Actor(actor.Id, actor.OrganizationId, actor.Email, actor.DisplayName, new HashSet<string> { Rights.TicketsRead }, Designs.LightForrest);
        var denied = await Assert.ThrowsAsync<OtaiDeskRejectedException>(() => app.Desk.ListFaqs(blocked));
        Assert.Contains("FAQ", denied.Message);
        var status = await Assert.ThrowsAsync<OtaiDeskRejectedException>(() => app.Tickets.Create(blocked, new NewTicket("Printer", "open", new TicketFields(null, null, null, null), new Dictionary<string, string>())));
        Assert.Contains("status", status.Message);
    }
}
