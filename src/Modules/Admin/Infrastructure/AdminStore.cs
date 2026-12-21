using Microsoft.EntityFrameworkCore;
using OtaiDesk.Data;
using OtaiDesk.Domain;
using OtaiDesk.Modules.Admin.Application;
using OtaiDesk.Modules.Admin.Domain;

namespace OtaiDesk.Modules.Admin.Infrastructure;

public sealed partial class AdminStore(OtaiDeskDb db) : IAdminStore
{
    public async Task<AdminSnapshot> Read(Guid organizationId)
    {
        var queues = await db.Set<QueueRow>().Where(row => row.OrganizationId == organizationId && row.ArchivedAt == null).OrderBy(row => row.Name).ToListAsync();
        var roles = await db.Roles.Include(row => row.Rights).Where(row => row.ArchivedAt == null).OrderBy(row => row.Name).ToListAsync();
        var privileges = await db.Rights.Where(row => row.ArchivedAt == null).OrderBy(row => row.Name).ToListAsync();
        var grants = await db.Set<QueueGrantRow>().Where(row => row.OrganizationId == organizationId && row.ArchivedAt == null).ToListAsync();
        var addresses = await db.Set<MailAddressRow>().Where(row => row.OrganizationId == organizationId && row.ArchivedAt == null).OrderBy(row => row.Email).ToListAsync();
        var accounts = await db.Set<MailAccountRow>().Where(row => row.OrganizationId == organizationId && row.ArchivedAt == null).OrderBy(row => row.Name).ToListAsync();
        var notifications = await db.Set<NotificationRow>().Where(row => row.OrganizationId == organizationId && row.ArchivedAt == null).OrderBy(row => row.Name).ToListAsync();
        var settings = await db.Set<TicketSettingRow>().Where(row => row.OrganizationId == organizationId && row.ArchivedAt == null).OrderBy(row => row.Name).ToListAsync();
        var providers = await db.Set<AuthProviderRow>().Where(row => row.OrganizationId == organizationId && row.ArchivedAt == null).OrderBy(row => row.Name).ToListAsync();
        var backupRows = await db.Set<BackupRecordRow>().Where(row => row.OrganizationId == organizationId && row.ArchivedAt == null).ToListAsync();
        var backups = backupRows.OrderByDescending(row => row.CreatedAt).ToList();
        return new AdminSnapshot(
            queues.Select(row => new QueueItem(row.Id, row.Name)).ToList(),
            roles.Select(Role).ToList(),
            privileges.Select(row => new PrivilegeItem(row.Id, row.Name, row.Description, BuiltIns.IsPrivilege(row.Name))).ToList(),
            Grants(grants, queues, roles, privileges),
            addresses.Select(row => new MailAddressItem(row.Id, row.DisplayName, row.Email, row.QueueId, queues.FirstOrDefault(queue => queue.Id == row.QueueId)?.Name)).ToList(),
            accounts.Select(row => new MailAccountItem(row.Id, row.Name, row.Direction, row.Host, row.Port, row.Username, row.Secret.Length > 0, row.Auth, row.RefreshCipher.Length > 0)).ToList(),
            notifications.Select(row => new NotificationItem(row.Id, row.Name, row.EventName, row.Audience, row.Subject, row.Body)).ToList(),
            settings.Select(row => new TicketSettingItem(row.Id, row.Kind, row.Name)).ToList(),
            providers.Select(row => new AuthProviderItem(row.Id, row.Name, row.Kind, row.Issuer, row.ClientId, row.Enabled, row.BuiltIn)).ToList(),
            backups.Select(row => new BackupItem(row.Id, row.Name, row.Note, row.CreatedAt, row.RestoreRequestedAt)).ToList());
    }

    public async Task AddQueue(Guid organizationId, QueueItem item)
    {
        db.Set<QueueRow>().Add(new QueueRow { Id = item.Id, OrganizationId = organizationId, Name = item.Name });
        await db.SaveChangesAsync();
    }

    public async Task RenameQueue(Guid organizationId, Guid id, string name)
    {
        var row = await LiveQueue(organizationId, id);
        row.Name = name;
        await db.SaveChangesAsync();
    }

    public async Task ArchiveQueue(Guid organizationId, Guid id, DateTimeOffset at)
    {
        var row = await LiveQueue(organizationId, id);
        row.ArchivedAt = at;
        await db.SaveChangesAsync();
    }

    public async Task AddRole(RoleItem item)
    {
        var role = new RoleRow { Id = item.Id, Name = item.Name };
        role.Rights.AddRange(await Rights(item.PrivilegeIds));
        db.Roles.Add(role);
        await db.SaveChangesAsync();
    }

