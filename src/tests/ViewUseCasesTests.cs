using Microsoft.EntityFrameworkCore;
using OtaiDesk.Domain;
using OtaiDesk.Modules.Tickets.Application;
using OtaiDesk.Modules.Tickets.Contracts;
using OtaiDesk.Modules.Tickets.Domain;
using OtaiDesk.Modules.Views.Domain;
using OtaiDesk.Modules.Views.Infrastructure;
using Xunit;

namespace OtaiDesk.Tests;

public sealed class ViewUseCasesTests
{
    private static readonly TicketFields VpnFields = new("Network", "high", "incident", "vpn");

    [Fact]
    public async Task The_dashboard_counts_open_tickets_and_a_view_can_filter_them()
    {
        await using var app = await TestDesk.Start("desk");
        var actor = await app.ApiActor();
        await app.Tickets.Create(actor, new NewTicket("VPN drops", "open", VpnFields, new Dictionary<string, string> { ["severity"] = "sev2" }));
        await app.Tickets.Create(actor, new NewTicket("Mail delay", "closed", new TicketFields("Mail", "low", "request", "mail"), new Dictionary<string, string>()));

        var dashboard = await app.Views.Dashboard(actor);
        Assert.Equal(DashboardLayouts.Auto, dashboard.Layout);
        Assert.Equal(2, dashboard.Shelves.Count);
        Assert.Equal(2, dashboard.Shelves[0].Spans.Count);
        Assert.Equal(4, dashboard.Shelves[1].Spans[0].Width);
        var open = dashboard.Widgets.Single(widget => widget.Kind == WidgetKinds.Count && widget.Title == "Open");
        var mine = dashboard.Widgets.Single(widget => widget.Kind == WidgetKinds.Count && widget.Title == "Mine");
        Assert.Equal(1, open.Count);
        Assert.Equal(0, mine.Count);
        var table = dashboard.Widgets.Single(widget => widget.Kind == WidgetKinds.Table);
        Assert.Equal("VPN drops", table.Rows.Single().Cells[1]);

        var board = await app.Views.Board(actor, ViewObjects.Ticket, null);
        var template = board.Templates.Single(item => item.Name == "All");
        var created = await app.Views.Create(actor, ViewObjects.Ticket, "VPN", false, template.Id);
        await app.Views.Update(actor, created, "VPN", false, ["title"], [new ViewFilter("title", "contains", "vpn")], new ViewSort("title", false));
        var filtered = await app.Views.Board(actor, ViewObjects.Ticket, created);
        Assert.Equal("VPN drops", Assert.Single(filtered.Rows).Cells[0]);

        var severity = await app.Catalog.Search(actor, new TicketQuery([new TicketClause("severity", "equals", "sev2")]));
        Assert.Equal("VPN drops", Assert.Single(severity).Title);
        var requester = await app.Catalog.Count(actor, new TicketQuery([new TicketClause("requester", "equals", "me")]));
        Assert.Equal(2, requester);

        await app.Views.SetLayout(actor, DashboardLayouts.Columns, 3);
        var columns = await app.Views.Dashboard(actor);
        Assert.Equal(DashboardLayouts.Columns, columns.Layout);
        Assert.Equal(3, columns.Columns);

        await app.Db.Database.ExecuteSqlRawAsync("ALTER TABLE Dashboards DROP COLUMN Layout");
        await app.Db.Database.ExecuteSqlRawAsync("ALTER TABLE Dashboards DROP COLUMN Columns");
        await ViewSchema.Align(app.Db);
        app.Db.ChangeTracker.Clear();
        var restored = await app.Views.Dashboard(actor);
        Assert.Equal(DashboardLayouts.Auto, restored.Layout);
        Assert.Equal(2, restored.Columns);
    }

    [Fact]
    public async Task A_view_keeps_the_requesters_tickets_and_rejects_a_bad_filter()
    {
        await using var app = await TestDesk.Start("desk");
        var actor = await app.ApiActor();
        await app.Tickets.Create(actor, new NewTicket("VPN drops", "open", VpnFields, new Dictionary<string, string>()));
        var board = await app.Views.Board(actor, ViewObjects.Ticket, null);
        var template = board.Templates.Single(item => item.Name == "All");
        var created = await app.Views.Create(actor, ViewObjects.Ticket, "Mine", false, template.Id);

        await app.Views.Update(actor, created, "Mine", false, ["title"], [new ViewFilter("requester", "equals", "me")], new ViewSort("title", false));
        var mine = await app.Views.Board(actor, ViewObjects.Ticket, created);
        Assert.Equal("VPN drops", Assert.Single(mine.Rows).Cells[0]);

        var unknown = Assert.ThrowsAsync<OtaiDeskRejectedException>(() => app.Views.Update(actor, created, "Mine", false, ["title"], [new ViewFilter("colour", "equals", "red")], new ViewSort("title", false)));
        Assert.Contains("colour", (await unknown).Message);
        var operatorError = Assert.ThrowsAsync<OtaiDeskRejectedException>(() => app.Views.Update(actor, created, "Mine", false, ["title"], [new ViewFilter("title", "gt", "a")], new ViewSort("title", false)));
        Assert.Contains("gt", (await operatorError).Message);
    }

    [Fact]
    public async Task The_dashboard_and_the_ticket_list_both_open_when_loaded_together()
    {
        await using var app = await TestDesk.Start("desk");
        var actor = await app.ApiActor();
        await app.Tickets.Create(actor, new NewTicket("VPN drops", "open", VpnFields, new Dictionary<string, string>()));

        var dashboardTask = app.Views.Dashboard(actor);
        var boardTask = app.Views.Board(actor, ViewObjects.Ticket, null);

        var dashboard = await dashboardTask;
        var board = await boardTask;
        Assert.Contains(dashboard.Widgets, widget => widget.Title == "Open" && widget.Count == 1);
        Assert.Contains(board.Rows, row => row.Cells.Contains("VPN drops"));
    }
}
