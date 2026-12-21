using OtaiDesk.Domain;
using Xunit;

namespace OtaiDesk.Tests;

public sealed class PackageTests
{
    [Fact]
    public async Task A_fresh_desk_lists_faq_and_cmdb_as_not_installed()
    {
        await using var desk = await TestDesk.Start("desk");

        var packages = await desk.Desk.ListPackages();

        Assert.Equal(["CMDB", "FAQ", "SLA"], packages.Select(package => package.Name).Order().ToArray());
        Assert.All(packages, package => Assert.False(package.Installed));
    }

    [Fact]
    public async Task Uninstall_keeps_faq_rows()
    {
        await using var desk = await TestDesk.Start("desk");
        var actor = await desk.ApiActor();
        await desk.Desk.InstallPackage(PackageCatalog.Faq.Id);
        await desk.Desk.CreateFaq(actor, "How do I reset a password?", "Use the account page.");

        await desk.Desk.UninstallPackage(PackageCatalog.Faq.Id);

        var faq = Assert.Single(await desk.Desk.ListFaqs(actor));
        Assert.Equal("How do I reset a password?", faq.Question);
        var packages = await desk.Desk.ListPackages();
        Assert.False(Assert.Single(packages, package => package.Id == PackageCatalog.Faq.Id).Installed);
    }

    [Fact]
    public async Task An_unknown_package_is_rejected()
    {
        await using var desk = await TestDesk.Start("desk");

        var error = await Assert.ThrowsAsync<OtaiDeskRejectedException>(() => desk.Desk.InstallPackage("skins"));

        Assert.Contains("skins", error.Message);
    }
}
