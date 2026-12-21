using Microsoft.EntityFrameworkCore;
using OtaiDesk.Data;
using OtaiDesk.Domain;
using OtaiDesk.Modules.Admin.Application;
using OtaiDesk.Modules.Admin.Domain;
using OtaiDesk.Modules.Admin.Infrastructure;
using OtaiDesk.Shared;
using Xunit;

namespace OtaiDesk.Tests;

public sealed class AdminUseCasesTests
{
    private static readonly Actor Person = new(Guid.NewGuid(), Guid.NewGuid(), "ada@example.com", "Ada", new HashSet<string> { Rights.UsersManage }, Designs.LightForrest);

    [Fact]
    public async Task A_queue_is_created_once_and_then_archived()
    {
        var admin = Cases();
        var created = await admin.CreateQueue(Person, "Raw");
        var duplicate = await Assert.ThrowsAsync<OtaiDeskRejectedException>(() => admin.CreateQueue(Person, "raw"));
        Assert.Contains("already exists", duplicate.Message);

        await admin.ArchiveQueue(Person, created.Id);
        Assert.Empty((await admin.Load(Person)).Queues);
    }

    [Fact]
    public async Task Built_in_roles_system_privileges_and_the_password_provider_stay()
    {
        var admin = Cases();
        var role = await admin.CreateRole(Person, "admin", []);
        var roleError = await Assert.ThrowsAsync<OtaiDeskRejectedException>(() => admin.ArchiveRole(Person, role.Id));
        Assert.Contains("stays", roleError.Message);

        foreach (var name in Rights.All)
        {
            var privilege = await admin.CreatePrivilege(Person, name, "Built in");
            var privilegeError = await Assert.ThrowsAsync<OtaiDeskRejectedException>(() => admin.ArchivePrivilege(Person, privilege.Id));
            Assert.Contains("stays", privilegeError.Message);
        }

        var custom = await admin.CreatePrivilege(Person, "reports:read", "Read reports");
        await admin.ArchivePrivilege(Person, custom.Id);
        Assert.DoesNotContain((await admin.Load(Person)).Privileges, item => item.Name == "reports:read");

        await admin.EnsureSignIn(Person.OrganizationId, "https://keycloak.example/realms/otai", "desk");
        var providers = (await admin.Load(Person)).Providers;
        Assert.Contains(providers, item => item.Name == OidcSignIn.Name && item.Kind == AuthKind.Oidc && item.BuiltIn);
        Assert.Contains(providers, item => item.Name == BackupSignIn.Name && item.Kind == AuthKind.Password && item.BuiltIn);
        foreach (var provider in providers)
        {
            var providerError = await Assert.ThrowsAsync<OtaiDeskRejectedException>(() => admin.ArchiveProvider(Person, provider.Id));
            Assert.Contains("stays", providerError.Message);
        }
    }

    [Fact]
    public async Task An_old_password_row_becomes_the_backup_next_to_openid_connect()
    {
        var store = new MemoryAdminStore();
        var admin = new AdminUseCases(store, TimeProvider.System, new DeskDbGate());
        await store.AddProvider(Person.OrganizationId, new AuthProviderItem(Guid.NewGuid(), BackupSignIn.PreviousName, AuthKind.Password, "", "", true, true));
        await admin.EnsureSignIn(Person.OrganizationId, "https://keycloak.example/realms/otai", "desk");
        var names = (await admin.Load(Person)).Providers.Select(item => item.Name).OrderBy(item => item).ToArray();
        Assert.Equal([BackupSignIn.Name, OidcSignIn.Name], names);
    }

