namespace OtaiDesk.Modules.Admin.Infrastructure;

public sealed class QueueRow
{
    public Guid Id { get; set; }
    public Guid OrganizationId { get; set; }
    public required string Name { get; set; }
    public DateTimeOffset? ArchivedAt { get; set; }
}

public sealed class QueueGrantRow
{
    public Guid Id { get; set; }
    public Guid OrganizationId { get; set; }
    public Guid RoleId { get; set; }
    public Guid QueueId { get; set; }
    public Guid RightId { get; set; }
    public DateTimeOffset? ArchivedAt { get; set; }
}

public sealed class MailAddressRow
{
    public Guid Id { get; set; }
    public Guid OrganizationId { get; set; }
    public required string DisplayName { get; set; }
    public required string Email { get; set; }
    public Guid? QueueId { get; set; }
    public DateTimeOffset? ArchivedAt { get; set; }
}

public sealed class MailAccountRow
{
    public Guid Id { get; set; }
    public Guid OrganizationId { get; set; }
    public required string Name { get; set; }
    public required string Direction { get; set; }
    public required string Host { get; set; }
    public int Port { get; set; }
    public required string Username { get; set; }
    public required string Secret { get; set; }
    public required string Auth { get; set; }
    public required byte[] RefreshNonce { get; set; }
    public required byte[] RefreshCipher { get; set; }
    public DateTimeOffset? ArchivedAt { get; set; }
}

public sealed class MicrosoftMailAppRow
{
    public Guid OrganizationId { get; set; }
    public required string TenantId { get; set; }
    public required string ClientId { get; set; }
    public required byte[] SecretNonce { get; set; }
    public required byte[] SecretCipher { get; set; }
}

public sealed class MailOAuthStateRow
{
    public required string State { get; set; }
    public Guid OrganizationId { get; set; }
    public required string Name { get; set; }
    public required string Direction { get; set; }
    public required string CodeVerifier { get; set; }
    public required string RedirectUri { get; set; }
    public DateTimeOffset ExpiresAt { get; set; }
}

public sealed class NotificationRow
{
    public Guid Id { get; set; }
    public Guid OrganizationId { get; set; }
    public required string Name { get; set; }
    public required string EventName { get; set; }
    public required string Audience { get; set; }
    public required string Subject { get; set; }
    public required string Body { get; set; }
    public DateTimeOffset? ArchivedAt { get; set; }
}

public sealed class TicketSettingRow
{
    public Guid Id { get; set; }
    public Guid OrganizationId { get; set; }
    public required string Kind { get; set; }
    public required string Name { get; set; }
    public DateTimeOffset? ArchivedAt { get; set; }
}

public sealed class AuthProviderRow
{
    public Guid Id { get; set; }
    public Guid OrganizationId { get; set; }
    public required string Name { get; set; }
    public required string Kind { get; set; }
    public required string Issuer { get; set; }
    public required string ClientId { get; set; }
    public bool Enabled { get; set; }
    public bool BuiltIn { get; set; }
    public DateTimeOffset? ArchivedAt { get; set; }
}

public sealed class PasswordPolicyRow
{
    public Guid OrganizationId { get; set; }
    public int MinLength { get; set; }
    public bool Upper { get; set; }
    public bool Lower { get; set; }
    public bool Digit { get; set; }
    public bool Symbol { get; set; }
}

public sealed class BackupAccountRow
{
    public Guid OrganizationId { get; set; }
    public required string Username { get; set; }
    public required string PasswordHash { get; set; }
}

public sealed class BackupRecordRow
{
    public Guid Id { get; set; }
    public Guid OrganizationId { get; set; }
    public required string Name { get; set; }
    public required string Note { get; set; }
    public DateTimeOffset CreatedAt { get; set; }
    public DateTimeOffset? RestoreRequestedAt { get; set; }
    public DateTimeOffset? ArchivedAt { get; set; }
}

public sealed class OperationSettingsRow
{
    public Guid OrganizationId { get; set; }
    public int BackupIntervalSeconds { get; set; }
    public int RetentionDays { get; set; }
}
