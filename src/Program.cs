using OtaiDesk;
using OtaiDesk.Domain;
using OtaiDesk.Modules.Admin;
using OtaiDesk.Modules.Cmdb;
using OtaiDesk.Modules.Events;
using OtaiDesk.Modules.Privacy;
using OtaiDesk.Modules.Search;
using OtaiDesk.Modules.Sla;
using OtaiDesk.Modules.Studio;
using OtaiDesk.Modules.Tickets;
using OtaiDesk.Modules.Views;
using OtaiDesk.Modules.Workflows;
using OtaiDesk.Shared;

IDeskModule[] modules = [new TicketsModule(), new SlaModule(), new CmdbModule(), new ViewsModule(), new StudioModule(), new AdminModule(), new EventsModule(), new WorkflowsModule(), new PrivacyModule(), new SearchModule()];

var settings = OtaiDeskApp.ReadSettings();
var builder = WebApplication.CreateBuilder(args);
builder.AddOtaiDesk(settings, modules);
var app = builder.Build();
await OtaiDeskApp.Seed(app, settings);
app.UseProxyHeaders();
app.UseRequestLocalization();
app.UseStaticFiles();
app.UseAuthentication();
app.UseAuthorization();
app.UseAntiforgery();
app.Use(async (context, next) =>
{
    try
    {
        await next();
    }
    catch (ConnectorUnwiredException ex)
    {
        context.Response.StatusCode = StatusCodes.Status503ServiceUnavailable;
        await context.Response.WriteAsJsonAsync(new { detail = ex.Message });
    }
    catch (OtaiDeskRejectedException ex)
    {
        context.Response.StatusCode = StatusCodes.Status400BadRequest;
        await context.Response.WriteAsJsonAsync(new { detail = ex.Message });
    }
});
app.MapOtaiDeskApi();
app.MapOtaiDeskUi();
app.MapGet("/designs", () => Results.Redirect("/settings"));
app.MapRazorComponents<App>().AddInteractiveServerRenderMode();
app.Run();

public partial class Program;
