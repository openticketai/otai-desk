using OtaiDesk.Domain;
using OtaiDesk.Modules.Admin;
using OtaiDesk.Modules.Privacy;
using OtaiDesk.Modules.Studio;
using OtaiDesk.Modules.Tickets;
using OtaiDesk.Modules.Views;
using OtaiDesk.Shared;
using Xunit;

namespace OtaiDesk.Tests;

public sealed class DeskNavigationTests
{
    private static readonly IDeskModule[] Modules = [new TicketsModule(), new ViewsModule(), new StudioModule(), new AdminModule(), new PrivacyModule()];

    [Fact]
    public async Task An_admin_sees_the_admin_menu_and_an_agent_does_not()
    {
        await using var app = await TestDesk.Start("desk");
        var admin = await app.ApiActor();
        var adminShell = DeskNavigation.Shell(Modules, admin.Rights, new HashSet<string>());
        Assert.Contains(adminShell, link => link.Href == "/tickets");
        Assert.Contains(adminShell, link => link.Href == "/admin/access" && link.Label == "Queues, roles, privileges");
        Assert.Contains(adminShell, link => link.Href == "/admin/email" && link.Label == "Email management");
        Assert.Contains(adminShell, link => link.Href == "/admin/notifications" && link.Label == "Notification management");
        Assert.Contains(adminShell, link => link.Href == "/admin/ticket-settings" && link.Label == "Ticket settings");
        Assert.Contains(adminShell, link => link.Href == "/admin/auth" && link.Label == "Auth management");
        Assert.Contains(adminShell, link => link.Href == "/admin/backups" && link.Label == "Backups & restore");
        Assert.Contains(adminShell, link => link.Href == "/admin/update" && link.Label == "Updates");
        Assert.Contains(adminShell, link => link.Href == "/admin/retention" && link.Label == "Data retention");

        await app.Desk.CreateUser(admin, "ada@example.com", "Ada", "agent", Designs.LightForrest);
        var agent = await app.Desk.PersonFromOidc("ada-subject", "ada@example.com", "Ada");
        var agentShell = DeskNavigation.Shell(Modules, agent.Rights, new HashSet<string>());
        Assert.Contains(agentShell, link => link.Href == "/tickets");
        Assert.DoesNotContain(agentShell, link => link.Placement == DeskNavPlacement.Admin);
    }

    [Fact]
    public async Task Installing_faq_shows_knowledge()
    {
        await using var app = await TestDesk.Start("desk");
        var actor = await app.ApiActor();
        var before = DeskNavigation.Shell(Modules, actor.Rights, await app.Desk.InstalledPackageIds());
        Assert.DoesNotContain(before, link => link.Href == "/knowledge");

        await app.Desk.InstallPackage(PackageCatalog.Faq.Id);
        var after = DeskNavigation.Shell(Modules, actor.Rights, await app.Desk.InstalledPackageIds());
        Assert.Contains(after, link => link.Href == "/knowledge" && link.Placement == DeskNavPlacement.Sidebar);
    }

    [Fact]
    public async Task Installing_sla_shows_the_sla_screen()
    {
        await using var app = await TestDesk.Start("desk");
        var actor = await app.ApiActor();
        var before = DeskNavigation.Shell(Modules, actor.Rights, await app.Desk.InstalledPackageIds());
        Assert.DoesNotContain(before, link => link.Href == "/sla");

        await app.Desk.InstallPackage(PackageCatalog.Sla.Id);
        var after = DeskNavigation.Shell(Modules, actor.Rights, await app.Desk.InstalledPackageIds());
        Assert.Contains(after, link => link.Href == "/sla" && link.Placement == DeskNavPlacement.Sidebar);
    }
}
