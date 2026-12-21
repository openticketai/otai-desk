using System.Security.Claims;
using System.Text.Encodings.Web;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.HttpOverrides;
using Microsoft.AspNetCore.Localization;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using OtaiDesk.Cache;
using OtaiDesk.Data;
using OtaiDesk.Domain;
using OtaiDesk.Localization;
using OtaiDesk.Modules.Admin.Api;
using OtaiDesk.Modules.Admin.Application;
using OtaiDesk.Services;
using OtaiDesk.Shared;
using StackExchange.Redis;

namespace OtaiDesk;

public sealed record OtaiDeskSettings(
    string DatabaseUrl,
    string SecretKey,
    string ApiToken,
    string TicketProvider,
    bool SeedDemo,
    string OidcAuthority,
    string OidcClientId,
    string OidcClientSecret,
    string ErasureDir,
    string ValkeyUrl,
    string MeiliUrl,
    string MeiliKey);

public sealed class ApiTokenHandler(IOptionsMonitor<AuthenticationSchemeOptions> options, ILoggerFactory logger, UrlEncoder encoder)
    : AuthenticationHandler<AuthenticationSchemeOptions>(options, logger, encoder)
{
    protected override async Task<AuthenticateResult> HandleAuthenticateAsync()
    {
        var header = Request.Headers.Authorization.ToString();
        if (!header.StartsWith("Bearer ", StringComparison.Ordinal))
        {
            return AuthenticateResult.NoResult();
        }
        var settings = Context.RequestServices.GetRequiredService<OtaiDeskSettings>();
        var token = header["Bearer ".Length..].Trim();
        if (!string.Equals(token, settings.ApiToken, StringComparison.Ordinal))
        {
            return AuthenticateResult.Fail("API token rejected");
        }
        var actor = await Context.RequestServices.GetRequiredService<DeskService>().ActorById(DeskService.ApiActorId);
        if (actor is null)
        {
            return AuthenticateResult.Fail("API actor is missing");
        }
        return AuthenticateResult.Success(new AuthenticationTicket(ActorClaims.Principal(actor), Scheme.Name));
    }
}

public static class OtaiDeskApp
{
    public static OtaiDeskSettings ReadSettings()
    {
        var database = Required("DATABASE_URL");
        var secret = Required("OTAI_DESK_SECRET_KEY");
        var token = Required("OTAI_DESK_API_TOKEN");
        if (token.Length < 16)
        {
            throw new InvalidOperationException("OTAI_DESK_API_TOKEN must be at least 16 characters");
        }
        var provider = Providers.Require(Environment.GetEnvironmentVariable("OTAI_DESK_TICKET_PROVIDER"));
        var seed = string.Equals(Environment.GetEnvironmentVariable("OTAI_DESK_SEED_DEMO"), "true", StringComparison.OrdinalIgnoreCase);
        var authority = Required("OTAI_DESK_OIDC_AUTHORITY");
        var clientId = Required("OTAI_DESK_OIDC_CLIENT_ID");
        var clientSecret = Required("OTAI_DESK_OIDC_CLIENT_SECRET");
        var erasure = Required("OTAI_DESK_ERASURE_DIR");
        var valkey = Required("VALKEY_URL");
        var meili = Required("MEILI_URL");
        var meiliKey = Required("MEILI_MASTER_KEY");
        if (meiliKey.Length < 16)
        {
            throw new InvalidOperationException("MEILI_MASTER_KEY must be at least 16 characters");
        }
        return new OtaiDeskSettings(database, secret, token, provider, seed, authority, clientId, clientSecret, erasure, valkey, meili, meiliKey);
    }

