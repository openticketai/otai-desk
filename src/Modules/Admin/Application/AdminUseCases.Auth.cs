using OtaiDesk.Domain;
using OtaiDesk.Modules.Admin.Domain;
using OtaiDesk.Shared;

namespace OtaiDesk.Modules.Admin.Application;

public sealed partial class AdminUseCases
{
    public async Task<AuthProviderItem> CreateProvider(Actor actor, AuthProviderDraft draft)
    {
        await using var hold = await gate.EnterAsync();
        var snapshot = await Read(actor);
        var item = Provider(snapshot, Guid.NewGuid(), draft, null, false);
        await store.AddProvider(actor.OrganizationId, item);
        return item;
    }

    public async Task UpdateProvider(Actor actor, Guid id, AuthProviderDraft draft)
    {
        await using var hold = await gate.EnterAsync();
        var snapshot = await Read(actor);
        var existing = Find(snapshot.Providers, id, item => item.Id, "Provider");
        if (existing.BuiltIn && draft.Kind != existing.Kind)
        {
            throw new OtaiDeskRejectedException("This provider stays");
        }
        await store.UpdateProvider(actor.OrganizationId, Provider(snapshot, id, draft, id, existing.BuiltIn));
    }

    public async Task ArchiveProvider(Actor actor, Guid id)
    {
        await using var hold = await gate.EnterAsync();
        var snapshot = await Read(actor);
        var provider = Find(snapshot.Providers, id, item => item.Id, "Provider");
        if (provider.BuiltIn)
        {
            throw new OtaiDeskRejectedException("This provider stays");
        }
        await store.ArchiveProvider(actor.OrganizationId, id, Now());
    }

    public async Task<BackupItem> CreateBackup(Actor actor, string name, string note)
    {
        await using var hold = await gate.EnterAsync();
        var item = new BackupItem(Guid.NewGuid(), AdminText.Require(name, "name"), note.Trim(), Now(), null);
        await store.AddBackup(actor.OrganizationId, item);
        return item;
    }

    public async Task UpdateBackup(Actor actor, Guid id, string name, string note)
    {
        await using var hold = await gate.EnterAsync();
        var snapshot = await Read(actor);
        _ = Find(snapshot.Backups, id, item => item.Id, "Backup");
        await store.UpdateBackup(actor.OrganizationId, id, AdminText.Require(name, "name"), note.Trim());
    }

    public async Task ArchiveBackup(Actor actor, Guid id)
    {
        await using var hold = await gate.EnterAsync();
        var snapshot = await Read(actor);
        _ = Find(snapshot.Backups, id, item => item.Id, "Backup");
        await store.ArchiveBackup(actor.OrganizationId, id, Now());
    }

    public async Task RestoreBackup(Actor actor, Guid id)
    {
        await using var hold = await gate.EnterAsync();
        var snapshot = await Read(actor);
        _ = Find(snapshot.Backups, id, item => item.Id, "Backup");
        await store.MarkRestored(actor.OrganizationId, id, Now());
    }

    public async Task<PasswordPolicyItem> LoadPolicy(Actor actor)
    {
        await using var hold = await gate.EnterAsync();
        return await store.ReadPolicy(actor.OrganizationId) ?? PasswordRules.Default;
    }

    public async Task SavePolicy(Actor actor, PasswordPolicyItem policy)
    {
        await using var hold = await gate.EnterAsync();
        _ = await Read(actor);
        await store.SavePolicy(actor.OrganizationId, PasswordRules.RequirePolicy(policy));
    }

    public async Task<BackupAccountItem> LoadBackupAccount(Actor actor)
    {
        await using var hold = await gate.EnterAsync();
        var secret = await store.ReadBackup(actor.OrganizationId);
        return new BackupAccountItem(secret?.Username ?? "", secret?.PasswordHash.Length > 0);
    }

    public async Task SaveBackupUsername(Actor actor, string username)
    {
        await using var hold = await gate.EnterAsync();
        _ = await Read(actor);
        var name = PasswordRules.RequireUsername(username);
        var secret = await store.ReadBackup(actor.OrganizationId);
        await store.SaveBackup(actor.OrganizationId, name, secret?.PasswordHash ?? "");
    }

    public async Task SaveBackupPassword(Actor actor, string password)
    {
        await using var hold = await gate.EnterAsync();
        var policy = await store.ReadPolicy(actor.OrganizationId) ?? PasswordRules.Default;
        PasswordRules.RequirePassword(password, policy);
        var secret = await store.ReadBackup(actor.OrganizationId);
        if (secret is null || secret.Username.Length == 0)
        {
            throw new OtaiDeskRejectedException("Username is required");
        }
        await store.SaveBackup(actor.OrganizationId, secret.Username, PasswordRules.Hash(password));
    }

    public async Task<string> GenerateBackupPassword(Actor actor)
    {
        await using var hold = await gate.EnterAsync();
        var policy = await store.ReadPolicy(actor.OrganizationId) ?? PasswordRules.Default;
        var secret = await store.ReadBackup(actor.OrganizationId);
        if (secret is null || secret.Username.Length == 0)
        {
            throw new OtaiDeskRejectedException("Username is required");
        }
        var password = PasswordRules.Generate(policy);
        await store.SaveBackup(actor.OrganizationId, secret.Username, PasswordRules.Hash(password));
        return password;
    }

    public async Task<bool> BackupPasswordMatches(Guid organizationId, string username, string password)
    {
        await using var hold = await gate.EnterAsync();
        var snapshot = await store.Read(organizationId);
        var provider = snapshot.Providers.FirstOrDefault(item => item.BuiltIn && item.Kind == AuthKind.Password);
        var secret = await store.ReadBackup(organizationId);
        if (provider is not { Enabled: true } || secret is null || secret.PasswordHash.Length == 0)
        {
            return false;
        }
        var passwordOk = PasswordRules.Matches(secret.PasswordHash, password);
        var nameOk = string.Equals(secret.Username, username.Trim(), StringComparison.Ordinal);
        return passwordOk && nameOk;
    }

    private static AuthProviderItem Provider(AdminSnapshot snapshot, Guid id, AuthProviderDraft draft, Guid? except, bool builtIn)
    {
        var name = AdminText.Require(draft.Name, "name");
        Unique(name, snapshot.Providers.Where(item => item.Id != except).Select(item => item.Name), "Provider");
        var kind = AdminText.OneOf(draft.Kind, "kind", AuthKind.All);
        var (issuer, clientId) = AuthFields(kind, draft.Issuer, draft.ClientId);
        return new AuthProviderItem(id, name, kind, issuer, clientId, draft.Enabled, builtIn);
    }
}
