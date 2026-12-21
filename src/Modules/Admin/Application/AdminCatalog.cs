namespace OtaiDesk.Modules.Admin.Application;

public sealed record QueueItem(Guid Id, string Name);

public sealed record RoleItem(Guid Id, string Name, bool BuiltIn, IReadOnlyList<Guid> PrivilegeIds);

public sealed record PrivilegeItem(Guid Id, string Name, string Description, bool System);

public sealed record GrantItem(Guid Id, Guid RoleId, string RoleName, Guid QueueId, string QueueName, Guid PrivilegeId, string PrivilegeName);

public sealed record MailAddressItem(Guid Id, string DisplayName, string Email, Guid? QueueId, string? QueueName);

public sealed record MailAccountItem(Guid Id, string Name, string Direction, string Host, int Port, string Username, bool HasSecret, string Auth, bool Connected);

public sealed record NotificationItem(Guid Id, string Name, string EventName, string Audience, string Subject, string Body);

public sealed record TicketSettingItem(Guid Id, string Kind, string Name);

public sealed record AuthProviderItem(Guid Id, string Name, string Kind, string Issuer, string ClientId, bool Enabled, bool BuiltIn);

public sealed record BackupItem(Guid Id, string Name, string Note, DateTimeOffset CreatedAt, DateTimeOffset? RestoreRequestedAt);

public sealed record AdminSnapshot(
    IReadOnlyList<QueueItem> Queues,
    IReadOnlyList<RoleItem> Roles,
    IReadOnlyList<PrivilegeItem> Privileges,
    IReadOnlyList<GrantItem> Grants,
    IReadOnlyList<MailAddressItem> Addresses,
    IReadOnlyList<MailAccountItem> Accounts,
    IReadOnlyList<NotificationItem> Notifications,
    IReadOnlyList<TicketSettingItem> Settings,
    IReadOnlyList<AuthProviderItem> Providers,
    IReadOnlyList<BackupItem> Backups);

public sealed record MailAddressDraft(string DisplayName, string Email, Guid? QueueId);

public sealed record MailAccountDraft(string Name, string Direction, string Host, int Port, string Username, string? Secret);

public sealed record NotificationDraft(string Name, string EventName, string Audience, string Subject, string Body);

public sealed record AuthProviderDraft(string Name, string Kind, string? Issuer, string? ClientId, bool Enabled);

public sealed record BackupAccountItem(string Username, bool HasPassword);

public sealed record BackupSecret(string Username, string PasswordHash);