    public async Task UpdateRole(RoleItem item)
    {
        var role = await db.Roles.Include(row => row.Rights).FirstOrDefaultAsync(row => row.Id == item.Id && row.ArchivedAt == null) ?? throw new OtaiDeskRejectedException("Role not found");
        role.Name = item.Name;
        role.Rights.Clear();
        role.Rights.AddRange(await Rights(item.PrivilegeIds));
        await db.SaveChangesAsync();
    }

    public async Task ArchiveRole(Guid id, DateTimeOffset at)
    {
        var role = await db.Roles.FirstOrDefaultAsync(row => row.Id == id && row.ArchivedAt == null) ?? throw new OtaiDeskRejectedException("Role not found");
        role.ArchivedAt = at;
        await db.SaveChangesAsync();
    }

    public async Task AddPrivilege(PrivilegeItem item)
    {
        db.Rights.Add(new RightRow { Id = item.Id, Name = item.Name, Description = item.Description });
        await db.SaveChangesAsync();
    }

    public async Task UpdatePrivilege(Guid id, string name, string description)
    {
        var row = await db.Rights.FirstOrDefaultAsync(item => item.Id == id && item.ArchivedAt == null) ?? throw new OtaiDeskRejectedException("Privilege not found");
        row.Name = name;
        row.Description = description;
        await db.SaveChangesAsync();
    }

    public async Task ArchivePrivilege(Guid id, DateTimeOffset at)
    {
        var row = await db.Rights.FirstOrDefaultAsync(item => item.Id == id && item.ArchivedAt == null) ?? throw new OtaiDeskRejectedException("Privilege not found");
        row.ArchivedAt = at;
        await db.SaveChangesAsync();
    }

    public async Task AddGrant(Guid organizationId, GrantItem item)
    {
        db.Set<QueueGrantRow>().Add(new QueueGrantRow
        {
            Id = item.Id,
            OrganizationId = organizationId,
            RoleId = item.RoleId,
            QueueId = item.QueueId,
            RightId = item.PrivilegeId,
        });
        await db.SaveChangesAsync();
    }

    public async Task UpdateGrant(Guid organizationId, GrantItem item)
    {
        var row = await LiveGrant(organizationId, item.Id);
        row.RoleId = item.RoleId;
        row.QueueId = item.QueueId;
        row.RightId = item.PrivilegeId;
        await db.SaveChangesAsync();
    }

    public async Task ArchiveGrant(Guid organizationId, Guid id, DateTimeOffset at)
    {
        var row = await LiveGrant(organizationId, id);
        row.ArchivedAt = at;
        await db.SaveChangesAsync();
    }

    private async Task<QueueRow> LiveQueue(Guid organizationId, Guid id)
    {
        return await db.Set<QueueRow>().FirstOrDefaultAsync(row => row.Id == id && row.OrganizationId == organizationId && row.ArchivedAt == null) ?? throw new OtaiDeskRejectedException("Queue not found");
    }

    private async Task<QueueGrantRow> LiveGrant(Guid organizationId, Guid id)
    {
        return await db.Set<QueueGrantRow>().FirstOrDefaultAsync(row => row.Id == id && row.OrganizationId == organizationId && row.ArchivedAt == null) ?? throw new OtaiDeskRejectedException("Grant not found");
    }

    private async Task<List<RightRow>> Rights(IReadOnlyList<Guid> ids)
    {
        var rights = await db.Rights.Where(row => ids.Contains(row.Id) && row.ArchivedAt == null).ToListAsync();
        if (rights.Count != ids.Distinct().Count())
        {
            throw new OtaiDeskRejectedException("Privilege not found");
        }
        return rights;
    }

    private static RoleItem Role(RoleRow row)
    {
        var ids = row.Rights.Where(right => right.ArchivedAt == null).Select(right => right.Id).ToArray();
        return new RoleItem(row.Id, row.Name, BuiltIns.IsRole(row.Name), ids);
    }

    private static List<GrantItem> Grants(List<QueueGrantRow> grants, List<QueueRow> queues, List<RoleRow> roles, List<RightRow> privileges)
    {
        var items = new List<GrantItem>();
        foreach (var grant in grants)
        {
            var queue = queues.FirstOrDefault(row => row.Id == grant.QueueId);
            var role = roles.FirstOrDefault(row => row.Id == grant.RoleId);
            var privilege = privileges.FirstOrDefault(row => row.Id == grant.RightId);
            if (queue is null || role is null || privilege is null)
            {
                continue;
            }
            items.Add(new GrantItem(grant.Id, role.Id, role.Name, queue.Id, queue.Name, privilege.Id, privilege.Name));
        }
        return items;
    }
}
