using System.Security.Cryptography;
using System.Text;
using OtaiDesk.Data;
using OtaiDesk.Domain;
using OtaiDesk.Modules.Admin.Domain;
using OtaiDesk.Shared;

namespace OtaiDesk.Modules.Admin.Application;

public sealed class MicrosoftMailUseCases(IAdminStore admin, IMicrosoftMailStore mail, IMicrosoftMailOAuth oauth, TimeProvider clock, DeskDbGate gate)
{
    public async Task<MicrosoftMailApp?> Load(Actor actor)
    {
        await using var hold = await gate.EnterAsync();
        return await mail.App(actor.OrganizationId);
    }

    public async Task SaveApp(Actor actor, string? tenantId, string? clientId, string? clientSecret)
    {
        await using var hold = await gate.EnterAsync();
        var tenant = GuidText(tenantId, "tenant");
        var client = GuidText(clientId, "client id");
        var existing = await mail.App(actor.OrganizationId);
        var secret = clientSecret?.Trim() ?? "";
        if (existing is null && secret.Length == 0)
        {
            throw new OtaiDeskRejectedException("secret is required");
        }
        await mail.SaveApp(actor.OrganizationId, tenant, client, secret.Length == 0 ? null : secret);
    }

    public async Task<MicrosoftConnect> Begin(Actor actor, string? name, string? direction, string redirectUri)
    {
        await using var hold = await gate.EnterAsync();
        var app = await mail.App(actor.OrganizationId) ?? throw new OtaiDeskRejectedException("Save the Microsoft 365 app first");
        var accountName = AdminText.Require(name, "name");
        var way = AdminText.OneOf(direction, "direction", MailDirections.All);
        var callback = AdminText.Require(redirectUri, "redirect");
        await RequireNewName(actor.OrganizationId, accountName);
        var verifier = Base64Url(RandomNumberGenerator.GetBytes(32));
        var state = Guid.NewGuid().ToString("N");
        var pending = new MailOAuthPending(state, actor.OrganizationId, accountName, way, verifier, callback, clock.GetUtcNow().AddMinutes(10));
        await mail.SavePending(pending);
        var url = oauth.AuthorizeUrl(new MicrosoftAuthorize(app.TenantId, app.ClientId, callback, state, Challenge(verifier)));
        return new MicrosoftConnect(url, state);
    }

    public async Task<MailAccountItem> Finish(Actor actor, string code, string state)
    {
        await using var hold = await gate.EnterAsync();
        var pending = await mail.TakePending(state) ?? throw new OtaiDeskRejectedException("Microsoft sign-in expired");
        if (pending.OrganizationId != actor.OrganizationId || pending.ExpiresAt <= clock.GetUtcNow())
        {
            throw new OtaiDeskRejectedException("Microsoft sign-in expired");
        }
        await RequireNewName(actor.OrganizationId, pending.Name);
        var app = await mail.Credentials(actor.OrganizationId);
        var token = await oauth.Exchange(new MicrosoftCodeExchange(
            app.TenantId,
            app.ClientId,
            app.ClientSecret,
            pending.RedirectUri,
            code,
            pending.CodeVerifier));
        var email = AdminText.RequireEmail(token.Email);
        var refresh = AdminText.Require(token.RefreshToken, "refresh token");
        var (host, port) = Microsoft365Mail.Endpoint(pending.Direction);
        var item = new MailAccountItem(Guid.NewGuid(), pending.Name, pending.Direction, host, port, email, false, MailAuth.Microsoft365, true);
        await mail.AddConnected(actor.OrganizationId, item, refresh);
        return item;
    }

    public async Task<MailboxCredential> Credential(Guid organizationId, Guid accountId)
    {
        await using var hold = await gate.EnterAsync();
        var snapshot = await admin.Read(organizationId);
        var account = snapshot.Accounts.FirstOrDefault(item => item.Id == accountId) ?? throw new OtaiDeskRejectedException("Account not found");
        if (account.Auth != MailAuth.Microsoft365)
        {
            throw new OtaiDeskRejectedException("This mailbox does not use Microsoft 365");
        }
        var app = await mail.Credentials(organizationId);
        var refresh = await mail.RefreshToken(organizationId, accountId);
        var token = await oauth.Refresh(new MicrosoftRefresh(app.TenantId, app.ClientId, app.ClientSecret, refresh));
        var access = AdminText.Require(token.AccessToken, "access token");
        var next = string.IsNullOrWhiteSpace(token.RefreshToken) ? refresh : token.RefreshToken.Trim();
        await mail.ReplaceRefresh(organizationId, accountId, next);
        return new MailboxCredential(account.Host, account.Port, account.Username, Microsoft365Mail.Mechanism, access);
    }

    private async Task RequireNewName(Guid organizationId, string name)
    {
        var snapshot = await admin.Read(organizationId);
        if (snapshot.Accounts.Any(item => string.Equals(item.Name, name, StringComparison.OrdinalIgnoreCase)))
        {
            throw new OtaiDeskRejectedException($"Account already exists: {name}");
        }
    }

    private static string GuidText(string? raw, string field)
    {
        var value = AdminText.Require(raw, field);
        if (!Guid.TryParse(value, out var id))
        {
            throw new OtaiDeskRejectedException($"Invalid {field}: {value}");
        }
        return id.ToString("D");
    }

    private static string Challenge(string verifier) => Base64Url(SHA256.HashData(Encoding.ASCII.GetBytes(verifier)));

    private static string Base64Url(byte[] bytes) => Convert.ToBase64String(bytes).TrimEnd('=').Replace('+', '-').Replace('/', '_');
}
