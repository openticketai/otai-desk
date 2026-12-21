using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using OtaiDesk.Data;
using OtaiDesk.Domain;
using OtaiDesk.Modules.Views.Application;
using OtaiDesk.Modules.Views.Domain;

namespace OtaiDesk.Modules.Views.Infrastructure;

public sealed class ViewStore(OtaiDeskDb db) : IViewStore
{
    public async Task<IReadOnlyList<SavedView>> Visible(Guid organizationId, Guid userId)
    {
        var rows = await db.Set<SavedViewRow>()
            .Where(row => row.OrganizationId == organizationId && row.ArchivedAt == null && (row.IsShared || row.OwnerUserId == userId))
            .ToListAsync();
        return rows.Select(Map).ToList();
    }

    public async Task<SavedView?> Find(Guid organizationId, Guid id)
    {
        var row = await db.Set<SavedViewRow>().FirstOrDefaultAsync(item => item.Id == id && item.OrganizationId == organizationId);
        return row is null ? null : Map(row);
    }

    public async Task<IReadOnlyList<StarterKey>> StarterNames(Guid organizationId)
    {
        return await db.Set<SavedViewRow>()
            .Where(row => row.OrganizationId == organizationId && row.IsStarter && row.ArchivedAt == null)
            .Select(row => new StarterKey(row.ObjectKind, row.Name))
            .ToListAsync();
    }

    public async Task<bool> RenameStarter(Guid organizationId, string objectKind, string from, string to)
    {
        var rows = db.Set<SavedViewRow>().Where(row => row.OrganizationId == organizationId && row.IsStarter && row.ArchivedAt == null && row.ObjectKind == objectKind);
        if (await rows.AnyAsync(row => row.Name == to))
        {
            return false;
        }
        var row = await rows.FirstOrDefaultAsync(item => item.Name == from);
        if (row is null)
        {
            return false;
        }
        row.Name = to;
        return true;
    }

    public void Add(SavedView view) => db.Set<SavedViewRow>().Add(ToRow(view));

    public async Task Update(SavedView view)
    {
        var row = await Live(view.OrganizationId, view.Id);
        row.Name = view.Name;
        row.IsShared = view.IsShared;
        row.ColumnsJson = ViewJson.Columns(view.Spec.Columns);
        row.FiltersJson = ViewJson.Filters(view.Spec.Filters);
        row.SortField = view.Spec.Sort.Field;
        row.SortDescending = view.Spec.Sort.Descending;
    }

    public async Task Archive(Guid organizationId, Guid id, DateTimeOffset now)
    {
        var row = await Live(organizationId, id);
        row.ArchivedAt = now;
        var widgets = await db.Set<DashboardWidgetRow>().Where(item => item.ViewId == id).ToListAsync();
        db.RemoveRange(widgets);
    }

    public async Task<Dashboard?> FindDashboard(Guid userId)
    {
        var row = await db.Set<DashboardRow>().Include(item => item.Widgets).FirstOrDefaultAsync(item => item.UserId == userId);
        if (row is null)
        {
            return null;
        }
        var widgets = row.Widgets.OrderBy(item => item.Position).Select(item => new DashboardWidget(item.Id, item.ViewId, item.Kind, item.Position)).ToList();
        return new Dashboard(row.Id, row.OrganizationId, row.UserId, row.Layout, row.Columns, widgets);
    }

    public void AddDashboard(Dashboard dashboard)
    {
        var row = new DashboardRow
        {
            Id = dashboard.Id,
            OrganizationId = dashboard.OrganizationId,
            UserId = dashboard.UserId,
            Layout = dashboard.Layout,
            Columns = dashboard.Columns,
        };
        foreach (var widget in dashboard.Widgets)
        {
            row.Widgets.Add(ToWidget(dashboard.Id, widget));
        }
        db.Set<DashboardRow>().Add(row);
    }

    public async Task AddWidget(Guid userId, DashboardWidget widget)
    {
        var dashboard = await Owned(userId);
        dashboard.Widgets.Add(ToWidget(dashboard.Id, widget));
    }