    public static void AddOtaiDesk(this WebApplicationBuilder builder, OtaiDeskSettings settings, IReadOnlyList<IDeskModule> modules)
    {
        builder.Services.AddSingleton(settings);
        builder.Services.AddSingleton(TimeProvider.System);
        builder.Services.AddSingleton(new TicketProvider(settings.TicketProvider));
        builder.Services.AddSingleton<IConnectionMultiplexer>(_ => ConnectValkey(settings.ValkeyUrl));
        builder.Services.AddSingleton<ValkeyDesk>();
        builder.Services.AddSingleton<IDeskCache>(provider => provider.GetRequiredService<ValkeyDesk>());
        builder.Services.AddSingleton<IWorkSignal>(provider => provider.GetRequiredService<ValkeyDesk>());
        builder.Services.AddDbContext<OtaiDeskDb>(options => UseDatabase(options, settings.DatabaseUrl));
        builder.Services.AddScoped<DeskDbGate>();
        builder.Services.AddScoped<DeskService>();
        builder.Services.AddSingleton<IDeskEnvironment, HostDeskEnvironment>();
        builder.Services.AddScoped<DevExamples>();
        foreach (var module in modules)
        {
            builder.Services.AddSingleton(module);
            module.AddServices(builder.Services);
        }
        var auth = builder.Services.AddAuthentication(options => options.DefaultScheme = "smart")
            .AddCookie(Microsoft.AspNetCore.Authentication.Cookies.CookieAuthenticationDefaults.AuthenticationScheme, options =>
            {
                options.LoginPath = "/login";
                options.Cookie.Name = "line";
                options.Cookie.HttpOnly = true;
                options.Cookie.SameSite = SameSiteMode.Lax;
            })
            .AddScheme<AuthenticationSchemeOptions, ApiTokenHandler>("api-token", _ => { });
        OidcLogin.Add(auth, settings).AddPolicyScheme("smart", "smart", options =>
        {
            options.ForwardDefaultSelector = context =>
            {
                var header = context.Request.Headers.Authorization.ToString();
                if (header.StartsWith("Bearer ", StringComparison.Ordinal))
                {
                    return "api-token";
                }
                return Microsoft.AspNetCore.Authentication.Cookies.CookieAuthenticationDefaults.AuthenticationScheme;
            };
        });
        builder.Services.AddAuthorization(options =>
        {
            options.FallbackPolicy = new Microsoft.AspNetCore.Authorization.AuthorizationPolicyBuilder().RequireAuthenticatedUser().Build();
            foreach (var right in Rights.All)
            {
                options.AddPolicy(right, policy => policy.RequireClaim("right", right));
            }
        });
        builder.Services.AddCascadingAuthenticationState();
        DeskCulture.Add(builder.Services);
        builder.Services.AddRazorComponents().AddInteractiveServerComponents();
    }

    public static void UseProxyHeaders(this WebApplication app)
    {
        if (!string.Equals(Environment.GetEnvironmentVariable("ASPNETCORE_FORWARDEDHEADERS_ENABLED"), "true", StringComparison.OrdinalIgnoreCase))
        {
            return;
        }
        var forwarded = new ForwardedHeadersOptions
        {
            ForwardedHeaders = ForwardedHeaders.XForwardedFor | ForwardedHeaders.XForwardedProto | ForwardedHeaders.XForwardedHost,
        };
        forwarded.KnownIPNetworks.Clear();
        forwarded.KnownProxies.Clear();
        app.UseForwardedHeaders(forwarded);
    }

    public static async Task Seed(WebApplication app, OtaiDeskSettings settings)
    {
        await using var scope = app.Services.CreateAsyncScope();
        var db = scope.ServiceProvider.GetRequiredService<OtaiDeskDb>();
        await db.Database.EnsureCreatedAsync();
        await scope.ServiceProvider.GetRequiredService<DeskService>().EnsureSeed(settings.SeedDemo);
        foreach (var module in scope.ServiceProvider.GetServices<IDeskModule>())
        {
            await module.Seed(scope.ServiceProvider, settings.SeedDemo);
        }
        var database = scope.ServiceProvider.GetRequiredService<OtaiDeskDb>();
        await scope.ServiceProvider.GetRequiredService<WordingShare>().Refresh(async () => await database.TextOverrides.AsNoTracking().ToListAsync());
    }

    public static void MapOtaiDeskApi(this WebApplication app)
    {
        app.MapGet("/health", async (IDeskCache cache) =>
        {
            await cache.Ping();
            return Results.Ok(new { status = "ok" });
        }).AllowAnonymous();
        var api = app.MapGroup("/api/v1");
        api.MapGet("/me", (ClaimsPrincipal user) => ActorJson(user)).RequireAuthorization();
        foreach (var module in app.Services.GetServices<IDeskModule>())
        {
            module.MapEndpoints(api);
        }
    }

