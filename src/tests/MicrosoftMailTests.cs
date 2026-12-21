using System.Text;
using Microsoft.EntityFrameworkCore;
using OtaiDesk.Data;
using OtaiDesk.Domain;
using OtaiDesk.Modules.Admin.Application;
using OtaiDesk.Modules.Admin.Domain;
using OtaiDesk.Modules.Admin.Infrastructure;
using OtaiDesk.Shared;
using Xunit;

namespace OtaiDesk.Tests;

public sealed class MicrosoftMailTests
{
    private const string Tenant = "11111111-1111-1111-1111-111111111111";
    private const string Client = "22222222-2222-2222-2222-222222222222";
    private const string Redirect = "https://desk.example/admin/email/microsoft/callback";

    [Fact]
    public async Task Connecting_Microsoft_365_stores_a_refresh_token_and_returns_an_access_token()
    {
        await using var app = await TestDesk.Start("desk");
        await AdminSchema.Ensure(app.Db);
        var actor = await app.ApiActor();
        var script = new ScriptedMicrosoftOAuth();
        var cases = Cases(app, script);

        var missing = await Assert.ThrowsAsync<OtaiDeskRejectedException>(() => cases.Begin(actor, "Support", MailDirections.Inbound, Redirect));
        Assert.Contains("Microsoft 365 app", missing.Message);

        await cases.SaveApp(actor, Tenant, Client, "client-secret");
        await cases.SaveApp(actor, Tenant, Client, "  ");
        var inbound = await cases.Begin(actor, "Support", MailDirections.Inbound, Redirect);
        Assert.Contains(Tenant, inbound.AuthorizeUrl);
        Assert.Contains("code_challenge=", inbound.AuthorizeUrl);

        script.ExchangeToken = Token("access-1", "refresh-1", "support@contoso.com");
        var account = await cases.Finish(actor, "code", inbound.State);
        Assert.Equal(Microsoft365Mail.ImapHost, account.Host);
        Assert.Equal(Microsoft365Mail.ImapPort, account.Port);
        Assert.Equal("support@contoso.com", account.Username);
        Assert.Equal(MailAuth.Microsoft365, account.Auth);
        Assert.True(account.Connected);

        var row = await app.Db.Set<MailAccountRow>().SingleAsync();
        Assert.Equal("", row.Secret);
        Assert.DoesNotContain("refresh-1", Encoding.UTF8.GetString(row.RefreshCipher), StringComparison.Ordinal);
        var savedApp = await app.Db.Set<MicrosoftMailAppRow>().SingleAsync();
        Assert.DoesNotContain("client-secret", Encoding.UTF8.GetString(savedApp.SecretCipher), StringComparison.Ordinal);

        var again = await Assert.ThrowsAsync<OtaiDeskRejectedException>(() => cases.Finish(actor, "code", inbound.State));
        Assert.Contains("expired", again.Message);

        script.RefreshToken = Token("access-2", "refresh-2", null);
        var credential = await cases.Credential(actor.OrganizationId, account.Id);
        Assert.Equal("access-2", credential.Secret);
        Assert.Equal(Microsoft365Mail.Mechanism, credential.Mechanism);
        Assert.Equal("support@contoso.com", credential.Username);

        var outbound = await cases.Begin(actor, "Support out", MailDirections.Outbound, Redirect);
        script.ExchangeToken = Token("access-3", "refresh-3", "support@contoso.com");
        var sent = await cases.Finish(actor, "code", outbound.State);
        Assert.Equal(Microsoft365Mail.SmtpHost, sent.Host);
        Assert.Equal(Microsoft365Mail.SmtpPort, sent.Port);
    }

    private static MicrosoftMailUseCases Cases(TestDesk app, ScriptedMicrosoftOAuth script) =>
        new(new AdminStore(app.Db), new MicrosoftMailStore(app.Db, TestDesk.WebhookKey), script, TimeProvider.System, new DeskDbGate());

    private static MicrosoftToken Token(string access, string refresh, string? email) => new(access, refresh, email);

    [Fact]
    public async Task A_Microsoft_token_response_names_the_mailbox()
    {
        var payload = Convert.ToBase64String(Encoding.UTF8.GetBytes("{\"email\":\"support@contoso.com\"}")).TrimEnd('=').Replace('+', '-').Replace('/', '_');
        var json = $$"""{"access_token":"access","refresh_token":"refresh","id_token":"header.{{payload}}.sig"}""";
        var handler = new ScriptedHandler(json);
        using var http = new HttpClient(handler);
        var client = new MicrosoftMailOAuthClient(http);
        var token = await client.Exchange(new MicrosoftCodeExchange(Tenant, Client, "client-secret", Redirect, "code", "verifier"));
        Assert.Equal("support@contoso.com", token.Email);
        Assert.Contains("IMAP.AccessAsUser.All", handler.Body, StringComparison.Ordinal);
        Assert.Contains("code_verifier=verifier", handler.Body, StringComparison.Ordinal);
    }

    private sealed class ScriptedMicrosoftOAuth : IMicrosoftMailOAuth
    {
        public MicrosoftToken ExchangeToken { get; set; } = new("access", "refresh", null);

        public MicrosoftToken RefreshToken { get; set; } = new("access", "refresh", null);

        public string AuthorizeUrl(MicrosoftAuthorize request) =>
            $"https://login.microsoftonline.com/{request.TenantId}/oauth2/v2.0/authorize?state={request.State}&code_challenge={request.CodeChallenge}";

        public Task<MicrosoftToken> Exchange(MicrosoftCodeExchange exchange)
        {
            Assert.False(string.IsNullOrEmpty(exchange.CodeVerifier));
            Assert.Equal("client-secret", exchange.ClientSecret);
            return Task.FromResult(ExchangeToken);
        }

        public Task<MicrosoftToken> Refresh(MicrosoftRefresh refresh)
        {
            Assert.Equal("refresh-1", refresh.RefreshToken);
            return Task.FromResult(RefreshToken);
        }
    }

    private sealed class ScriptedHandler(string json) : HttpMessageHandler
    {
        public string Body { get; private set; } = "";

        protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
        {
            Body = request.Content is null ? "" : await request.Content.ReadAsStringAsync(cancellationToken);
            return new HttpResponseMessage(System.Net.HttpStatusCode.OK)
            {
                Content = new StringContent(json, Encoding.UTF8, "application/json"),
            };
        }
    }
}
