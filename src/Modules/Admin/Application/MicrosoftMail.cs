namespace OtaiDesk.Modules.Admin.Application;

public sealed record MicrosoftMailApp(string TenantId, string ClientId, bool HasSecret);

public sealed record MicrosoftAppCredentials(string TenantId, string ClientId, string ClientSecret);

public sealed record MicrosoftConnect(string AuthorizeUrl, string State);

public sealed record MicrosoftAuthorize(string TenantId, string ClientId, string RedirectUri, string State, string CodeChallenge);

public sealed record MicrosoftCodeExchange(
    string TenantId,
    string ClientId,
    string ClientSecret,
    string RedirectUri,
    string Code,
    string CodeVerifier);

public sealed record MicrosoftRefresh(string TenantId, string ClientId, string ClientSecret, string RefreshToken);

public sealed record MicrosoftToken(string AccessToken, string? RefreshToken, string? Email);

public sealed record MailOAuthPending(
    string State,
    Guid OrganizationId,
    string Name,
    string Direction,
    string CodeVerifier,
    string RedirectUri,
    DateTimeOffset ExpiresAt);

public sealed record MailboxCredential(string Host, int Port, string Username, string Mechanism, string Secret);

public interface IMicrosoftMailOAuth
{
    string AuthorizeUrl(MicrosoftAuthorize request);

    Task<MicrosoftToken> Exchange(MicrosoftCodeExchange exchange);

    Task<MicrosoftToken> Refresh(MicrosoftRefresh refresh);
}

public interface IMicrosoftMailStore
{
    Task SaveApp(Guid organizationId, string tenantId, string clientId, string? clientSecret);

    Task<MicrosoftMailApp?> App(Guid organizationId);

    Task<MicrosoftAppCredentials> Credentials(Guid organizationId);

    Task SavePending(MailOAuthPending pending);

    Task<MailOAuthPending?> TakePending(string state);

    Task AddConnected(Guid organizationId, MailAccountItem item, string refreshToken);

    Task<string> RefreshToken(Guid organizationId, Guid accountId);

    Task ReplaceRefresh(Guid organizationId, Guid accountId, string refreshToken);
}
