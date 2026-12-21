using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authentication.OpenIdConnect;
using OtaiDesk.Domain;
using OtaiDesk.Services;
using OtaiDesk.Shared;

namespace OtaiDesk;

public static class OidcLogin
{
    public const string CallbackPath = "/signin-oidc";
    public const string SignedOutCallbackPath = "/signout-callback-oidc";

    public static AuthenticationBuilder Add(AuthenticationBuilder auth, OtaiDeskSettings settings)
    {
        return auth.AddOpenIdConnect(OpenIdConnectDefaults.AuthenticationScheme, options =>
        {
            options.Authority = settings.OidcAuthority;
            var metadata = Environment.GetEnvironmentVariable("OTAI_DESK_OIDC_METADATA_ADDRESS");
            if (!string.IsNullOrWhiteSpace(metadata))
            {
                options.MetadataAddress = metadata;
            }
            options.RequireHttpsMetadata = RequireHttpsMetadata(settings.OidcAuthority, metadata);
            options.ClientId = settings.OidcClientId;
            options.ClientSecret = settings.OidcClientSecret;
            options.CallbackPath = CallbackPath;
            options.SignedOutCallbackPath = SignedOutCallbackPath;
            options.ResponseType = "code";
            options.UsePkce = true;
            options.SaveTokens = true;
            options.GetClaimsFromUserInfoEndpoint = true;
            options.MapInboundClaims = false;
            options.SignInScheme = CookieAuthenticationDefaults.AuthenticationScheme;
            options.CorrelationCookie.SameSite = SameSiteMode.Lax;
            options.CorrelationCookie.SecurePolicy = CookieSecurePolicy.SameAsRequest;
            options.NonceCookie.SameSite = SameSiteMode.Lax;
            options.NonceCookie.SecurePolicy = CookieSecurePolicy.SameAsRequest;
            options.Scope.Add("email");
            options.TokenValidationParameters.NameClaimType = "name";
            options.Events.OnTokenValidated = AcceptPerson;
            options.Events.OnRedirectToIdentityProvider = SendPasswordAction;
            options.Events.OnRemoteFailure = SendToBackupSignIn;
        });
    }

    public static bool RequireHttpsMetadata(string authority, string? metadata)
    {
        var address = string.IsNullOrWhiteSpace(metadata) ? authority : metadata;
        return address.StartsWith("https://", StringComparison.Ordinal);
    }

    private static Task SendToBackupSignIn(RemoteFailureContext context)
    {
        context.HandleResponse();
        context.Response.Redirect("/login/backup?error=" + Uri.EscapeDataString("OpenID Connect is unavailable"));
        return Task.CompletedTask;
    }

    private static Task SendPasswordAction(RedirectContext context)
    {
        if (context.Properties.Items.TryGetValue(ProfilePassword.Item, out var action) && !string.IsNullOrEmpty(action))
        {
            context.ProtocolMessage.SetParameter(ProfilePassword.Item, action);
        }
        return Task.CompletedTask;
    }

    private static async Task AcceptPerson(TokenValidatedContext context)
    {
        var principal = context.Principal;
        if (principal is null)
        {
            context.Fail("The OpenID Connect token has no person");
            return;
        }
        var subject = Claim(principal, "sub");
        var email = Claim(principal, "email") ?? Claim(principal, "preferred_username");
        var name = Claim(principal, "name") ?? email;
        if (subject is null || email is null || name is null)
        {
            context.Fail("The OpenID Connect token has no subject, email, or name");
            return;
        }
        var desk = context.HttpContext.RequestServices.GetRequiredService<DeskService>();
        try
        {
            var actor = await desk.PersonFromOidc(subject, email, name);
            context.Principal = ActorClaims.Principal(actor);
        }
        catch (OtaiDeskRejectedException ex)
        {
            context.Fail(ex.Message);
        }
    }

    private static string? Claim(ClaimsPrincipal principal, string type)
    {
        var value = principal.FindFirst(type)?.Value?.Trim();
        return string.IsNullOrEmpty(value) ? null : value;
    }
}
