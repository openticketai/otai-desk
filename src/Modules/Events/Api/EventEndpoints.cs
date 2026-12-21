using System.Text.Json;
using OtaiDesk.Domain;
using OtaiDesk.Modules.Events.Application;
using OtaiDesk.Shared;

namespace OtaiDesk.Modules.Events.Api;

public static class EventEndpoints
{
    public static void Map(IEndpointRouteBuilder api)
    {
        var group = api.MapGroup("/event-subscriptions").RequireAuthorization(Rights.UsersManage);
        group.MapGet("/", async (HttpContext http, EventSubscriptionUseCases events) =>
        {
            var listed = await events.List(ActorClaims.Require(http.User));
            return Results.Ok(listed.Select(Item));
        });
        group.MapPost("/", async (JsonElement body, HttpContext http, EventSubscriptionUseCases events) =>
        {
            var created = await events.Subscribe(ActorClaims.Require(http.User), Text(body, "url"), Names(body));
            return Results.Created($"/api/v1/event-subscriptions/{created.Subscription.Id}", new
            {
                subscription = Item(created.Subscription),
                signing_secret = created.SigningSecret,
            });
        });
        group.MapDelete("/{id:guid}", async (Guid id, HttpContext http, EventSubscriptionUseCases events) =>
        {
            await events.Unsubscribe(ActorClaims.Require(http.User), id);
            return Results.NoContent();
        });
    }

    private static object Item(EventSubscription subscription) => new
    {
        id = subscription.Id,
        url = subscription.Url,
        events = subscription.Events,
        created_at = subscription.CreatedAt,
    };

    private static string Text(JsonElement body, string name) => body.TryGetProperty(name, out var value) ? value.GetString() ?? "" : "";

    private static string[] Names(JsonElement body)
    {
        if (!body.TryGetProperty("events", out var events) || events.ValueKind != JsonValueKind.Array)
        {
            return [];
        }
        return events.EnumerateArray().Select(item => item.GetString() ?? "").ToArray();
    }
}
