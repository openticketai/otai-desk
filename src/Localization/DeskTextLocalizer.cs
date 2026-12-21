using System.Globalization;
using System.Security.Claims;
using Microsoft.AspNetCore.Components.Authorization;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Localization;
using OtaiDesk.Data;
using OtaiDesk.Shared;

namespace OtaiDesk.Localization;

public interface IWordingScope
{
    Guid? OrganizationId { get; }
}

public sealed class ActorWordingScope : IWordingScope, IDisposable
{
    private readonly AuthenticationStateProvider auth;
    private readonly Lock gate = new();
    private Guid? organizationId;

    public ActorWordingScope(AuthenticationStateProvider auth)
    {
        this.auth = auth;
        auth.AuthenticationStateChanged += OnChanged;
        var state = auth.GetAuthenticationStateAsync();
        if (state.IsCompletedSuccessfully)
        {
            Store(state.Result.User);
        }
    }

    public Guid? OrganizationId
    {
        get
        {
            lock (gate)
            {
                return organizationId;
            }
        }
    }

    public void Dispose() => auth.AuthenticationStateChanged -= OnChanged;

    private void OnChanged(Task<AuthenticationState> state)
    {
        if (state.IsCompletedSuccessfully)
        {
            Store(state.Result.User);
        }
    }

    private void Store(ClaimsPrincipal user)
    {
        var organization = ActorClaims.FromPrincipal(user)?.OrganizationId;
        lock (gate)
        {
            organizationId = organization;
        }
    }
}

public sealed class DeskTextLocalizer(
    WordingCache cache,
    IServiceScopeFactory scopes,
    IWordingScope wordingScope,
    IStringLocalizerFactory factory) : IStringLocalizer<DeskText>
{
    private readonly IStringLocalizer resources = factory.Create(typeof(DeskText));

    public LocalizedString this[string name] => Text(name, []);

    public LocalizedString this[string name, params object[] arguments] => Text(name, arguments);

    public IEnumerable<LocalizedString> GetAllStrings(bool includeParentCultures) => resources.GetAllStrings(includeParentCultures);

    private LocalizedString Text(string name, object[] arguments)
    {
        var culture = CultureInfo.CurrentUICulture;
        var language = culture.TwoLetterISOLanguageName;
        var organization = wordingScope.OrganizationId;
        string? replacement = null;
        if (organization is Guid organizationId && language is "en" or "de")
        {
            EnsureLoaded();
            replacement = cache.Find(organizationId, language, name);
        }
        var text = WordingLookup.Resolve(name, culture, replacement);
        var value = arguments.Length == 0 ? text.Value : string.Format(culture, text.Value, arguments);
        return new LocalizedString(name, value, resourceNotFound: !text.Found);
    }

    private void EnsureLoaded()
    {
        if (cache.Loaded)
        {
            return;
        }
        using var scope = scopes.CreateScope();
        var database = scope.ServiceProvider.GetRequiredService<OtaiDeskDb>();
        cache.Load(database.TextOverrides.AsNoTracking().ToList());
    }
}
