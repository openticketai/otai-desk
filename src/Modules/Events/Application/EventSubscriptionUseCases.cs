using System.Security.Cryptography;
using OtaiDesk.Data;
using OtaiDesk.Domain;
using OtaiDesk.Modules.Events.Domain;
using OtaiDesk.Shared;

namespace OtaiDesk.Modules.Events.Application;

public sealed class EventSubscriptionUseCases(IEventSubscriptionStore store, IWebhookLookup lookup, TimeProvider clock, DeskDbGate gate)
{
    public async Task<CreatedEventSubscription> Subscribe(Actor actor, string url, IReadOnlyList<string> events)
    {
        await using var hold = await gate.EnterAsync();
        RequireAdmin(actor);
        var types = DeskEventTypes.Require(events);
        var endpoint = WebhookEndpoint.Parse(url);
        var addresses = endpoint.Literal is null ? await lookup.Resolve(endpoint.Host) : [endpoint.Literal];
        WebhookEndpoint.RequireReachable(endpoint, addresses);
        var secret = RandomNumberGenerator.GetBytes(32);
        var id = Guid.NewGuid();
        var created = clock.GetUtcNow();
        await store.Add(new NewSubscription(id, actor.OrganizationId, endpoint.Url, types, secret, created));
        return new CreatedEventSubscription(new EventSubscription(id, endpoint.Url, types, created), Convert.ToHexString(secret).ToLowerInvariant());
    }

    public async Task<IReadOnlyList<EventSubscription>> List(Actor actor)
    {
        await using var hold = await gate.EnterAsync();
        RequireAdmin(actor);
        return await store.List(actor.OrganizationId);
    }

    public async Task Unsubscribe(Actor actor, Guid id)
    {
        await using var hold = await gate.EnterAsync();
        RequireAdmin(actor);
        await store.Revoke(actor.OrganizationId, id, clock.GetUtcNow());
    }

    private static void RequireAdmin(Actor actor)
    {
        if (!actor.Rights.Contains(Rights.UsersManage))
        {
            throw new OtaiDeskRejectedException("Event subscriptions require users:manage.");
        }
    }
}
