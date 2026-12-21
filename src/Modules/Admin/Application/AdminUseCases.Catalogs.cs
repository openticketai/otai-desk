using OtaiDesk.Domain;
using OtaiDesk.Modules.Admin.Domain;
using OtaiDesk.Shared;

namespace OtaiDesk.Modules.Admin.Application;

public sealed partial class AdminUseCases
{
    public async Task<MailAddressItem> CreateAddress(Actor actor, MailAddressDraft draft)
    {
        await using var hold = await gate.EnterAsync();
        var snapshot = await Read(actor);
        var item = Address(snapshot, Guid.NewGuid(), draft, null);
        await store.AddAddress(actor.OrganizationId, item);
        return item;
    }

    public async Task UpdateAddress(Actor actor, Guid id, MailAddressDraft draft)
    {
        await using var hold = await gate.EnterAsync();
        var snapshot = await Read(actor);
        _ = Find(snapshot.Addresses, id, item => item.Id, "Address");
        await store.UpdateAddress(actor.OrganizationId, Address(snapshot, id, draft, id));
    }

    public async Task ArchiveAddress(Actor actor, Guid id)
    {
        await using var hold = await gate.EnterAsync();
        var snapshot = await Read(actor);
        _ = Find(snapshot.Addresses, id, item => item.Id, "Address");
        await store.ArchiveAddress(actor.OrganizationId, id, Now());
    }

    public async Task<MailAccountItem> CreateAccount(Actor actor, MailAccountDraft draft)
    {
        await using var hold = await gate.EnterAsync();
        var snapshot = await Read(actor);
        var secret = AdminText.Require(draft.Secret, "secret");
        var item = Account(snapshot, Guid.NewGuid(), draft, null, true);
        await store.AddAccount(actor.OrganizationId, item, secret);
        return item;
    }

    public async Task UpdateAccount(Actor actor, Guid id, MailAccountDraft draft)
    {
        await using var hold = await gate.EnterAsync();
        var snapshot = await Read(actor);
        var existing = Find(snapshot.Accounts, id, item => item.Id, "Account");
        if (existing.Auth != MailAuth.Password)
        {
            throw new OtaiDeskRejectedException("Reconnect Microsoft 365 to change this mailbox");
        }
        var secret = string.IsNullOrWhiteSpace(draft.Secret) ? null : draft.Secret.Trim();
        var item = Account(snapshot, id, draft, id, secret is not null || existing.HasSecret);
        await store.UpdateAccount(actor.OrganizationId, item, secret);
    }

    public async Task ArchiveAccount(Actor actor, Guid id)
    {
        await using var hold = await gate.EnterAsync();
        var snapshot = await Read(actor);
        _ = Find(snapshot.Accounts, id, item => item.Id, "Account");
        await store.ArchiveAccount(actor.OrganizationId, id, Now());
    }

    public async Task<NotificationItem> CreateNotification(Actor actor, NotificationDraft draft)
    {
        await using var hold = await gate.EnterAsync();
        var snapshot = await Read(actor);
        var item = Notification(snapshot, Guid.NewGuid(), draft, null);
        await store.AddNotification(actor.OrganizationId, item);
        return item;
    }

    public async Task UpdateNotification(Actor actor, Guid id, NotificationDraft draft)
    {
        await using var hold = await gate.EnterAsync();
        var snapshot = await Read(actor);
        _ = Find(snapshot.Notifications, id, item => item.Id, "Notification");
        await store.UpdateNotification(actor.OrganizationId, Notification(snapshot, id, draft, id));
    }

    public async Task ArchiveNotification(Actor actor, Guid id)
    {
        await using var hold = await gate.EnterAsync();
        var snapshot = await Read(actor);
        _ = Find(snapshot.Notifications, id, item => item.Id, "Notification");
        await store.ArchiveNotification(actor.OrganizationId, id, Now());
    }

    public async Task<TicketSettingItem> CreateSetting(Actor actor, string kind, string name)
    {
        await using var hold = await gate.EnterAsync();
        var snapshot = await Read(actor);
        var item = Setting(snapshot, Guid.NewGuid(), kind, name, null);
        await store.AddSetting(actor.OrganizationId, item);
        return item;
    }

    public async Task UpdateSetting(Actor actor, Guid id, string name)
    {
        await using var hold = await gate.EnterAsync();
        var snapshot = await Read(actor);
        var existing = Find(snapshot.Settings, id, item => item.Id, "Ticket setting");
        var item = Setting(snapshot, id, existing.Kind, name, id);
        await store.RenameSetting(actor.OrganizationId, id, item.Name);
    }

    public async Task ArchiveSetting(Actor actor, Guid id)
    {
        await using var hold = await gate.EnterAsync();
        var snapshot = await Read(actor);
        _ = Find(snapshot.Settings, id, item => item.Id, "Ticket setting");
        await store.ArchiveSetting(actor.OrganizationId, id, Now());
    }

    private static MailAddressItem Address(AdminSnapshot snapshot, Guid id, MailAddressDraft draft, Guid? except)
    {
        var displayName = AdminText.Require(draft.DisplayName, "name");
        var email = AdminText.RequireEmail(draft.Email);
        Unique(email, snapshot.Addresses.Where(item => item.Id != except).Select(item => item.Email), "Address");
        Guid? queueId = null;
        string? queueName = null;
        if (draft.QueueId is Guid chosen)
        {
            var queue = Find(snapshot.Queues, chosen, item => item.Id, "Queue");
            queueId = queue.Id;
            queueName = queue.Name;
        }
        return new MailAddressItem(id, displayName, email, queueId, queueName);
    }

    private static MailAccountItem Account(AdminSnapshot snapshot, Guid id, MailAccountDraft draft, Guid? except, bool hasSecret)
    {
        var name = AdminText.Require(draft.Name, "name");
        Unique(name, snapshot.Accounts.Where(item => item.Id != except).Select(item => item.Name), "Account");
        var direction = AdminText.OneOf(draft.Direction, "direction", MailDirections.All);
        var host = AdminText.Require(draft.Host, "host");
        var port = AdminText.RequirePort(draft.Port);
        var username = AdminText.Require(draft.Username, "username");
        return new MailAccountItem(id, name, direction, host, port, username, hasSecret, MailAuth.Password, false);
    }

    private static NotificationItem Notification(AdminSnapshot snapshot, Guid id, NotificationDraft draft, Guid? except)
    {
        var name = AdminText.Require(draft.Name, "name");
        Unique(name, snapshot.Notifications.Where(item => item.Id != except).Select(item => item.Name), "Notification");
        var eventName = AdminText.OneOf(draft.EventName, "event", NotificationEvents.All);
        var audience = AdminText.RequireAudience(draft.Audience);
        var subject = AdminText.Require(draft.Subject, "subject");
        var body = AdminText.Require(draft.Body, "body");
        return new NotificationItem(id, name, eventName, audience, subject, body);
    }

    private static TicketSettingItem Setting(AdminSnapshot snapshot, Guid id, string kind, string name, Guid? except)
    {
        var cleanKind = AdminText.OneOf(kind, "kind", TicketSettingKind.All);
        var clean = AdminText.Require(name, "name");
        var names = snapshot.Settings.Where(item => item.Id != except && item.Kind == cleanKind).Select(item => item.Name);
        Unique(clean, names, "Ticket setting");
        return new TicketSettingItem(id, cleanKind, clean);
    }
}
