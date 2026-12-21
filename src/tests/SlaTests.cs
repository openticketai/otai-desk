using Microsoft.EntityFrameworkCore;
using OtaiDesk.Domain;
using OtaiDesk.Modules.Sla.Domain;
using OtaiDesk.Modules.Tickets.Application;
using OtaiDesk.Modules.Tickets.Domain;
using OtaiDesk.Shared;
using Xunit;

namespace OtaiDesk.Tests;

public sealed class SlaTests
{
    private static readonly DateTimeOffset Opened = new(2026, 11, 16, 9, 0, 0, TimeSpan.Zero);

    [Fact]
    public void Working_time_skips_the_weekend()
    {
        var friday = new DateTimeOffset(2026, 11, 13, 16, 0, 0, TimeSpan.Zero);
        var calendar = WorkCalendar.Write(
        [
            new WorkWindow(DayOfWeek.Monday, 8 * 60, 17 * 60),
            new WorkWindow(DayOfWeek.Tuesday, 8 * 60, 17 * 60),
            new WorkWindow(DayOfWeek.Wednesday, 8 * 60, 17 * 60),
            new WorkWindow(DayOfWeek.Thursday, 8 * 60, 17 * 60),
            new WorkWindow(DayOfWeek.Friday, 8 * 60, 17 * 60),
        ]);

        var due = WorkCalendar.AddMinutes(friday, 120, "UTC", calendar);

        Assert.Equal(new DateTimeOffset(2026, 11, 16, 9, 0, 0, TimeSpan.Zero), due);
    }

    [Fact]
    public async Task Apply_waits_until_the_package_is_installed()
    {
        await using var desk = await TestDesk.Start("desk");
        var actor = await desk.ApiActor();

        var error = await Assert.ThrowsAsync<OtaiDeskRejectedException>(() => desk.Sla.Apply(actor, SlaTemplates.AlwaysOn.Id));

        Assert.Contains("Install", error.Message, StringComparison.Ordinal);
    }

    [Fact]
    public async Task A_template_sets_the_clock_on_tickets_opened_afterwards()
    {
        await using var desk = await TestDesk.Start("desk", new FixedTime(Opened));
        var actor = await desk.ApiActor();
        await desk.Desk.InstallPackage(PackageCatalog.Sla.Id);
        var before = await desk.Tickets.Create(actor, Draft("open"));
        Assert.Null(await desk.Sla.ForTicket(actor, before.Ticket.Id, Opened));

        await desk.Sla.Apply(actor, SlaTemplates.AlwaysOn.Id);
        var cards = await desk.Sla.Templates(actor);
        Assert.Equal(SlaTemplates.AlwaysOn.Id, Assert.Single(cards, card => card.Applied).Id);

        var created = await desk.Tickets.Create(actor, Draft("open"));
        var clock = await desk.Sla.ForTicket(actor, created.Ticket.Id, Opened);
        Assert.NotNull(clock);
        Assert.Equal("Always on", clock.Name);
        Assert.Equal(Opened.AddMinutes(15), clock.ResponseDue);
        Assert.Equal(Opened.AddMinutes(60), clock.UpdateDue);
        Assert.Equal(Opened.AddHours(4), clock.SolutionDue);
        Assert.False(clock.ResponseMet);
        Assert.Null(clock.Escalation);
    }

    [Fact]
    public async Task The_office_template_uses_Berlin_working_hours()
    {
        await using var desk = await TestDesk.Start("desk", new FixedTime(Opened));
        var actor = await desk.ApiActor();
        await desk.Desk.InstallPackage(PackageCatalog.Sla.Id);
        await desk.Sla.Apply(actor, SlaTemplates.SameDay.Id);

        var created = await desk.Tickets.Create(actor, Draft("open"));
        var clock = await desk.Sla.ForTicket(actor, created.Ticket.Id, Opened);

        Assert.NotNull(clock);
        Assert.Equal(new DateTimeOffset(2026, 11, 16, 10, 0, 0, TimeSpan.Zero), clock.ResponseDue);
    }

