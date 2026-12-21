using System.Net;
using System.Text.Json;
using OtaiDesk.Cache;
using OtaiDesk.Domain;
using OtaiDesk.Modules.Events.Application;
using OtaiDesk.Modules.Events.Domain;
using OtaiDesk.Modules.Events.Infrastructure;
using OtaiDesk.Modules.Tickets.Application;
using OtaiDesk.Modules.Tickets.Domain;
using Xunit;

namespace OtaiDesk.Tests;

public sealed class ScriptedLookup : IWebhookLookup
{
    public IPAddress Address { get; set; } = IPAddress.Parse("93.184.216.34");

    public Task<IReadOnlyList<IPAddress>> Resolve(string host) => Task.FromResult<IReadOnlyList<IPAddress>>([Address]);
}

public sealed class RecordingPoster : IWebhookPoster
{
    public List<RecordedPost> Calls { get; } = [];

    public Task<bool> Post(Uri url, string body, IReadOnlyDictionary<string, string> headers, CancellationToken cancellationToken)
    {
        Calls.Add(new RecordedPost(url, body, headers));
        return Task.FromResult(true);
    }
}

public sealed record RecordedPost(Uri Url, string Body, IReadOnlyDictionary<string, string> Headers);

public sealed class EventSubscriptionTests
{
    private static readonly string[] TicketEvents = ["ticket.created", "ticket.replied", "ticket.moved", "ticket.updated"];

    [Fact]
    public async Task An_admin_subscribes_and_desk_signs_the_ticket_events()
    {
        await using var app = await TestDesk.Start("desk");
        var admin = await app.ApiActor();
        var created = await app.Events.Subscribe(admin, "https://hooks.example/desk", TicketEvents);
        var listed = await app.Events.List(admin);
        Assert.DoesNotContain(created.SigningSecret, JsonSerializer.Serialize(listed));
        var secret = Convert.FromHexString(created.SigningSecret);
        var stored = Assert.Single(app.Db.Set<EventSubscriptionRow>());
        Assert.False(stored.SecretCipher.AsSpan(0, secret.Length).SequenceEqual(secret));

        var ticket = await app.Tickets.Create(admin, new NewTicket("VPN drops", "open", new TicketFields("Network", "high", "incident", "vpn"), new Dictionary<string, string>()));
        Assert.True(await app.Signals.Wait(WorkSignals.Outbox, TimeSpan.FromSeconds(1), CancellationToken.None));
        await app.Tickets.Reply(admin, ticket.Ticket.Id, new ArticleDraft("Restarted", "Re: VPN", "ada@example.com", "text/plain", "agent", false));
        await app.Tickets.Update(admin, ticket.Ticket.Id, new TicketChange(null, null, new TicketFields("Mail", null, null, null)), null);
        await app.Dispatcher.DeliverPending(CancellationToken.None);

        Assert.Equal(["ticket.created", "ticket.replied", "ticket.updated", "ticket.moved"], app.Poster.Calls.Select(call => TypeOf(call.Body)));
        var first = app.Poster.Calls[0];
        var timestamp = long.Parse(first.Headers["X-Desk-Timestamp"], System.Globalization.CultureInfo.InvariantCulture);
        Assert.Equal(EventSignature.Sign(Convert.FromHexString(created.SigningSecret), timestamp, first.Body), first.Headers["X-Desk-Signature"]);
        Assert.Equal(first.Headers["X-Desk-Event-Id"], JsonElement.Parse(first.Body).GetProperty("id").GetGuid().ToString("D"));

        var sent = app.Poster.Calls.Count;
        await app.Dispatcher.DeliverPending(CancellationToken.None);
        Assert.Equal(sent, app.Poster.Calls.Count);

        await app.Events.Unsubscribe(admin, created.Subscription.Id);
        await app.Tickets.Create(admin, new NewTicket("Printer jam", "open", new TicketFields("Office", "low", "incident", "print"), new Dictionary<string, string>()));
        await app.Dispatcher.DeliverPending(CancellationToken.None);
        Assert.Equal(sent, app.Poster.Calls.Count);
    }

    [Fact]
    public async Task A_webhook_url_and_a_non_admin_are_refused()
    {
        await using var app = await TestDesk.Start("desk");
        var admin = await app.ApiActor();
        var hired = await app.Desk.CreateUser(admin, "agent@example.com", "Agent", "agent", Designs.LightForrest);
        var agent = await app.Desk.ActorById(hired.Id) ?? throw new InvalidOperationException("agent missing");
        await Assert.ThrowsAsync<OtaiDeskRejectedException>(() => app.Events.Subscribe(agent, "https://hooks.example/desk", TicketEvents));
        await Assert.ThrowsAsync<OtaiDeskRejectedException>(() => app.Events.Subscribe(admin, "http://hooks.example/desk", TicketEvents));
        await Assert.ThrowsAsync<OtaiDeskRejectedException>(() => app.Events.Subscribe(admin, "https://127.0.0.1/hook", TicketEvents));
        await Assert.ThrowsAsync<OtaiDeskRejectedException>(() => app.Events.Subscribe(admin, "https://169.254.169.254/", TicketEvents));
        await Assert.ThrowsAsync<OtaiDeskRejectedException>(() => app.Events.Subscribe(admin, "http://metadata.google.internal/latest", TicketEvents));
        await Assert.ThrowsAsync<OtaiDeskRejectedException>(() => app.Events.Subscribe(admin, "https://user:pass@hooks.example/desk", TicketEvents));
        await Assert.ThrowsAsync<OtaiDeskRejectedException>(() => app.Events.Subscribe(admin, "https://hooks.example/desk", ["ticket.exploded"]));
        var local = await app.Events.Subscribe(admin, "http://10.4.0.8/hooks", ["ticket.created"]);
        Assert.Equal(64, local.SigningSecret.Length);
    }

    [Fact]
    public async Task Delivery_stops_when_the_host_resolves_to_a_refused_address()
    {
        await using var app = await TestDesk.Start("desk");
        var admin = await app.ApiActor();
        await app.Events.Subscribe(admin, "https://hooks.example/desk", ["ticket.created"]);
        app.Lookup.Address = IPAddress.Loopback;
        await app.Tickets.Create(admin, new NewTicket("VPN drops", "open", new TicketFields("Network", "high", "incident", "vpn"), new Dictionary<string, string>()));
        await app.Dispatcher.DeliverPending(CancellationToken.None);
        Assert.Empty(app.Poster.Calls);
    }

    private static string TypeOf(string body) => JsonElement.Parse(body).GetProperty("type").GetString() ?? "";
}