    [Fact]
    public async Task A_weak_backup_password_is_rejected_and_a_generated_one_signs_in()
    {
        await using var app = await TestDesk.Start("desk");
        var actor = await app.ApiActor();
        var admin = new AdminUseCases(new AdminStore(app.Db), TimeProvider.System, new DeskDbGate());
        await admin.EnsureSignIn(actor.OrganizationId, "https://keycloak.example/realms/otai", "desk");
        await admin.SaveBackupUsername(actor, "breakglass");
        var weak = await Assert.ThrowsAsync<OtaiDeskRejectedException>(() => admin.SaveBackupPassword(actor, "short"));
        Assert.Contains("12", weak.Message);

        var generated = await admin.GenerateBackupPassword(actor);
        Assert.True(await admin.BackupPasswordMatches(actor.OrganizationId, "breakglass", generated));
        Assert.False(await admin.BackupPasswordMatches(actor.OrganizationId, "breakglass", "wrong-password"));

        await admin.SavePolicy(actor, new PasswordPolicyItem(8, true, true, false, false));
        await admin.SaveBackupPassword(actor, "Abcdefgh");
        Assert.True(await admin.BackupPasswordMatches(actor.OrganizationId, "breakglass", "Abcdefgh"));

        var signedIn = await app.Desk.BackupAdmin();
        Assert.Contains(Rights.UsersManage, signedIn.Rights);
    }

    [Fact]
    public async Task A_custom_role_can_be_assigned_and_a_seeded_role_keeps_an_edited_privilege_list()
    {
        await using var app = await TestDesk.Start("desk");
        var actor = await app.ApiActor();
        using var gate = new DeskDbGate();
        var admin = new AdminUseCases(new AdminStore(app.Db), TimeProvider.System, gate);
        await admin.CreateRole(actor, "reviewer", []);

        Assert.Contains("reviewer", await app.Desk.ListRoleNames());
        var hired = await app.Desk.CreateUser(actor, "ada@example.com", "Ada", "reviewer", Designs.LightForrest);
        Assert.Equal("reviewer", Assert.Single(hired.Roles).Name);
        var missing = await Assert.ThrowsAsync<OtaiDeskRejectedException>(() => app.Desk.CreateUser(actor, "bea@example.com", "Bea", "missing", Designs.LightForrest));
        Assert.Contains("Unknown role", missing.Message);

        var agent = await app.Db.Roles.Include(row => row.Rights).FirstAsync(row => row.Name == "agent");
        agent.Rights.Clear();
        await app.Db.SaveChangesAsync();
        await app.Desk.EnsureSeed(seedDemo: false);
        app.Db.ChangeTracker.Clear();

        var stored = await app.Db.Roles.Include(row => row.Rights).FirstAsync(row => row.Name == "agent");
        Assert.Empty(stored.Rights);
    }

    private static AdminUseCases Cases() => new(new MemoryAdminStore(), TimeProvider.System, new DeskDbGate());

    private sealed class MemoryAdminStore : IAdminStore
    {
        private readonly List<(Guid Org, QueueItem Item)> queues = [];
        private readonly List<RoleItem> roles = [];
        private readonly List<PrivilegeItem> privileges = [];
        private readonly List<(Guid Org, GrantItem Item)> grants = [];
        private readonly List<(Guid Org, MailAddressItem Item)> addresses = [];
        private readonly List<(Guid Org, MailAccountItem Item, string Secret)> accounts = [];
        private readonly List<(Guid Org, NotificationItem Item)> notifications = [];
        private readonly List<(Guid Org, TicketSettingItem Item)> settings = [];
        private readonly List<(Guid Org, AuthProviderItem Item)> providers = [];
        private readonly List<(Guid Org, BackupItem Item)> backups = [];
        private readonly Dictionary<Guid, PasswordPolicyItem> policies = [];
        private readonly Dictionary<Guid, BackupSecret> secrets = [];

        public Task<AdminSnapshot> Read(Guid organizationId)
        {
            var snapshot = new AdminSnapshot(
                Listed(queues, organizationId),
                roles.Select(item => item with { BuiltIn = BuiltIns.IsRole(item.Name) }).ToList(),
                privileges.Select(item => item with { System = BuiltIns.IsPrivilege(item.Name) }).ToList(),
                Listed(grants, organizationId),
                Listed(addresses, organizationId),
                accounts.Where(row => row.Org == organizationId).Select(row => row.Item with { HasSecret = row.Secret.Length > 0 }).ToList(),
                Listed(notifications, organizationId),
                Listed(settings, organizationId),
                Listed(providers, organizationId),
                Listed(backups, organizationId));
            return Task.FromResult(snapshot);
        }

