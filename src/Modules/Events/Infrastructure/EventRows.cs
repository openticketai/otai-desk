namespace OtaiDesk.Modules.Events.Infrastructure;

public sealed class EventSubscriptionRow
{
    public Guid Id { get; set; }
    public Guid OrganizationId { get; set; }
    public required string Url { get; set; }
    public required string EventsJson { get; set; }
    public required byte[] SecretNonce { get; set; }
    public required byte[] SecretCipher { get; set; }
    public DateTimeOffset CreatedAt { get; set; }
    public DateTimeOffset? RevokedAt { get; set; }
}

public sealed class OutboxMessageRow
{
    public Guid Id { get; set; }
    public Guid OrganizationId { get; set; }
    public required string Type { get; set; }
    public required string SubjectKind { get; set; }
    public Guid SubjectId { get; set; }
    public required string Payload { get; set; }
    public DateTimeOffset OccurredAt { get; set; }
    public int Attempts { get; set; }
    public DateTimeOffset? DispatchedAt { get; set; }
}
