using OtaiDesk.Modules.Views.Domain;

namespace OtaiDesk.Modules.Views.Application;

public sealed record StarterKey(string ObjectKind, string Name);

public interface IViewStore
{
    Task<IReadOnlyList<SavedView>> Visible(Guid organizationId, Guid userId);

    Task<SavedView?> Find(Guid organizationId, Guid id);

    Task<IReadOnlyList<StarterKey>> StarterNames(Guid organizationId);

    Task<bool> RenameStarter(Guid organizationId, string objectKind, string from, string to);

    void Add(SavedView view);

    Task Update(SavedView view);

    Task Archive(Guid organizationId, Guid id, DateTimeOffset now);

    Task<Dashboard?> FindDashboard(Guid userId);

    void AddDashboard(Dashboard dashboard);

    Task AddWidget(Guid userId, DashboardWidget widget);

    Task RemoveWidget(Guid userId, Guid widgetId);

    Task MoveWidget(Guid userId, Guid widgetId, int direction);

    Task SetLayout(Guid userId, string layout, int columns);

    Task Save();
}

public sealed record ViewTab(Guid Id, string Name, bool Active);

public sealed record ViewTemplate(Guid Id, string Name);

public sealed record BoardRow(string Id, IReadOnlyList<string> Cells, IReadOnlyDictionary<string, string> Fields);

public sealed record BoardRead(
    string ObjectKind,
    string Path,
    string Title,
    bool CanWrite,
    bool CanEdit,
    bool CanArchive,
    bool ActiveShared,
    Guid ActiveViewId,
    ViewSpec Spec,
    IReadOnlyList<ViewTab> Tabs,
    IReadOnlyList<ViewField> Fields,
    IReadOnlyList<ViewTemplate> Templates,
    IReadOnlyList<BoardRow> Rows);

public sealed record WidgetChoice(Guid Id, string ObjectTitle, string ViewName);

public sealed record WidgetRead(
    Guid Id,
    string Kind,
    string Title,
    string ObjectKind,
    bool Allowed,
    int? Count,
    IReadOnlyList<ViewField> Columns,
    IReadOnlyList<BoardRow> Rows);

public sealed record DashboardRead(
    string Layout,
    int Columns,
    IReadOnlyList<WidgetRead> Widgets,
    IReadOnlyList<DashboardShelf> Shelves,
    IReadOnlyList<WidgetChoice> Choices);
