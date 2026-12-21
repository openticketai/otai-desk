using Microsoft.EntityFrameworkCore;
using OtaiDesk.Data;
using OtaiDesk.Domain;
using OtaiDesk.Modules.Admin.Application;

namespace OtaiDesk.Modules.Admin.Infrastructure;

public sealed partial class AdminStore
{
    public async Task AddAddress(Guid organizationId, MailAddressItem item)
    {
        db.Set<MailAddressRow>().Add(new MailAddressRow
        {
            Id = item.Id,
            OrganizationId = organizationId,
            DisplayName = item.DisplayName,
            Email = item.Email,
            QueueId = item.QueueId,
        });
        await db.SaveChangesAsync();
    }

    public async Task UpdateAddress(Guid organizationId, MailAddressItem item)
    {
        var row = await LiveAddress(organizationId, item.Id);
        row.DisplayName = item.DisplayName;
        row.Email = item.Email;
        row.QueueId = item.QueueId;
        await db.SaveChangesAsync();
    }

    public async Task ArchiveAddress(Guid organizationId, Guid id, DateTimeOffset at)
    {
        var row = await LiveAddress(organizationId, id);
        row.ArchivedAt = at;
        await db.SaveChangesAsync();
    }

    public async Task AddAccount(Guid organizationId, MailAccountItem item, string secret)
    {
        db.Set<MailAccountRow>().Add(new MailAccountRow
        {
            Id = item.Id,
            OrganizationId = organizationId,
            Name = item.Name,
            Direction = item.Direction,
            Host = item.Host,
            Port = item.Port,
            Username = item.Username,
            Secret = secret,
            Auth = item.Auth,
            RefreshNonce = [],
            RefreshCipher = [],
        });
        await db.SaveChangesAsync();
    }

    public async Task UpdateAccount(Guid organizationId, MailAccountItem item, string? secret)
    {
        var row = await LiveAccount(organizationId, item.Id);
        row.Name = item.Name;
        row.Direction = item.Direction;
        row.Host = item.Host;
        row.Port = item.Port;
        row.Username = item.Username;
        if (secret is not null)
        {
            row.Secret = secret;
        }
        await db.SaveChangesAsync();
    }

    public async Task ArchiveAccount(Guid organizationId, Guid id, DateTimeOffset at)
    {
        var row = await LiveAccount(organizationId, id);
        row.ArchivedAt = at;
        await db.SaveChangesAsync();
    }

    public async Task AddNotification(Guid organizationId, NotificationItem item)
    {
        db.Set<NotificationRow>().Add(new NotificationRow
        {
            Id = item.Id,
            OrganizationId = organizationId,
            Name = item.Name,
            EventName = item.EventName,
            Audience = item.Audience,
            Subject = item.Subject,
            Body = item.Body,
        });
        await db.SaveChangesAsync();
    }

    public async Task UpdateNotification(Guid organizationId, NotificationItem item)
    {
        var row = await LiveNotification(organizationId, item.Id);
        row.Name = item.Name;
        row.EventName = item.EventName;
        row.Audience = item.Audience;
        row.Subject = item.Subject;
        row.Body = item.Body;
        await db.SaveChangesAsync();
    }

    public async Task ArchiveNotification(Guid organizationId, Guid id, DateTimeOffset at)
    {
        var row = await LiveNotification(organizationId, id);
        row.ArchivedAt = at;
        await db.SaveChangesAsync();
    }

    public async Task AddSetting(Guid organizationId, TicketSettingItem item)
    {
        db.Set<TicketSettingRow>().Add(new TicketSettingRow
        {
            Id = item.Id,
            OrganizationId = organizationId,
            Kind = item.Kind,
            Name = item.Name,
        });
        await db.SaveChangesAsync();
    }

    public async Task RenameSetting(Guid organizationId, Guid id, string name)
    {
        var row = await LiveSetting(organizationId, id);
        row.Name = name;
        await db.SaveChangesAsync();
    }

    public async Task ArchiveSetting(Guid organizationId, Guid id, DateTimeOffset at)
    {
        var row = await LiveSetting(organizationId, id);
        row.ArchivedAt = at;
        await db.SaveChangesAsync();
    }

    private async Task<MailAddressRow> LiveAddress(Guid organizationId, Guid id)
    {
        return await db.Set<MailAddressRow>().FirstOrDefaultAsync(row => row.Id == id && row.OrganizationId == organizationId && row.ArchivedAt == null) ?? throw new OtaiDeskRejectedException("Address not found");
    }

    private async Task<MailAccountRow> LiveAccount(Guid organizationId, Guid id)
    {
        return await db.Set<MailAccountRow>().FirstOrDefaultAsync(row => row.Id == id && row.OrganizationId == organizationId && row.ArchivedAt == null) ?? throw new OtaiDeskRejectedException("Account not found");
    }

    private async Task<NotificationRow> LiveNotification(Guid organizationId, Guid id)
    {
        return await db.Set<NotificationRow>().FirstOrDefaultAsync(row => row.Id == id && row.OrganizationId == organizationId && row.ArchivedAt == null) ?? throw new OtaiDeskRejectedException("Notification not found");
    }

    private async Task<TicketSettingRow> LiveSetting(Guid organizationId, Guid id)
    {
        return await db.Set<TicketSettingRow>().FirstOrDefaultAsync(row => row.Id == id && row.OrganizationId == organizationId && row.ArchivedAt == null) ?? throw new OtaiDeskRejectedException("Ticket setting not found");
    }
}