    public async Task RemoveWidget(Guid userId, Guid widgetId)
    {
        var dashboard = await Owned(userId);
        var widget = dashboard.Widgets.FirstOrDefault(item => item.Id == widgetId) ?? throw new OtaiDeskRejectedException("Widget not found");
        dashboard.Widgets.Remove(widget);
        var ordered = dashboard.Widgets.OrderBy(item => item.Position).ToList();
        for (var index = 0; index < ordered.Count; index++)
        {
            ordered[index].Position = index;
        }
    }

    public async Task MoveWidget(Guid userId, Guid widgetId, int direction)
    {
        var dashboard = await Owned(userId);
        var ordered = dashboard.Widgets.OrderBy(item => item.Position).ToList();
        var index = ordered.FindIndex(item => item.Id == widgetId);
        var target = index + direction;
        if (index < 0)
        {
            throw new OtaiDeskRejectedException("Widget not found");
        }
        if (target < 0 || target >= ordered.Count)
        {
            return;
        }
        var current = ordered[index].Position;
        ordered[index].Position = ordered[target].Position;
        ordered[target].Position = current;
    }

    public async Task SetLayout(Guid userId, string layout, int columns)
    {
        var dashboard = await Owned(userId);
        dashboard.Layout = layout;
        dashboard.Columns = columns;
    }

    public async Task Save() => await db.SaveChangesAsync();

    private async Task<SavedViewRow> Live(Guid organizationId, Guid id)
    {
        return await db.Set<SavedViewRow>().FirstOrDefaultAsync(item => item.Id == id && item.OrganizationId == organizationId && item.ArchivedAt == null)
            ?? throw new OtaiDeskRejectedException("View not found");
    }

    private async Task<DashboardRow> Owned(Guid userId)
    {
        return await db.Set<DashboardRow>().Include(item => item.Widgets).FirstOrDefaultAsync(item => item.UserId == userId)
            ?? throw new OtaiDeskRejectedException("Dashboard not found");
    }

    private static SavedView Map(SavedViewRow row)
    {
        var spec = new ViewSpec(ViewJson.ReadColumns(row.ColumnsJson), ViewJson.ReadFilters(row.FiltersJson), new ViewSort(row.SortField, row.SortDescending));
        return new SavedView(row.Id, row.OrganizationId, row.ObjectKind, row.Name, row.OwnerUserId, row.IsShared, row.IsStarter, spec, row.ArchivedAt);
    }

    private static SavedViewRow ToRow(SavedView view) => new()
    {
        Id = view.Id,
        OrganizationId = view.OrganizationId,
        ObjectKind = view.ObjectKind,
        Name = view.Name,
        OwnerUserId = view.OwnerUserId,
        IsShared = view.IsShared,
        IsStarter = view.IsStarter,
        ColumnsJson = ViewJson.Columns(view.Spec.Columns),
        FiltersJson = ViewJson.Filters(view.Spec.Filters),
        SortField = view.Spec.Sort.Field,
        SortDescending = view.Spec.Sort.Descending,
        ArchivedAt = view.ArchivedAt,
    };

    private static DashboardWidgetRow ToWidget(Guid dashboardId, DashboardWidget widget) => new()
    {
        Id = widget.Id,
        DashboardId = dashboardId,
        ViewId = widget.ViewId,
        Kind = widget.Kind,
        Position = widget.Position,
    };
}

internal static class ViewJson
{
    public static string Columns(IReadOnlyList<string> columns) => JsonSerializer.Serialize(columns);

    public static string Filters(IReadOnlyList<ViewFilter> filters) => JsonSerializer.Serialize(filters);

    public static IReadOnlyList<string> ReadColumns(string json)
    {
        return JsonSerializer.Deserialize<List<string>>(json) ?? throw new OtaiDeskRejectedException("View settings are unreadable");
    }

    public static IReadOnlyList<ViewFilter> ReadFilters(string json)
    {
        return JsonSerializer.Deserialize<List<ViewFilter>>(json) ?? throw new OtaiDeskRejectedException("View settings are unreadable");
    }
}
