using System.Security.Claims;
using OtaiDesk.Modules.Search.Application;
using OtaiDesk.Shared;

namespace OtaiDesk.Modules.Search.Api;

public static class SearchEndpoints
{
    public static void Map(IEndpointRouteBuilder api)
    {
        api.MapGet("/search", async (string q, ClaimsPrincipal user, SearchUseCases search) =>
        {
            var hits = await search.Find(ActorClaims.Require(user), q);
            return Results.Ok(hits.Select(hit => new { kind = hit.Kind, title = hit.Title, href = hit.Href, snippet = hit.Snippet }));
        }).RequireAuthorization();
    }
}
