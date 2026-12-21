using System.Text;
using System.Text.Json;
using OtaiDesk.Domain;
using OtaiDesk.Modules.Admin.Application;

namespace OtaiDesk.Modules.Admin.Infrastructure;

public sealed class MicrosoftMailOAuthClient(HttpClient http) : IMicrosoftMailOAuth
{
    private const string Scope = "offline_access openid email https://outlook.office365.com/IMAP.AccessAsUser.All https://outlook.office365.com/SMTP.Send";

    public string AuthorizeUrl(MicrosoftAuthorize request)
    {
        var query = new (string Name, string Value)[]
        {
            ("client_id", request.ClientId),
            ("response_type", "code"),
            ("redirect_uri", request.RedirectUri),
            ("response_mode", "query"),
            ("scope", Scope),
            ("state", request.State),
            ("code_challenge", request.CodeChallenge),
            ("code_challenge_method", "S256"),
            ("prompt", "select_account"),
        };
        var encoded = string.Join('&', query.Select(pair => $"{pair.Name}={Uri.EscapeDataString(pair.Value)}"));
        return $"https://login.microsoftonline.com/{request.TenantId}/oauth2/v2.0/authorize?{encoded}";
    }

    public Task<MicrosoftToken> Exchange(MicrosoftCodeExchange exchange) => Token(exchange.TenantId, true, new Dictionary<string, string>
    {
        ["client_id"] = exchange.ClientId,
        ["client_secret"] = exchange.ClientSecret,
        ["grant_type"] = "authorization_code",
        ["code"] = exchange.Code,
        ["redirect_uri"] = exchange.RedirectUri,
        ["code_verifier"] = exchange.CodeVerifier,
        ["scope"] = Scope,
    });

    public Task<MicrosoftToken> Refresh(MicrosoftRefresh refresh) => Token(refresh.TenantId, false, new Dictionary<string, string>
    {
        ["client_id"] = refresh.ClientId,
        ["client_secret"] = refresh.ClientSecret,
        ["grant_type"] = "refresh_token",
        ["refresh_token"] = refresh.RefreshToken,
        ["scope"] = Scope,
    });

    private async Task<MicrosoftToken> Token(string tenantId, bool readMailbox, Dictionary<string, string> fields)
    {
        using var body = new FormUrlEncodedContent(fields);
        using var response = await http.PostAsync(new Uri($"https://login.microsoftonline.com/{tenantId}/oauth2/v2.0/token"), body);
        var payload = await response.Content.ReadAsStringAsync();
        if (!response.IsSuccessStatusCode)
        {
            throw new OtaiDeskRejectedException("Microsoft 365 rejected the sign-in");
        }
        try
        {
            using var json = JsonDocument.Parse(payload);
            var access = Text(json.RootElement, "access_token") ?? throw new OtaiDeskRejectedException("Microsoft 365 rejected the sign-in");
            var refresh = Text(json.RootElement, "refresh_token");
            var email = readMailbox ? Mailbox(Text(json.RootElement, "id_token")) : null;
            return new MicrosoftToken(access, refresh, email);
        }
        catch (JsonException)
        {
            throw new OtaiDeskRejectedException("Microsoft 365 rejected the sign-in");
        }
    }

    private static string? Mailbox(string? idToken)
    {
        if (string.IsNullOrEmpty(idToken))
        {
            return null;
        }
        var parts = idToken.Split('.');
        if (parts.Length < 2)
        {
            return null;
        }
        try
        {
            using var json = JsonDocument.Parse(Encoding.UTF8.GetString(Base64Url(parts[1])));
            return Text(json.RootElement, "email") ?? Text(json.RootElement, "preferred_username");
        }
        catch (FormatException)
        {
            return null;
        }
        catch (JsonException)
        {
            return null;
        }
    }

    private static string? Text(JsonElement json, string name) =>
        json.TryGetProperty(name, out var value) && value.ValueKind == JsonValueKind.String ? value.GetString() : null;

    private static byte[] Base64Url(string value)
    {
        var padded = value.Replace('-', '+').Replace('_', '/');
        padded = (padded.Length % 4) switch
        {
            2 => padded + "==",
            3 => padded + "=",
            _ => padded,
        };
        return Convert.FromBase64String(padded);
    }
}
