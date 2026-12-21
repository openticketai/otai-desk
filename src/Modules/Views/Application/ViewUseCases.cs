using OtaiDesk.Data;
using OtaiDesk.Domain;
using OtaiDesk.Modules.Cmdb.Contracts;
using OtaiDesk.Modules.Tickets.Contracts;
using OtaiDesk.Modules.Views.Domain;
using OtaiDesk.Services;
using OtaiDesk.Shared;

namespace OtaiDesk.Modules.Views.Application;

public sealed class ViewUseCases(IViewStore store, ITicketCatalog catalog, ICmdbCatalog items, DeskService desk, TimeProvider clock, DeskDbGate gate)
{
    private const int TablePreview = 8;

    public async Task EnsureStarters(Guid organizationId, Guid ownerId)
    {
        await using var hold = await gate.EnterAsync();
        var renamed = await store.RenameStarter(organizationId, ViewObjects.Account, "All accounts", ViewStarters.DefaultName(ViewObjects.Account));
        var existing = await store.StarterNames(organizationId);
        var added = false;
        foreach (var starter in ViewStarters.All)
        {
            if (existing.Any(key => key.ObjectKind == starter.ObjectKind && key.Name == starter.Name))
            {
                continue;
            }
            store.Add(new SavedView(Guid.NewGuid(), organizationId, starter.ObjectKind, starter.Name, ownerId, true, true, starter.Spec, null));
            added = true;
        }
        if (added || renamed)
        {
            await store.Save();
        }
    }

    public async Task<BoardRead> Board(Actor actor, string objectKind, Guid? viewId)
    {
        await using var hold = await gate.EnterAsync();
        ViewObjects.Require(objectKind);
        if (!ViewObjects.CanRead(actor, objectKind))
        {
            throw new OtaiDeskRejectedException("You cannot open this view");
        }
        await EnsureStarters(actor.OrganizationId, DeskService.ApiActorId);
        var views = (await store.Visible(actor.OrganizationId, actor.Id)).Where(view => view.ObjectKind == objectKind).ToList();
        if (views.Count == 0)
        {
            throw new OtaiDeskRejectedException("View not found");
        }
        var ordered = views
            .OrderBy(view => view.IsStarter ? ViewStarters.Rank(view.ObjectKind, view.Name) : ViewStarters.All.Length)
            .ThenBy(view => view.Name, StringComparer.Ordinal)
            .ToList();
        var active = viewId is Guid requested
            ? ordered.FirstOrDefault(view => view.Id == requested) ?? throw new OtaiDeskRejectedException("View not found")
            : ordered.FirstOrDefault(view => view.IsStarter && view.Name == ViewStarters.DefaultName(objectKind)) ?? ordered[0];
        var fields = await Fields(actor, objectKind);
        var spec = Sanitize(active.Spec, Allowed(fields));
        var rows = await Rows(actor, objectKind, spec, fields);
        return new BoardRead(
            objectKind,
            ViewObjects.Path(objectKind),
            ViewObjects.Title(objectKind),
            ViewObjects.CanWrite(actor, objectKind),
            CanEdit(actor, active),
            CanEdit(actor, active) && !active.IsStarter,
            active.IsShared,
            active.Id,
            spec,
            ordered.Select(view => new ViewTab(view.Id, view.Name, view.Id == active.Id)).ToList(),
            fields,
            ordered.Where(view => view.IsStarter).Select(view => new ViewTemplate(view.Id, view.Name)).ToList(),
            rows);
    }

    public async Task<DashboardRead> Dashboard(Actor actor)
    {
        await using var hold = await gate.EnterAsync();
        await EnsureStarters(actor.OrganizationId, DeskService.ApiActorId);
        var dashboard = await store.FindDashboard(actor.Id);
        if (dashboard is null)
        {
            dashboard = await StarterDashboard(actor);
            store.AddDashboard(dashboard);
            await store.Save();
        }
        return await Present(actor, dashboard);
    }

    public async Task<Guid> Create(Actor actor, string objectKind, string name, bool shared, Guid templateId)
    {
        await using var hold = await gate.EnterAsync();
        ViewObjects.Require(objectKind);
        if (!ViewObjects.CanRead(actor, objectKind))
        {
            throw new OtaiDeskRejectedException("You cannot open this view");
        }
        var template = await RequireVisible(actor, templateId);
        if (!template.IsStarter || template.ObjectKind != objectKind)
        {
            throw new OtaiDeskRejectedException("Pick a template");
        }
        var view = new SavedView(Guid.NewGuid(), actor.OrganizationId, objectKind, Required(name, "name"), actor.Id, shared, false, template.Spec, null);
        store.Add(view);
        await store.Save();
        return view.Id;
    }