    public static void MapOtaiDeskUi(this WebApplication app)
    {
        app.MapPost("/login/backup", async (HttpContext http, AdminUseCases admin, DeskService desk, string username, string password, string? returnUrl) =>
        {
            if (!await admin.BackupPasswordMatches(DeskService.DefaultOrgId, username, password))
            {
                return Results.Redirect("/login/backup?error=" + Uri.EscapeDataString("Sign-in rejected."));
            }
            var actor = await desk.BackupAdmin();
            await http.SignInAsync(Microsoft.AspNetCore.Authentication.Cookies.CookieAuthenticationDefaults.AuthenticationScheme, ActorClaims.Principal(actor));
            return Results.Redirect(Local(returnUrl));
        }).AllowAnonymous().DisableAntiforgery();
        app.MapGet("/login", (string? returnUrl) => Results.Challenge(
            new AuthenticationProperties { RedirectUri = Local(returnUrl) },
            [Microsoft.AspNetCore.Authentication.OpenIdConnect.OpenIdConnectDefaults.AuthenticationScheme])).AllowAnonymous();
        app.MapPost("/logout", async (HttpContext http) =>
        {
            var session = await http.AuthenticateAsync(Microsoft.AspNetCore.Authentication.Cookies.CookieAuthenticationDefaults.AuthenticationScheme);
            var properties = new AuthenticationProperties { RedirectUri = "/" };
            var idToken = session.Properties?.GetTokenValue("id_token");
            if (!string.IsNullOrEmpty(idToken))
            {
                properties.StoreTokens([new AuthenticationToken { Name = "id_token", Value = idToken }]);
            }
            return Results.SignOut(
                properties,
                [Microsoft.AspNetCore.Authentication.Cookies.CookieAuthenticationDefaults.AuthenticationScheme, Microsoft.AspNetCore.Authentication.OpenIdConnect.OpenIdConnectDefaults.AuthenticationScheme]);
        }).AllowAnonymous().DisableAntiforgery();
        app.MapGet("/session/design/refresh", async (HttpContext http, DeskService desk) =>
        {
            var actor = ActorClaims.Require(http.User);
            await RefreshSession(http, desk, actor);
            return Results.Redirect("/settings");
        });
        app.MapPost("/session/design", async (HttpContext http, DeskService desk, string designId) =>
        {
            try
            {
                var actor = ActorClaims.Require(http.User);
                await desk.SelectDesign(actor, designId);
                await RefreshSession(http, desk, actor);
                return Results.Redirect("/settings");
            }
            catch (Exception ex) when (ex is OtaiDeskRejectedException or ConnectorUnwiredException)
            {
                return Results.Redirect("/settings?error=" + Uri.EscapeDataString(ex.Message));
            }
        }).DisableAntiforgery();
        app.MapPost("/session/design/create", async (HttpContext http, DeskService desk, string name, string bg, string surface, string border, string text, string textDim, string accent, string radius, string space) =>
        {
            try
            {
                var actor = ActorClaims.Require(http.User);
                var created = await desk.CreateDesign(actor, name, DesignColors.Parse(bg, surface, border, text, textDim, accent, radius, space));
                await desk.SelectDesign(actor, created.Id);
                await RefreshSession(http, desk, actor);
                return Results.Redirect("/settings");
            }
            catch (Exception ex) when (ex is OtaiDeskRejectedException or ConnectorUnwiredException)
            {
                return Results.Redirect("/settings?error=" + Uri.EscapeDataString(ex.Message));
            }
        }).DisableAntiforgery();
        app.MapPost("/session/profile", async (HttpContext http, DeskService desk) =>
        {
            try
            {
                var actor = ActorClaims.Require(http.User);
                var form = await http.Request.ReadFormAsync();
                await desk.UpdateOwnProfile(
                    actor,
                    Posted(form, "firstName"),
                    Posted(form, "lastName"),
                    Posted(form, "email"));
                await RefreshSession(http, desk, actor);
                return Results.Redirect("/settings");
            }
            catch (Exception ex) when (ex is OtaiDeskRejectedException or ConnectorUnwiredException)
            {
                return Results.Redirect("/settings?error=" + Uri.EscapeDataString(ex.Message));
            }
        }).DisableAntiforgery();
        app.MapPost("/session/password", (HttpContext http, DeskService desk) =>
        {
            try
            {
                var actor = ActorClaims.Require(http.User);
                var properties = new AuthenticationProperties { RedirectUri = "/settings" };
                properties.Items[ProfilePassword.Item] = desk.BeginPasswordChange(actor);
                return Results.Challenge(properties, [Microsoft.AspNetCore.Authentication.OpenIdConnect.OpenIdConnectDefaults.AuthenticationScheme]);
            }
            catch (OtaiDeskRejectedException ex)
            {
                return Results.Redirect("/settings?error=" + Uri.EscapeDataString(ex.Message));
            }
        }).DisableAntiforgery();
        app.MapPost("/session/culture", (HttpContext http, string culture, string? returnUrl) =>
        {
            if (!DeskCulture.Allows(culture))
            {
                return Results.BadRequest();
            }
            http.Response.Cookies.Append(
                CookieRequestCultureProvider.DefaultCookieName,
                CookieRequestCultureProvider.MakeCookieValue(new RequestCulture(culture)),
                new CookieOptions
                {
                    Expires = DateTimeOffset.UtcNow.AddYears(1),
                    IsEssential = true,
                    HttpOnly = true,
                    Path = "/",
                    SameSite = SameSiteMode.Lax,
                    Secure = http.Request.IsHttps,
                });
            return Results.Redirect(Local(returnUrl));
        }).DisableAntiforgery();
        MicrosoftMailEndpoints.Map(app);
    }

