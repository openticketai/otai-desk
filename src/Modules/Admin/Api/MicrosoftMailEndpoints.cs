using OtaiDesk.Domain;
using OtaiDesk.Modules.Admin.Application;
using OtaiDesk.Shared;

namespace OtaiDesk.Modules.Admin.Api;

public static class MicrosoftMailEndpoints
{
    public static void Map(IEndpointRouteBuilder app)
    {
        app.MapGet("/admin/email/microsoft/callback", async (HttpContext http, string? code, string? state, string? error, MicrosoftMailUseCases mail) =>
        {
            if (!string.IsNullOrEmpty(error) || string.IsNullOrEmpty(code) || string.IsNullOrEmpty(state))
            {
                return Results.Redirect("/admin/email?microsoft=failed");
            }
            try
            {
                await mail.Finish(ActorClaims.Require(http.User), code, state);
                return Results.Redirect("/admin/email");
            }
            catch (OtaiDeskRejectedException)
            {
                return Results.Redirect("/admin/email?microsoft=failed");
            }
        }).RequireAuthorization(Rights.UsersManage);
    }
}