    public async Task Update(Actor actor, Guid id, string name, bool shared, IReadOnlyList<string> shown, IReadOnlyList<ViewFilter> filters, ViewSort sort)
    {
        await using var hold = await gate.EnterAsync();
        var view = await Editable(actor, id);
        var allowed = Allowed(await Fields(actor, view.ObjectKind));
        var columns = view.Spec.Columns.Where(shown.Contains).ToList();
        foreach (var key in shown)
        {
            if (!columns.Contains(key))
            {
                columns.Add(key);
            }
        }
        var spec = new ViewSpec(columns, filters, sort);
        ViewEngine.Check(spec, allowed);
        await store.Update(view with { Name = Required(name, "name"), IsShared = shared, Spec = spec });
        await store.Save();
    }

    public async Task Shift(Actor actor, Guid id, string column, int direction)
    {
        await using var hold = await gate.EnterAsync();
        if (direction is not (-1 or 1))
        {
            throw new OtaiDeskRejectedException("Move a column up or down");
        }
        var view = await Editable(actor, id);
        var columns = view.Spec.Columns.ToList();
        var index = columns.IndexOf(column);
        var target = index + direction;
        if (index < 0)
        {
            throw new OtaiDeskRejectedException($"Unknown field: {column}");
        }
        if (target < 0 || target >= columns.Count)
        {
            return;
        }
        (columns[index], columns[target]) = (columns[target], columns[index]);
        await store.Update(view with { Spec = view.Spec with { Columns = columns } });
        await store.Save();
    }

    public async Task ArchiveView(Actor actor, Guid id)
    {
        await using var hold = await gate.EnterAsync();
        var view = await Editable(actor, id);
        if (view.IsStarter)
        {
            throw new OtaiDeskRejectedException("A starter view stays");
        }
        await store.Archive(actor.OrganizationId, id, clock.GetUtcNow());
        await store.Save();
    }

    public async Task AddWidget(Actor actor, Guid viewId, string kind)
    {
        await using var hold = await gate.EnterAsync();
        WidgetKinds.Require(kind);
        var view = await RequireVisible(actor, viewId);
        var dashboard = await store.FindDashboard(actor.Id) ?? throw new OtaiDeskRejectedException("Dashboard not found");
        var position = dashboard.Widgets.Count == 0 ? 0 : dashboard.Widgets.Max(item => item.Position) + 1;
        await store.AddWidget(actor.Id, new DashboardWidget(Guid.NewGuid(), view.Id, kind, position));
        await store.Save();
    }

    public async Task MoveWidget(Actor actor, Guid widgetId, int direction)
    {
        await using var hold = await gate.EnterAsync();
        if (direction is not (-1 or 1))
        {
            throw new OtaiDeskRejectedException("Move a widget up or down");
        }
        await store.MoveWidget(actor.Id, widgetId, direction);
        await store.Save();
    }

    public async Task RemoveWidget(Actor actor, Guid widgetId)
    {
        await using var hold = await gate.EnterAsync();
        await store.RemoveWidget(actor.Id, widgetId);
        await store.Save();
    }

    public async Task SetLayout(Actor actor, string layout, int columns)
    {
        await using var hold = await gate.EnterAsync();
        DashboardLayouts.Require(layout);
        DashboardLayouts.RequireColumns(columns);
        _ = await store.FindDashboard(actor.Id) ?? throw new OtaiDeskRejectedException("Dashboard not found");
        await store.SetLayout(actor.Id, layout, columns);
        await store.Save();
    }

    private async Task<Dashboard> StarterDashboard(Actor actor)
    {
        var visible = await store.Visible(actor.OrganizationId, actor.Id);
        var open = visible.Single(view => view.IsStarter && view.ObjectKind == ViewObjects.Ticket && view.Name == "Open");
        var mine = visible.Single(view => view.IsStarter && view.ObjectKind == ViewObjects.Ticket && view.Name == "Mine");
        return new Dashboard(Guid.NewGuid(), actor.OrganizationId, actor.Id, DashboardLayouts.Auto, 2,
        [
            new DashboardWidget(Guid.NewGuid(), open.Id, WidgetKinds.Count, 0),
            new DashboardWidget(Guid.NewGuid(), mine.Id, WidgetKinds.Count, 1),
            new DashboardWidget(Guid.NewGuid(), open.Id, WidgetKinds.Table, 2),
        ]);
    }