    private static async Task RefreshSession(HttpContext http, DeskService desk, Actor actor)
    {
        var refreshed = await desk.ActorById(actor.Id) ?? actor;
        await http.SignInAsync(Microsoft.AspNetCore.Authentication.Cookies.CookieAuthenticationDefaults.AuthenticationScheme, ActorClaims.Principal(refreshed));
    }

    private static string? Posted(IFormCollection form, string name)
    {
        return form.ContainsKey(name) ? form[name].ToString() : null;
    }

    private static string Local(string? returnUrl)
    {
        if (string.IsNullOrEmpty(returnUrl) || !returnUrl.StartsWith('/') || returnUrl.StartsWith("//", StringComparison.Ordinal) || returnUrl.Contains('\\', StringComparison.Ordinal))
        {
            return "/";
        }
        return returnUrl;
    }

    private static ConnectionMultiplexer ConnectValkey(string url)
    {
        var options = ConfigurationOptions.Parse(url);
        options.AbortOnConnectFail = true;
        return ConnectionMultiplexer.Connect(options);
    }

    private static void UseDatabase(DbContextOptionsBuilder options, string url)
    {
        if (url.StartsWith("sqlite:", StringComparison.Ordinal))
        {
            options.UseSqlite(url["sqlite:".Length..]);
            return;
        }
        options.UseNpgsql(ToNpgsql(url));
    }

    public static string ToNpgsql(string url)
    {
        if (!url.Contains("://", StringComparison.Ordinal))
        {
            return url;
        }
        var normalized = url.Replace("postgresql+asyncpg://", "postgresql://", StringComparison.Ordinal);
        var uri = new Uri(normalized);
        var parts = uri.UserInfo.Split(':', 2);
        return $"Host={uri.Host};Port={uri.Port};Database={uri.AbsolutePath.Trim('/')};Username={Uri.UnescapeDataString(parts[0])};Password={Uri.UnescapeDataString(parts[1])}";
    }

    private static string Required(string name)
    {
        var value = Environment.GetEnvironmentVariable(name);
        if (string.IsNullOrWhiteSpace(value))
        {
            throw new InvalidOperationException($"{name} is required");
        }
        return value;
    }

    private static object ActorJson(ClaimsPrincipal user)
    {
        var actor = ActorClaims.Require(user);
        return new { id = actor.Id, email = actor.Email, display_name = actor.DisplayName, design_id = actor.DesignId, rights = actor.Rights.Order() };
    }
}
