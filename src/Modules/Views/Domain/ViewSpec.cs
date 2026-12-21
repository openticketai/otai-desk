using OtaiDesk.Domain;
using OtaiDesk.Shared;

namespace OtaiDesk.Modules.Views.Domain;

public static class ViewObjects
{
    public const string Ticket = "ticket";
    public const string Faq = "faq";
    public const string Account = "account";
    public const string ConfigurationItem = "configuration_item";

    public static readonly string[] All = [Ticket, Faq, Account, ConfigurationItem];

    public static void Require(string objectKind)
    {
        if (!All.Contains(objectKind))
        {
            throw new OtaiDeskRejectedException($"Unknown object: {objectKind}");
        }
    }

    public static string Path(string objectKind) => objectKind switch
    {
        Ticket => "/tickets",
        Faq => "/knowledge",
        Account => "/accounts",
        ConfigurationItem => "/cmdb",
        _ => throw new OtaiDeskRejectedException($"Unknown object: {objectKind}"),
    };

    public static string Title(string objectKind) => objectKind switch
    {
        Ticket => "Tickets",
        Faq => "Knowledge",
        Account => "Organization",
        ConfigurationItem => "CMDB",
        _ => throw new OtaiDeskRejectedException($"Unknown object: {objectKind}"),
    };

    public static bool CanRead(Actor actor, string objectKind) => objectKind switch
    {
        Ticket or ConfigurationItem => actor.Rights.Contains(Rights.TicketsRead),
        Faq => actor.Rights.Contains(Rights.FaqRead),
        Account => actor.Rights.Contains(Rights.UsersManage),
        _ => false,
    };

    public static bool CanWrite(Actor actor, string objectKind) => objectKind switch
    {
        Ticket or ConfigurationItem => actor.Rights.Contains(Rights.TicketsWrite),
        Faq => actor.Rights.Contains(Rights.FaqCreate) || actor.Rights.Contains(Rights.FaqEdit),
        Account => actor.Rights.Contains(Rights.UsersManage),
        _ => false,
    };
}

public static class WidgetKinds
{
    public const string Count = "count";
    public const string Table = "table";

    public static void Require(string kind)
    {
        if (kind is not (Count or Table))
        {
            throw new OtaiDeskRejectedException($"Unknown widget: {kind}");
        }
    }
}

public static class DashboardLayouts
{
    public const string Auto = "auto";
    public const string Columns = "columns";

    public static void Require(string layout)
    {
        if (layout is not (Auto or Columns))
        {
            throw new OtaiDeskRejectedException("Choose auto or columns");
        }
    }

    public static void RequireColumns(int columns)
    {
        if (columns is < 2 or > 4)
        {
            throw new OtaiDeskRejectedException("Choose 2, 3, or 4 columns");
        }
    }
}

public sealed record ViewField(string Key, string Label);

public sealed record ViewFilter(string Field, string Operator, string Value);

public sealed record ViewSort(string Field, bool Descending);

public sealed record ViewSpec(IReadOnlyList<string> Columns, IReadOnlyList<ViewFilter> Filters, ViewSort Sort);

public sealed record ViewCell(string Text, string SortKey);

public sealed record ViewRecord(string Id, IReadOnlyDictionary<string, ViewCell> Cells);

public sealed record SavedView(
    Guid Id,
    Guid OrganizationId,
    string ObjectKind,
    string Name,
    Guid OwnerUserId,
    bool IsShared,
    bool IsStarter,
    ViewSpec Spec,
    DateTimeOffset? ArchivedAt);

public sealed record DashboardWidget(Guid Id, Guid ViewId, string Kind, int Position);

public sealed record Dashboard(Guid Id, Guid OrganizationId, Guid UserId, string Layout, int Columns, IReadOnlyList<DashboardWidget> Widgets);

public static class ViewStarters
{
    public static readonly Starter[] All =
    [
        new(ViewObjects.Ticket, "All", Columns("number", "title", "status", "queue", "priority", "updated"), [], new ViewSort("updated", true)),
        new(ViewObjects.Ticket, "Open", Columns("number", "title", "status", "queue", "priority", "updated"), [new ViewFilter("status", "equals", "open")], new ViewSort("updated", true)),
        new(ViewObjects.Ticket, "Mine", Columns("number", "title", "status", "queue", "priority", "updated"), [new ViewFilter("assignee", "equals", "me")], new ViewSort("updated", true)),
        new(ViewObjects.Ticket, "High priority", Columns("number", "title", "status", "queue", "priority", "updated"), [new ViewFilter("priority", "equals", "high")], new ViewSort("updated", true)),
        new(ViewObjects.Faq, "All answers", Columns("question", "answer", "updated"), [], new ViewSort("updated", true)),
        new(ViewObjects.Account, "All organizations", Columns("name", "domain", "created"), [], new ViewSort("name", false)),
        new(ViewObjects.ConfigurationItem, "All items", Columns("number", "name", "class"), [], new ViewSort("name", false)),
        new(ViewObjects.ConfigurationItem, "Computers", Columns("number", "name", "class"), [new ViewFilter("class", "equals", "Computer")], new ViewSort("name", false)),
        new(ViewObjects.ConfigurationItem, "Rooms", Columns("number", "name", "class"), [new ViewFilter("class", "equals", "Room")], new ViewSort("name", false)),
        new(ViewObjects.ConfigurationItem, "Network interfaces", Columns("number", "name", "class"), [new ViewFilter("class", "equals", "Network interface")], new ViewSort("name", false)),
    ];

    public static string DefaultName(string objectKind) => objectKind switch
    {
        ViewObjects.Ticket => "All",
        ViewObjects.Faq => "All answers",
        ViewObjects.Account => "All organizations",
        ViewObjects.ConfigurationItem => "All items",
        _ => throw new OtaiDeskRejectedException($"Unknown object: {objectKind}"),
    };

    public static int Rank(string objectKind, string name)
    {
        for (var index = 0; index < All.Length; index++)
        {
            if (All[index].ObjectKind == objectKind && All[index].Name == name)
            {
                return index;
            }
        }
        return All.Length;
    }

    private static IReadOnlyList<string> Columns(params string[] keys) => keys;
}

public sealed record Starter(string ObjectKind, string Name, IReadOnlyList<string> Columns, IReadOnlyList<ViewFilter> Filters, ViewSort Sort)
{
    public ViewSpec Spec { get; } = new(Columns, Filters, Sort);
}