        public Task AddQueue(Guid organizationId, QueueItem item) => Add(queues, organizationId, item);

        public Task RenameQueue(Guid organizationId, Guid id, string name) => Replace(queues, organizationId, id, item => item.Id, item => item with { Name = name }, "Queue");

        public Task ArchiveQueue(Guid organizationId, Guid id, DateTimeOffset at) => Remove(queues, organizationId, id, item => item.Id, "Queue", at);

        public Task AddRole(RoleItem item)
        {
            roles.Add(item);
            return Task.CompletedTask;
        }

        public Task UpdateRole(RoleItem item) => Replace(roles, item.Id, role => role.Id, item, "Role");

        public Task ArchiveRole(Guid id, DateTimeOffset at) => Remove(roles, id, role => role.Id, "Role", at);

        public Task AddPrivilege(PrivilegeItem item)
        {
            privileges.Add(item);
            return Task.CompletedTask;
        }

        public Task RenamePrivilege(Guid id, string name) => Replace(privileges, id, item => item.Id, item => item with { Name = name }, "Privilege");

        public Task ArchivePrivilege(Guid id, DateTimeOffset at) => Remove(privileges, id, item => item.Id, "Privilege", at);

        public Task AddGrant(Guid organizationId, GrantItem item) => Add(grants, organizationId, item);

        public Task UpdateGrant(Guid organizationId, GrantItem item) => Replace(grants, organizationId, item.Id, row => row.Id, item, "Grant");

        public Task ArchiveGrant(Guid organizationId, Guid id, DateTimeOffset at) => Remove(grants, organizationId, id, item => item.Id, "Grant", at);

        public Task AddAddress(Guid organizationId, MailAddressItem item) => Add(addresses, organizationId, item);

        public Task UpdateAddress(Guid organizationId, MailAddressItem item) => Replace(addresses, organizationId, item.Id, row => row.Id, item, "Address");

        public Task ArchiveAddress(Guid organizationId, Guid id, DateTimeOffset at) => Remove(addresses, organizationId, id, item => item.Id, "Address", at);

        public Task AddAccount(Guid organizationId, MailAccountItem item, string secret)
        {
            accounts.Add((organizationId, item, secret));
            return Task.CompletedTask;
        }

        public Task UpdateAccount(Guid organizationId, MailAccountItem item, string? secret)
        {
            var index = accounts.FindIndex(row => row.Org == organizationId && row.Item.Id == item.Id);
            if (index < 0)
            {
                throw new OtaiDeskRejectedException("Account not found");
            }
            var kept = secret ?? accounts[index].Secret;
            accounts[index] = (organizationId, item, kept);
            return Task.CompletedTask;
        }

        public Task ArchiveAccount(Guid organizationId, Guid id, DateTimeOffset at)
        {
            _ = at;
            var removed = accounts.RemoveAll(row => row.Org == organizationId && row.Item.Id == id);
            return Missing(removed, "Account");
        }

        public Task AddNotification(Guid organizationId, NotificationItem item) => Add(notifications, organizationId, item);

        public Task UpdateNotification(Guid organizationId, NotificationItem item) => Replace(notifications, organizationId, item.Id, row => row.Id, item, "Notification");

        public Task ArchiveNotification(Guid organizationId, Guid id, DateTimeOffset at) => Remove(notifications, organizationId, id, item => item.Id, "Notification", at);

        public Task AddSetting(Guid organizationId, TicketSettingItem item) => Add(settings, organizationId, item);

        public Task RenameSetting(Guid organizationId, Guid id, string name) => Replace(settings, organizationId, id, item => item.Id, item => item with { Name = name }, "Ticket setting");

        public Task ArchiveSetting(Guid organizationId, Guid id, DateTimeOffset at) => Remove(settings, organizationId, id, item => item.Id, "Ticket setting", at);

        public Task AddProvider(Guid organizationId, AuthProviderItem item) => Add(providers, organizationId, item);

        public Task UpdateProvider(Guid organizationId, AuthProviderItem item) => Replace(providers, organizationId, item.Id, row => row.Id, item, "Provider");