    [Fact]
    public async Task A_later_service_reply_meets_follow_up_and_closing_meets_solution()
    {
        await using var desk = await TestDesk.Start("desk", new FixedTime(Opened));
        var actor = await desk.ApiActor();
        await Ready(desk, actor);
        var created = await desk.Tickets.Create(actor, Draft("open"));
        await desk.Tickets.Reply(actor, created.Ticket.Id, Reply("First look", "agent"));

        var once = await desk.Sla.ForTicket(actor, created.Ticket.Id, Opened);
        Assert.NotNull(once);
        Assert.True(once.ResponseMet);
        Assert.False(once.UpdateMet);

        await desk.Tickets.Reply(actor, created.Ticket.Id, Reply("Still working", "agent"));
        var twice = await desk.Sla.ForTicket(actor, created.Ticket.Id, Opened);
        Assert.NotNull(twice);
        Assert.True(twice.UpdateMet);
        Assert.False(twice.SolutionMet);

        await desk.Tickets.Update(actor, created.Ticket.Id, new TicketChange(null, "closed", new TicketFields(null, null, null, null)), null);
        var solved = await desk.Sla.ForTicket(actor, created.Ticket.Id, Opened.AddHours(5));
        Assert.NotNull(solved);
        Assert.True(solved.SolutionMet);
        Assert.Null(solved.Escalation);
    }

    [Fact]
    public async Task A_passed_response_time_is_marked_escalated()
    {
        await using var desk = await TestDesk.Start("desk", new FixedTime(Opened));
        var actor = await desk.ApiActor();
        await Ready(desk, actor);
        var created = await desk.Tickets.Create(actor, Draft("open"));

        var clock = await desk.Sla.ForTicket(actor, created.Ticket.Id, Opened.AddMinutes(16));

        Assert.NotNull(clock);
        Assert.Equal("Response time passed", clock.Escalation);
    }

    [Fact]
    public async Task Uninstall_hides_the_clock_and_keeps_the_row()
    {
        await using var desk = await TestDesk.Start("desk", new FixedTime(Opened));
        var actor = await desk.ApiActor();
        await Ready(desk, actor);
        var created = await desk.Tickets.Create(actor, Draft("open"));

        await desk.Desk.UninstallPackage(PackageCatalog.Sla.Id);

        Assert.Null(await desk.Sla.ForTicket(actor, created.Ticket.Id, Opened));
        Assert.Equal(1, await desk.Db.Set<SlaClock>().CountAsync());

        await desk.Desk.InstallPackage(PackageCatalog.Sla.Id);
        Assert.NotNull(await desk.Sla.ForTicket(actor, created.Ticket.Id, Opened));
    }

    [Fact]
    public async Task A_new_template_does_not_rewrite_an_open_clock()
    {
        await using var desk = await TestDesk.Start("desk", new FixedTime(Opened));
        var actor = await desk.ApiActor();
        await Ready(desk, actor);
        var created = await desk.Tickets.Create(actor, Draft("open"));

        await desk.Sla.Apply(actor, SlaTemplates.SameDay.Id);
        var clock = await desk.Sla.ForTicket(actor, created.Ticket.Id, Opened);

        Assert.NotNull(clock);
        Assert.Equal(Opened.AddMinutes(15), clock.ResponseDue);
        Assert.Equal("Always on", clock.Name);
    }

    private static async Task Ready(TestDesk desk, Actor actor)
    {
        await desk.Desk.InstallPackage(PackageCatalog.Sla.Id);
        await desk.Sla.Apply(actor, SlaTemplates.AlwaysOn.Id);
    }

    private static NewTicket Draft(string status) =>
        new("VPN drops", status, new TicketFields("Network", "high", "incident", "vpn"), new Dictionary<string, string>());

    private static ArticleDraft Reply(string body, string sender) =>
        new(body, "Re: VPN drops", "ada@example.com", "text/plain", sender, false);

    private sealed class FixedTime(DateTimeOffset now) : TimeProvider
    {
        public override DateTimeOffset GetUtcNow() => now;
    }
}
