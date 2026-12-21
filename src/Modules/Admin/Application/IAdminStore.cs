using OtaiDesk.Domain;

namespace OtaiDesk.Modules.Admin.Application;

public interface IAdminStore
{
    Task<AdminSnapshot> Read(Guid organizationId);

    Task AddQueue(Guid organizationId, QueueItem item);

    Task RenameQueue(Guid organizationId, Guid id, string name);

    Task ArchiveQueue(Guid organizationId, Guid id, DateTimeOffset at);

    Task AddRole(RoleItem item);

    Task UpdateRole(RoleItem item);

    Task ArchiveRole(Guid id, DateTimeOffset at);

    Task AddPrivilege(PrivilegeItem item);

    Task UpdatePrivilege(Guid id, string name, string description);

    Task ArchivePrivilege(Guid id, DateTimeOffset at);

    Task AddGrant(Guid organizationId, GrantItem item);

    Task UpdateGrant(Guid organizationId, GrantItem item);

    Task ArchiveGrant(Guid organizationId, Guid id, DateTimeOffset at);

    Task AddAddress(Guid organizationId, MailAddressItem item);

    Task UpdateAddress(Guid organizationId, MailAddressItem item);

    Task ArchiveAddress(Guid organizationId, Guid id, DateTimeOffset at);

    Task AddAccount(Guid organizationId, MailAccountItem item, string secret);

    Task UpdateAccount(Guid organizationId, MailAccountItem item, string? secret);

    Task ArchiveAccount(Guid organizationId, Guid id, DateTimeOffset at);

    Task AddNotification(Guid organizationId, NotificationItem item);

    Task UpdateNotification(Guid organizationId, NotificationItem item);

    Task ArchiveNotification(Guid organizationId, Guid id, DateTimeOffset at);

    Task AddSetting(Guid organizationId, TicketSettingItem item);

    Task RenameSetting(Guid organizationId, Guid id, string name);

    Task ArchiveSetting(Guid organizationId, Guid id, DateTimeOffset at);

    Task AddProvider(Guid organizationId, AuthProviderItem item);

    Task UpdateProvider(Guid organizationId, AuthProviderItem item);

    Task ArchiveProvider(Guid organizationId, Guid id, DateTimeOffset at);

    Task AddBackup(Guid organizationId, BackupItem item);

    Task UpdateBackup(Guid organizationId, Guid id, string name, string note);

    Task ArchiveBackup(Guid organizationId, Guid id, DateTimeOffset at);

    Task MarkRestored(Guid organizationId, Guid id, DateTimeOffset at);

    Task<PasswordPolicyItem?> ReadPolicy(Guid organizationId);

    Task SavePolicy(Guid organizationId, PasswordPolicyItem item);

    Task<BackupSecret?> ReadBackup(Guid organizationId);

    Task SaveBackup(Guid organizationId, string username, string passwordHash);
}
