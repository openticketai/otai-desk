using OtaiDesk.Domain;
using OtaiDesk.Modules.Tickets.Application;
using OtaiDesk.Modules.Tickets.Domain;
using OtaiDesk.Modules.Views.Domain;
using OtaiDesk.Shared;
using Xunit;

namespace OtaiDesk.Tests;

public sealed class CmdbTests
{
    [Fact]
    public async Task The_package_has_to_be_installed()
    {
        await using var desk = await TestDesk.Start("desk");
        var actor = await desk.ApiActor();
        var before = DeskNavigation.Shell([], actor.Rights, await desk.Desk.InstalledPackageIds());
        Assert.DoesNotContain(before, link => link.Href == "/cmdb");

        var error = await Assert.ThrowsAsync<OtaiDeskRejectedException>(() => desk.Cmdb.EnsureCatalog(actor));

        Assert.Contains("Install", error.Message, StringComparison.Ordinal);
    }

    [Fact]
    public async Task A_computer_inherits_device_and_points_at_a_room()
    {
        await using var desk = await TestDesk.Start("desk");
        var actor = await desk.ApiActor();
        await desk.Desk.InstallPackage(PackageCatalog.Cmdb.Id);
        await desk.Cmdb.EnsureCatalog(actor);
        var shell = DeskNavigation.Shell([], actor.Rights, await desk.Desk.InstalledPackageIds());
        Assert.Contains(shell, link => link.Href == "/cmdb");
        var classes = await desk.Cmdb.Classes(actor);
        var device = classes.Single(row => row.Name == "Device");
        var computer = classes.Single(row => row.Name == "Computer");
        var roomClass = classes.Single(row => row.Name == "Room");
        Assert.Equal(device.Id, computer.ParentId);

        var room = await desk.Cmdb.SaveItem(actor, null, roomClass.Id, "Room 12", "R-12", new Dictionary<string, string> { ["building"] = "School" });
        var item = await desk.Cmdb.SaveItem(actor, null, computer.Id, "Laptop Lehrer-01", "INV-1042", new Dictionary<string, string>
        {
            ["serial"] = "PF3ABC12",
            ["model"] = "ThinkPad L14",
            ["room"] = room.ToString(),
            ["purchased"] = "2024-03-12",
            ["warranty"] = "2027-03-12",
            ["owner"] = "Anna Krüger",
        });
        var open = await desk.Cmdb.Open(actor, item);
        Assert.True(open.ShippedComputer);
        Assert.Equal("ThinkPad L14", open.Text("model"));
        Assert.Equal("Room 12", open.Text("room"));
        Assert.Equal("Anna Krüger", open.Text("owner"));

        var network = classes.Single(row => row.Name == "Network interface");
        var iface = await desk.Cmdb.SaveItem(actor, null, network.Id, "wlan0", "NIC-1", new Dictionary<string, string>
        {
            ["address"] = "10.1.4.20",
            ["mac"] = "3c:22:fb:11:08:a1",
            ["device"] = item.ToString(),
        });
        open = await desk.Cmdb.Open(actor, item);
        Assert.Contains(open.Related, row => row.Id == iface && row.Name == "wlan0");

        var wrong = await Assert.ThrowsAsync<OtaiDeskRejectedException>(() => desk.Cmdb.SaveItem(actor, null, computer.Id, "Bad", "INV-9", new Dictionary<string, string> { ["room"] = item.ToString() }));
        Assert.Contains("Room", wrong.Message, StringComparison.Ordinal);

        var ticket = await desk.Tickets.Create(actor, new NewTicket("No Wi-Fi in room 12", "open", new TicketFields("Network", "high", "incident", "wifi"), new Dictionary<string, string>()));
        await desk.Cmdb.LinkTicket(actor, item, ticket.Ticket.TicketNumber);
        open = await desk.Cmdb.Open(actor, item);
        Assert.Contains(open.Tickets, row => row.Id == ticket.Ticket.Id && row.Title == "No Wi-Fi in room 12");

        var board = await desk.Views.Board(actor, ViewObjects.ConfigurationItem, null);
        Assert.Contains(board.Rows, row => row.Cells.Contains("INV-1042"));
        var computers = board.Tabs.Single(tab => tab.Name == "Computers");
        var filtered = await desk.Views.Board(actor, ViewObjects.ConfigurationItem, computers.Id);
        Assert.Contains(filtered.Rows, row => row.Cells.Contains("INV-1042"));
        Assert.DoesNotContain(filtered.Rows, row => row.Cells.Contains("R-12"));

        await desk.Desk.UninstallPackage(PackageCatalog.Cmdb.Id);
        var hidden = await Assert.ThrowsAsync<OtaiDeskRejectedException>(() => desk.Cmdb.Open(actor, item));
        Assert.Contains("Install", hidden.Message, StringComparison.Ordinal);
        await desk.Desk.InstallPackage(PackageCatalog.Cmdb.Id);
        var again = await desk.Cmdb.Open(actor, item);
        Assert.Equal("INV-1042", again.Number);
    }

    [Fact]
    public async Task A_class_keeps_one_parent_and_its_own_screen()
    {
        await using var desk = await TestDesk.Start("desk");
        var actor = await desk.ApiActor();
        await desk.Desk.InstallPackage(PackageCatalog.Cmdb.Id);
        await desk.Cmdb.EnsureCatalog(actor);
        var classes = await desk.Cmdb.Classes(actor);
        var device = classes.Single(row => row.Name == "Device");
        var computer = classes.Single(row => row.Name == "Computer");
        var phone = await desk.Cmdb.CreateClass(actor, "Phone", computer.Id);
        var loop = await Assert.ThrowsAsync<OtaiDeskRejectedException>(() => desk.Cmdb.SetParent(actor, device.Id, phone));
        Assert.Contains("loops", loop.Message, StringComparison.Ordinal);

        await desk.Cmdb.AddAttribute(actor, phone, "imei", "IMEI", "string", "Handset", null);
        await desk.Cmdb.AddCard(actor, phone, "Handset", 2, [["name", "number"], ["imei"]]);
        var item = await desk.Cmdb.SaveItem(actor, null, phone, "Work phone", "P-1", new Dictionary<string, string> { ["imei"] = "4901" });
        var open = await desk.Cmdb.Open(actor, item);
        Assert.False(open.ShippedComputer);
        Assert.Equal("Handset", Assert.Single(open.Cards).Title);
        Assert.Equal("4901", open.Text("imei"));
        var room = await desk.Cmdb.Open(actor, await desk.Cmdb.SaveItem(actor, null, classes.Single(row => row.Name == "Room").Id, "Room 1", "R-1", new Dictionary<string, string>()));
        Assert.Equal("Place", Assert.Single(room.Cards).Title);
    }
}