        public Task ArchiveProvider(Guid organizationId, Guid id, DateTimeOffset at) => Remove(providers, organizationId, id, item => item.Id, "Provider", at);

        public Task AddBackup(Guid organizationId, BackupItem item) => Add(backups, organizationId, item);

        public Task UpdateBackup(Guid organizationId, Guid id, string name, string note) => Replace(backups, organizationId, id, item => item.Id, item => item with { Name = name, Note = note }, "Backup");

        public Task ArchiveBackup(Guid organizationId, Guid id, DateTimeOffset at) => Remove(backups, organizationId, id, item => item.Id, "Backup", at);

        public Task MarkRestored(Guid organizationId, Guid id, DateTimeOffset at) => Replace(backups, organizationId, id, item => item.Id, item => item with { RestoreRequestedAt = at }, "Backup");

        public Task<PasswordPolicyItem?> ReadPolicy(Guid organizationId) => Task.FromResult(policies.TryGetValue(organizationId, out var item) ? item : null);

        public Task SavePolicy(Guid organizationId, PasswordPolicyItem item)
        {
            policies[organizationId] = item;
            return Task.CompletedTask;
        }

        public Task<BackupSecret?> ReadBackup(Guid organizationId) => Task.FromResult(secrets.TryGetValue(organizationId, out var item) ? item : null);

        public Task SaveBackup(Guid organizationId, string username, string passwordHash)
        {
            secrets[organizationId] = new BackupSecret(username, passwordHash);
            return Task.CompletedTask;
        }

        private static List<T> Listed<T>(List<(Guid Org, T Item)> rows, Guid organizationId) => rows.Where(row => row.Org == organizationId).Select(row => row.Item).ToList();

        private static Task Add<T>(List<(Guid Org, T Item)> rows, Guid organizationId, T item)
        {
            rows.Add((organizationId, item));
            return Task.CompletedTask;
        }

        private static Task Replace<T>(List<T> rows, Guid id, Func<T, Guid> idOf, T next, string label)
        {
            return Replace(rows, id, idOf, _ => next, label);
        }

        private static Task Replace<T>(List<T> rows, Guid id, Func<T, Guid> idOf, Func<T, T> next, string label)
        {
            var index = rows.FindIndex(item => idOf(item) == id);
            if (index < 0)
            {
                throw new OtaiDeskRejectedException($"{label} not found");
            }
            rows[index] = next(rows[index]);
            return Task.CompletedTask;
        }

        private static Task Replace<T>(List<(Guid Org, T Item)> rows, Guid organizationId, Guid id, Func<T, Guid> idOf, T next, string label)
        {
            return Replace(rows, organizationId, id, idOf, _ => next, label);
        }

        private static Task Replace<T>(List<(Guid Org, T Item)> rows, Guid organizationId, Guid id, Func<T, Guid> idOf, Func<T, T> next, string label)
        {
            var index = rows.FindIndex(row => row.Org == organizationId && idOf(row.Item) == id);
            if (index < 0)
            {
                throw new OtaiDeskRejectedException($"{label} not found");
            }
            rows[index] = (organizationId, next(rows[index].Item));
            return Task.CompletedTask;
        }

        private static Task Remove<T>(List<T> rows, Guid id, Func<T, Guid> idOf, string label, DateTimeOffset at)
        {
            _ = at;
            return Missing(rows.RemoveAll(item => idOf(item) == id), label);
        }

        private static Task Remove<T>(List<(Guid Org, T Item)> rows, Guid organizationId, Guid id, Func<T, Guid> idOf, string label, DateTimeOffset at)
        {
            _ = at;
            return Missing(rows.RemoveAll(row => row.Org == organizationId && idOf(row.Item) == id), label);
        }

        private static Task Missing(int removed, string label)
        {
            if (removed == 0)
            {
                throw new OtaiDeskRejectedException($"{label} not found");
            }
            return Task.CompletedTask;
        }

        public Task UpdatePrivilege(Guid id, string name, string description) => throw new NotImplementedException();
    }
}
