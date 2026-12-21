using System.Text.Json;
using Microsoft.AspNetCore.Authentication;
using OtaiDesk.Domain;
using OtaiDesk.Modules.Privacy.Application;
using OtaiDesk.Modules.Privacy.Domain;
using OtaiDesk.Services;
using OtaiDesk.Shared;

namespace OtaiDesk.Modules.Privacy.Api;

public static class PrivacyEndpoints
{
    public static void Map(IEndpointRouteBuilder api)
    {
        api.MapPost("/privacy/me/erasure", async (HttpContext http, PrivacyUseCases privacy) =>
        {
            var actor = ActorClaims.Require(http.User);
            await privacy.EraseOwn(actor, DeskService.ApiActorId);
            await http.SignOutAsync(Microsoft.AspNetCore.Authentication.Cookies.CookieAuthenticationDefaults.AuthenticationScheme);
            return Results.Redirect("/login");
        }).DisableAntiforgery();
        api.MapGet("/privacy/retention", async (HttpContext http, PrivacyUseCases privacy) =>
        {
            var rules = await privacy.Rules(ActorClaims.Require(http.User));
            return Results.Ok(rules.Select(span => new { kind = span.Kind, hours = span.Hours }));
        }).RequireAuthorization(Rights.UsersManage);
        api.MapPut("/privacy/retention", async (JsonElement body, HttpContext http, PrivacyUseCases privacy) =>
        {
            await privacy.SaveRules(ActorClaims.Require(http.User), Spans(body));
            return Results.NoContent();
        }).RequireAuthorization(Rights.UsersManage).DisableAntiforgery();
        api.MapPost("/privacy/ai-chats", async (JsonElement body, HttpContext http, PrivacyUseCases privacy) =>
        {
            await privacy.RecordChat(ActorClaims.Require(http.User), Text(body, "body"));
            return Results.NoContent();
        }).DisableAntiforgery();
    }

    private static IReadOnlyList<RetentionSpan> Spans(JsonElement body)
    {
        if (!body.TryGetProperty("rules", out var rules) || rules.ValueKind != JsonValueKind.Array)
        {
            return [];
        }
        return rules.EnumerateArray().Select(item => new RetentionSpan(Text(item, "kind"), item.TryGetProperty("hours", out var hours) ? hours.GetInt32() : 0)).ToList();
    }

    private static string Text(JsonElement body, string name) => body.TryGetProperty(name, out var value) ? value.GetString() ?? "" : "";
}
