namespace OtaiDesk.Modules.Cmdb.Domain;

public sealed record CiClass(Guid Id, Guid OrganizationId, string Name, Guid? ParentId);

public sealed record CiFact(Guid Id, Guid OrganizationId, Guid ClassId, string Name, string Label, string ValueKind, string GroupName, Guid? TargetClassId);

public sealed record CiCard(Guid Id, Guid OrganizationId, Guid ClassId, string Title, int Span, int Position, IReadOnlyList<IReadOnlyList<string>> Fields);

public sealed record CiItem(Guid Id, Guid OrganizationId, Guid ClassId, string Name, string Number, DateTimeOffset? ArchivedAt);

public sealed record CiValue(Guid Id, Guid ItemId, Guid AttributeId, string Value);
