using OtaiDesk.Domain;

namespace OtaiDesk.Shared;

public enum DeskNavPlacement
{
    Sidebar,
    Header,
    Admin,
}

public sealed record DeskNavLink(string Label, string Href, DeskNavPlacement Placement, string? Right, int Order);

public static class DeskNavigation
{
    private static readonly DeskNavLink[] Core =
    [
        new("Dashboard", "/", DeskNavPlacement.Sidebar, Rights.ScreenDashboard, 10),
        new("Users", "/users", DeskNavPlacement.Admin, Rights.ScreenUsers, 10),
        new("Organization", "/accounts", DeskNavPlacement.Admin, Rights.ScreenOrganization, 20),
        new("Attributes", "/attributes", DeskNavPlacement.Admin, Rights.ScreenAttributes, 30),
        new("Packages", "/packages", DeskNavPlacement.Admin, Rights.ScreenPackages, 40),
        new("Wording", "/wording", DeskNavPlacement.Admin, Rights.ScreenWording, 50),
    ];

    public static IReadOnlyList<DeskNavLink> Visible(IEnumerable<IDeskModule> modules, IReadOnlySet<string> rights)
    {
        return Allowed(modules.SelectMany(module => module.Navigation()), rights);
    }

    public static IReadOnlyList<DeskNavLink> Shell(IEnumerable<IDeskModule> modules, IReadOnlySet<string> rights, IReadOnlySet<string> installedPackages)
    {
        return Allowed(Core.Concat(modules.SelectMany(module => module.Navigation())).Concat(PackageLinks(installedPackages)), rights);
    }

    private static IEnumerable<DeskNavLink> PackageLinks(IReadOnlySet<string> installedPackages)
    {
        if (installedPackages.Contains(PackageCatalog.Faq.Id))
        {
            yield return new DeskNavLink("Knowledge", "/knowledge", DeskNavPlacement.Sidebar, Rights.ScreenKnowledge, 30);
        }
        if (installedPackages.Contains(PackageCatalog.Sla.Id))
        {
            yield return new DeskNavLink("SLA", "/sla", DeskNavPlacement.Sidebar, Rights.ScreenSla, 25);
        }
        if (installedPackages.Contains(PackageCatalog.Cmdb.Id))
        {
            yield return new DeskNavLink("CMDB", "/cmdb", DeskNavPlacement.Sidebar, Rights.ScreenCmdb, 35);
        }
    }

    private static IReadOnlyList<DeskNavLink> Allowed(IEnumerable<DeskNavLink> links, IReadOnlySet<string> rights)
    {
        return links
            .Where(link => link.Right is null || rights.Contains(link.Right))
            .OrderBy(link => link.Order)
            .ThenBy(link => link.Label, StringComparer.Ordinal)
            .ToList();
    }

    public static bool IsCurrent(string path, string href)
    {
        var target = href.TrimEnd('/');
        if (target.Length == 0)
        {
            return path == "/";
        }
        return path == target || path.StartsWith(target + "/", StringComparison.Ordinal);
    }
}
