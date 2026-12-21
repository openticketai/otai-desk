using System.Globalization;
using Microsoft.AspNetCore.Localization;
using Microsoft.Extensions.Localization;

namespace OtaiDesk.Localization;

public static class DeskCulture
{
    public static readonly string[] Switcher = ["en", "de"];

    private static readonly string[] CultureNames = ["en", "en-US", "de", "de-DE"];

    public static void Add(IServiceCollection services)
    {
        services.AddLocalization();
        services.AddSingleton<WordingCache>();
        services.AddSingleton<WordingShare>();
        services.AddHostedService<WordingRefreshWorker>();
        services.AddScoped<IWordingScope, ActorWordingScope>();
        services.AddScoped<IStringLocalizer<DeskText>, DeskTextLocalizer>();
        var supported = CultureNames.Select(static name => new CultureInfo(name)).ToList();
        services.Configure<RequestLocalizationOptions>(options =>
        {
            options.DefaultRequestCulture = new RequestCulture("en");
            options.SupportedCultures = supported;
            options.SupportedUICultures = supported;
            options.RequestCultureProviders = [new CookieRequestCultureProvider(), new AcceptLanguageHeaderRequestCultureProvider()];
            options.FallBackToParentCultures = true;
            options.FallBackToParentUICultures = true;
        });
    }

    public static bool Allows(string culture) => Switcher.Contains(culture);
}
