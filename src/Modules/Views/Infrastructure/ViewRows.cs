namespace OtaiDesk.Modules.Views.Infrastructure;

public sealed class SavedViewRow
{
    public Guid Id { get; set; }
    public Guid OrganizationId { get; set; }
    public required string ObjectKind { get; set; }
    public required string Name { get; set; }
    public Guid OwnerUserId { get; set; }
    public bool IsShared { get; set; }
    public bool IsStarter { get; set; }
    public required string ColumnsJson { get; set; }
    public required string FiltersJson { get; set; }
    public required string SortField { get; set; }
    public bool SortDescending { get; set; }
    public DateTimeOffset? ArchivedAt { get; set; }
}

public sealed class DashboardRow
{
    public Guid Id { get; set; }
    public Guid OrganizationId { get; set; }
    public Guid UserId { get; set; }
    public required string Layout { get; set; }
    public int Columns { get; set; }
    public List<DashboardWidgetRow> Widgets { get; set; } = [];
}

public sealed class DashboardWidgetRow
{
    public Guid Id { get; set; }
    public Guid DashboardId { get; set; }
    public Guid ViewId { get; set; }
    public required string Kind { get; set; }
    public int Position { get; set; }
}