    private async Task<DashboardRead> Present(Actor actor, Dashboard dashboard)
    {
        var visible = await store.Visible(actor.OrganizationId, actor.Id);
        var byId = visible.ToDictionary(view => view.Id);
        var widgets = new List<WidgetRead>();
        foreach (var widget in dashboard.Widgets.OrderBy(item => item.Position))
        {
            widgets.Add(await Widget(actor, widget, byId));
        }
        var choices = visible
            .Where(view => ViewObjects.CanRead(actor, view.ObjectKind))
            .OrderBy(view => ViewObjects.Title(view.ObjectKind), StringComparer.Ordinal)
            .ThenBy(view => view.Name, StringComparer.Ordinal)
            .Select(view => new WidgetChoice(view.Id, ViewObjects.Title(view.ObjectKind), view.Name))
            .ToList();
        var widths = widgets.Select(widget => MagicLayout.Width(widget.Kind, widget.Columns.Count, widget.Rows.Count)).ToList();
        return new DashboardRead(dashboard.Layout, dashboard.Columns, widgets, MagicLayout.Pack(widths), choices);
    }

    private async Task<WidgetRead> Widget(Actor actor, DashboardWidget widget, IReadOnlyDictionary<Guid, SavedView> byId)
    {
        if (!byId.TryGetValue(widget.ViewId, out var view))
        {
            return new WidgetRead(widget.Id, widget.Kind, "Missing view", "", false, null, [], []);
        }
        if (!ViewObjects.CanRead(actor, view.ObjectKind))
        {
            return new WidgetRead(widget.Id, widget.Kind, view.Name, view.ObjectKind, false, null, [], []);
        }
        var fields = await Fields(actor, view.ObjectKind);
        var spec = Sanitize(view.Spec, Allowed(fields));
        var columns = ColumnsOf(spec, fields);
        if (widget.Kind == WidgetKinds.Count)
        {
            return new WidgetRead(widget.Id, widget.Kind, view.Name, view.ObjectKind, true, await Count(actor, view.ObjectKind, spec), [], []);
        }
        var rows = await Rows(actor, view.ObjectKind, spec, fields);
        return new WidgetRead(widget.Id, widget.Kind, view.Name, view.ObjectKind, true, null, columns, rows.Take(TablePreview).ToList());
    }

    private async Task<IReadOnlyList<BoardRow>> Rows(Actor actor, string objectKind, ViewSpec spec, IReadOnlyList<ViewField> fields)
    {
        var records = objectKind == ViewObjects.Ticket
            ? (await catalog.Search(actor, Query(spec))).Select(TicketRecord).ToList()
            : await HostRecords(actor, objectKind);
        var columns = ColumnsOf(spec, fields);
        return ViewEngine.Apply(spec, records, actor.Id).Select(record => new BoardRow(
            record.Id,
            columns.Select(column => Text(record, column.Key)).ToList(),
            record.Cells.ToDictionary(pair => pair.Key, pair => pair.Value.Text))).ToList();
    }

    private async Task<int> Count(Actor actor, string objectKind, ViewSpec spec)
    {
        if (objectKind == ViewObjects.Ticket)
        {
            return await catalog.Count(actor, Query(spec));
        }
        return ViewEngine.Apply(spec, await HostRecords(actor, objectKind), actor.Id).Count;
    }

    private async Task<IReadOnlyList<ViewRecord>> HostRecords(Actor actor, string objectKind)
    {
        if (objectKind == ViewObjects.Faq)
        {
            return (await desk.ListFaqs(actor)).Select(FaqRecord).ToList();
        }
        if (objectKind == ViewObjects.Account)
        {
            return (await desk.ListAccounts(actor)).Select(AccountRecord).ToList();
        }
        if (objectKind == ViewObjects.ConfigurationItem)
        {
            return (await items.List(actor)).Select(CmdbRecord).ToList();
        }
        throw new OtaiDeskRejectedException($"Unknown object: {objectKind}");
    }

    private async Task<IReadOnlyList<ViewField>> Fields(Actor actor, string objectKind)
    {
        if (objectKind == ViewObjects.Ticket)
        {
            return (await catalog.Columns(actor)).Select(column => new ViewField(column.Key, column.Label)).ToList();
        }
        return ViewFields.For(objectKind);
    }

    private async Task<SavedView> Editable(Actor actor, Guid id)
    {
        var view = await RequireVisible(actor, id);
        if (!CanEdit(actor, view))
        {
            throw new OtaiDeskRejectedException("You cannot change this view");
        }
        return view;
    }

