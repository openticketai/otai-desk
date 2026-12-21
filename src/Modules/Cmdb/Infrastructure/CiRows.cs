namespace OtaiDesk.Modules.Cmdb.Infrastructure;

public sealed class CiClassRow
{
    public Guid Id { get; set; }
    public Guid OrganizationId { get; set; }
    public required string Name { get; set; }
    public Guid? ParentId { get; set; }
}

public sealed class CiFactRow
{
    public Guid Id { get; set; }
    public Guid OrganizationId { get; set; }
    public Guid ClassId { get; set; }
    public required string Name { get; set; }
    public required string Label { get; set; }
    public required string ValueKind { get; set; }
    public required string GroupName { get; set; }
    public Guid? TargetClassId { get; set; }
}

public sealed class CiCardRow
{
    public Guid Id { get; set; }
    public Guid OrganizationId { get; set; }
    public Guid ClassId { get; set; }
    public required string Title { get; set; }
    public int Span { get; set; }
    public int Position { get; set; }
    public required string FieldsJson { get; set; }
}

public sealed class CiItemRow
{
    public Guid Id { get; set; }
    public Guid OrganizationId { get; set; }
    public Guid ClassId { get; set; }
    public required string Name { get; set; }
    public required string Number { get; set; }
    public DateTimeOffset? ArchivedAt { get; set; }
}

public sealed class CiValueRow
{
    public Guid Id { get; set; }
    public Guid ItemId { get; set; }
    public Guid AttributeId { get; set; }
    public required string Value { get; set; }
}

public sealed class CiTicketRow
{
    public Guid ItemId { get; set; }
    public Guid TicketId { get; set; }
}
