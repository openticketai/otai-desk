using System.Globalization;
using System.Net.Mail;
using System.Text.RegularExpressions;

namespace OtaiDesk.Domain;

public static partial class StandardValues
{
    private static readonly string[] TimeFormats = ["HH:mm", "HH:mm:ss"];
    private static readonly string[] DurationFormats = ["c", "hh\\:mm\\:ss", "h\\:mm\\:ss", "hh\\:mm", "h\\:mm", "d\\.hh\\:mm\\:ss"];
    private static readonly HashSet<string> CountryCodes = LoadCountries();

    public static IReadOnlyList<FieldChoice> CountryChoices =>
        CountryCodes
            .Select(code => new FieldChoice(code, CountryName(code)))
            .OrderBy(choice => choice.Label, StringComparer.CurrentCulture)
            .ToArray();

    public static IReadOnlyList<FieldChoice> LanguageChoices =>
        CultureInfo.GetCultures(CultureTypes.NeutralCultures)
            .Where(culture => culture.Name.Length > 0)
            .Select(culture => new FieldChoice(culture.Name, culture.DisplayName))
            .OrderBy(choice => choice.Label, StringComparer.CurrentCulture)
            .ToArray();

    private static HashSet<string> LoadCountries()
    {
        var codes = new HashSet<string>(StringComparer.Ordinal);
        foreach (var culture in CultureInfo.GetCultures(CultureTypes.SpecificCultures))
        {
            try
            {
                codes.Add(new RegionInfo(culture.Name).TwoLetterISORegionName);
            }
            catch (ArgumentException)
            {
                // This culture has no region.
            }
        }
        return codes;
    }

    public static bool Accepts(string valueKind, string raw, IReadOnlyList<string>? options)
    {
        return valueKind switch
        {
            "string" => true,
            "number" => int.TryParse(raw, out _),
            "boolean" => raw is "true" or "false",
            "date" => DateOnly.TryParseExact(raw, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out _),
            "time" => IsTime(raw),
            "datetime" => DateTime.TryParse(raw, CultureInfo.InvariantCulture, DateTimeStyles.None, out _),
            "duration" => IsDuration(raw),
            "email" => IsEmail(raw),
            "password" => IsPassword(raw),
            "url" => IsUrl(raw),
            "phone" => IsPhone(raw),
            "location" => IsLocation(raw),
            "city" or "state" => IsPlaceName(raw),
            "country" => IsCountry(raw),
            "language" => IsLanguage(raw),
            "user" or "configuration_item" => Guid.TryParse(raw, out _),
            "select" => options is not null && options.Contains(raw),
            _ => false,
        };
    }

    public static string CountryName(string raw)
    {
        var code = raw.Trim().ToUpperInvariant();
        return CountryCodes.Contains(code) ? new RegionInfo(code).DisplayName : raw;
    }

    public static string LanguageName(string raw)
    {
        try
        {
            return CultureInfo.GetCultureInfo(raw.Trim(), true).DisplayName;
        }
        catch (CultureNotFoundException)
        {
            return raw;
        }
    }

    public static bool IsEmail(string raw)
    {
        if (!MailAddress.TryCreate(raw, out var address))
        {
            return false;
        }
        return string.Equals(address.Address, raw.Trim(), StringComparison.OrdinalIgnoreCase) && address.Host.Contains('.');
    }

    public static bool IsUrl(string raw)
    {
        return Uri.TryCreate(raw.Trim(), UriKind.Absolute, out var uri)
            && uri.Scheme is "http" or "https"
            && uri.Host.Length > 0;
    }

    private static bool IsTime(string raw)
    {
        return TimeOnly.TryParseExact(raw, TimeFormats, CultureInfo.InvariantCulture, DateTimeStyles.None, out _);
    }

    private static bool IsDuration(string raw)
    {
        if (TimeSpan.TryParseExact(raw, DurationFormats, CultureInfo.InvariantCulture, TimeSpanStyles.None, out _))
        {
            return true;
        }
        var match = CompactDuration().Match(raw.Trim());
        if (!match.Success)
        {
            return false;
        }
        return match.Groups["d"].Success || match.Groups["h"].Success || match.Groups["m"].Success || match.Groups["s"].Success;
    }

    private static bool IsPassword(string raw)
    {
        if (raw.Length is < 1 or > 256)
        {
            return false;
        }
        foreach (var ch in raw)
        {
            if (char.IsControl(ch))
            {
                return false;
            }
        }
        return true;
    }

    public static bool IsPhone(string raw)
    {
        var value = raw.Trim();
        if (value.Length is < 7 or > 32 || !Phone().IsMatch(value))
        {
            return false;
        }
        var digits = 0;
        foreach (var ch in value)
        {
            if (char.IsDigit(ch))
            {
                digits++;
            }
        }
        return digits is >= 7 and <= 15;
    }

    private static bool IsLocation(string raw)
    {
        var parts = raw.Split(',', 2, StringSplitOptions.TrimEntries);
        if (parts.Length != 2)
        {
            return false;
        }
        if (!double.TryParse(parts[0], NumberStyles.Float, CultureInfo.InvariantCulture, out var latitude))
        {
            return false;
        }
        if (!double.TryParse(parts[1], NumberStyles.Float, CultureInfo.InvariantCulture, out var longitude))
        {
            return false;
        }
        return latitude is >= -90 and <= 90 && longitude is >= -180 and <= 180;
    }

    private static bool IsPlaceName(string raw)
    {
        var value = raw.Trim();
        if (value.Length is < 1 or > 80)
        {
            return false;
        }
        foreach (var ch in value)
        {
            if (char.IsLetterOrDigit(ch) || ch is ' ' or '.' or ',' or '\'' or '-' or '/' or '(' or ')')
            {
                continue;
            }
            return false;
        }
        return true;
    }

    private static bool IsCountry(string raw)
    {
        return CountryCodes.Contains(raw.Trim().ToUpperInvariant());
    }

    private static bool IsLanguage(string raw)
    {
        try
        {
            return CultureInfo.GetCultureInfo(raw.Trim(), true).Name.Length > 0;
        }
        catch (CultureNotFoundException)
        {
            return false;
        }
    }

    [GeneratedRegex(@"^-?(?:(?<d>\d+)\s*d)?\s*(?:(?<h>\d+)\s*h)?\s*(?:(?<m>\d+)\s*m)?\s*(?:(?<s>\d+)\s*s)?$", RegexOptions.IgnoreCase | RegexOptions.CultureInvariant)]
    private static partial Regex CompactDuration();

    [GeneratedRegex(@"^\+?[0-9][0-9\s().-]{5,30}$", RegexOptions.CultureInvariant)]
    private static partial Regex Phone();
}