    private async Task<SavedView> RequireVisible(Actor actor, Guid id)
    {
        await EnsureStarters(actor.OrganizationId, DeskService.ApiActorId);
        var view = await store.Find(actor.OrganizationId, id) ?? throw new OtaiDeskRejectedException("View not found");
        if (view.ArchivedAt is not null || (!view.IsShared && view.OwnerUserId != actor.Id) || !ViewObjects.CanRead(actor, view.ObjectKind))
        {
            throw new OtaiDeskRejectedException("View not found");
        }
        return view;
    }

    private static ViewSpec Sanitize(ViewSpec spec, IReadOnlySet<string> allowed)
    {
        var columns = spec.Columns.Where(allowed.Contains).Distinct().ToList();
        if (columns.Count == 0)
        {
            columns = allowed.Take(1).ToList();
        }
        var filters = spec.Filters.Where(filter => allowed.Contains(filter.Field) && filter.Operator is "equals" or "contains" && filter.Value.Trim().Length > 0).ToList();
        var sortField = allowed.Contains(spec.Sort.Field) ? spec.Sort.Field : columns[0];
        return new ViewSpec(columns, filters, new ViewSort(sortField, spec.Sort.Descending));
    }

    private static IReadOnlyList<ViewField> ColumnsOf(ViewSpec spec, IReadOnlyList<ViewField> fields)
    {
        return spec.Columns.Where(key => fields.Any(field => field.Key == key)).Select(key => fields.First(field => field.Key == key)).ToList();
    }

    private static HashSet<string> Allowed(IReadOnlyList<ViewField> fields) => fields.Select(field => field.Key).ToHashSet(StringComparer.Ordinal);

    private static TicketQuery Query(ViewSpec spec)
    {
        return new TicketQuery(spec.Filters.Select(filter => new TicketClause(filter.Field, filter.Operator, filter.Value)).ToList());
    }

    private static bool CanEdit(Actor actor, SavedView view) => view.OwnerUserId == actor.Id || actor.Rights.Contains(Rights.UsersManage);

    private static string Required(string raw, string field)
    {
        var value = raw.Trim();
        if (value.Length == 0)
        {
            throw new OtaiDeskRejectedException($"{field} is required");
        }
        return value;
    }

    private static string Text(ViewRecord record, string key) => record.Cells.TryGetValue(key, out var cell) ? cell.Text : "";

    private static ViewRecord TicketRecord(TicketHit hit)
    {
        var cells = new Dictionary<string, ViewCell>(StringComparer.Ordinal)
        {
            ["number"] = Cell(hit.Number),
            ["title"] = Cell(hit.Title),
            ["status"] = Cell(hit.Status),
            ["queue"] = Cell(hit.Queue),
            ["priority"] = Cell(hit.Priority),
            ["type"] = Cell(hit.Type),
            ["service"] = Cell(hit.Service),
            ["updated"] = new(TicketText.Instant(hit.UpdatedAt), TicketText.InstantSort(hit.UpdatedAt)),
            ["requester"] = new(hit.RequesterName ?? "", hit.RequesterId?.ToString() ?? ""),
            ["assignee"] = new(hit.AssigneeName ?? "", hit.AssigneeId?.ToString() ?? ""),
        };
        foreach (var (name, value) in hit.Attributes)
        {
            if (!cells.ContainsKey(name))
            {
                cells[name] = Cell(value);
            }
        }
        return new ViewRecord(hit.Id.ToString(), cells);
    }

    private static ViewRecord FaqRecord(ListedFaq faq)
    {
        return new ViewRecord(faq.Id.ToString(), new Dictionary<string, ViewCell>(StringComparer.Ordinal)
        {
            ["question"] = Cell(faq.Question),
            ["answer"] = Cell(faq.Answer),
            ["updated"] = new(TicketText.Instant(faq.UpdatedAt), TicketText.InstantSort(faq.UpdatedAt)),
        });
    }

    private static ViewRecord CmdbRecord(CmdbHit item)
    {
        return new ViewRecord(item.Id.ToString(), new Dictionary<string, ViewCell>(StringComparer.Ordinal)
        {
            ["number"] = Cell(item.Number),
            ["name"] = Cell(item.Name),
            ["class"] = Cell(item.ClassName),
        });
    }

    private static ViewRecord AccountRecord(ListedAccount account)
    {
        return new ViewRecord(account.Id.ToString(), new Dictionary<string, ViewCell>(StringComparer.Ordinal)
        {
            ["name"] = Cell(account.Name),
            ["domain"] = Cell(account.Domain),
            ["created"] = new(TicketText.Instant(account.CreatedAt), TicketText.InstantSort(account.CreatedAt)),
        });
    }

    private static ViewCell Cell(string? text)
    {
        var value = text ?? "";
        return new ViewCell(value, value);
    }
}
