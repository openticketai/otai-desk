using OtaiDesk.Data;
using OtaiDesk.Domain;
using OtaiDesk.Modules.Admin.Domain;
using OtaiDesk.Shared;

namespace OtaiDesk.Modules.Admin.Application;

public sealed partial class AdminUseCases(IAdminStore store, TimeProvider clock, DeskDbGate gate)
{
    public async Task<AdminSnapshot> Load(Actor actor)
    {
        await using var hold = await gate.EnterAsync();
        return await store.Read(actor.OrganizationId);
    }

    public async Task EnsureSignIn(Guid organizationId, string issuer, string clientId)
    {
        await using var hold = await gate.EnterAsync();
        var snapshot = await store.Read(organizationId);
        foreach (var provider in snapshot.Providers.Where(item => item.BuiltIn && item.Kind == AuthKind.Password && item.Name == BackupSignIn.PreviousName))
        {
            await store.UpdateProvider(organizationId, provider with { Name = BackupSignIn.Name });
        }
        snapshot = await store.Read(organizationId);
        if (!snapshot.Providers.Any(item => item.BuiltIn && item.Kind == AuthKind.Oidc))
        {
            var oidc = new AuthProviderItem(Guid.NewGuid(), OidcSignIn.Name, AuthKind.Oidc, issuer.Trim(), clientId.Trim(), true, true);
            await store.AddProvider(organizationId, oidc);
        }
        snapshot = await store.Read(organizationId);
        if (!snapshot.Providers.Any(item => item.BuiltIn && item.Kind == AuthKind.Password))
        {
            var backup = new AuthProviderItem(Guid.NewGuid(), BackupSignIn.Name, AuthKind.Password, "", "", true, true);
            await store.AddProvider(organizationId, backup);
        }
        if (await store.ReadPolicy(organizationId) is null)
        {
            await store.SavePolicy(organizationId, PasswordRules.Default);
        }
    }

    private Task<AdminSnapshot> Read(Actor actor) => store.Read(actor.OrganizationId);

    private DateTimeOffset Now() => clock.GetUtcNow();

    private static T Find<T>(IReadOnlyList<T> rows, Guid id, Func<T, Guid> idOf, string label)
    {
        foreach (var row in rows)
        {
            if (idOf(row) == id)
            {
                return row;
            }
        }
        throw new OtaiDeskRejectedException($"{label} not found");
    }

    private static void Unique(string name, IEnumerable<string> names, string label)
    {
        if (names.Any(existing => string.Equals(existing, name, StringComparison.OrdinalIgnoreCase)))
        {
            throw new OtaiDeskRejectedException($"{label} already exists: {name}");
        }
    }

    private static IReadOnlyList<Guid> PrivilegeIds(AdminSnapshot snapshot, IReadOnlyList<Guid> ids)
    {
        var known = snapshot.Privileges.Select(item => item.Id).ToHashSet();
        var distinct = ids.Distinct().ToArray();
        foreach (var id in distinct)
        {
            if (!known.Contains(id))
            {
                throw new OtaiDeskRejectedException("Privilege not found");
            }
        }
        return distinct;
    }

    private static (string Issuer, string ClientId) AuthFields(string kind, string? issuer, string? clientId)
    {
        if (kind == AuthKind.Password)
        {
            return (issuer?.Trim() ?? "", clientId?.Trim() ?? "");
        }
        return (AdminText.Require(issuer, "issuer"), AdminText.Require(clientId, "client id"));
    }
}
