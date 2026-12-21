using System.Globalization;
using System.Net;
using System.Text;
using OtaiDesk.Domain;

namespace OtaiDesk.Ui;

public static class FieldMarkup
{
    public static string Inner(string label, string name, string input, string? value, bool required, IReadOnlyList<string>? options)
    {
        var caption = $"<span>{Encode(label)}</span>";
        var control = Control(name, input, value, required, options);
        return input == "checkbox" ? control + caption : caption + control;
    }

    public static string View(string view, string? value)
    {
        var raw = value ?? "";
        return view switch
        {
            "text" or "number" or "user" or "date" or "time" or "duration" or "city" or "state" or "location" => $"<span>{Encode(raw)}</span>",
            "prose" => $"<span class=\"whitespace-pre-wrap\">{Encode(raw)}</span>",
            "timestamp" => $"<span>{Encode(Timestamp(raw))}</span>",
            "email" => LinkOrText("mailto:", raw, StandardValues.IsEmail(raw)),
            "url" => LinkOrText("", raw, StandardValues.IsUrl(raw)),
            "tel" => LinkOrText("tel:", raw, StandardValues.IsPhone(raw)),
            "password" => raw.Length == 0 ? "<span></span>" : "<span>••••••••</span>",
            "country" => $"<span>{Encode(StandardValues.CountryName(raw))}</span>",
            "language" => $"<span>{Encode(StandardValues.LanguageName(raw))}</span>",
            "badge" => $"<otai-badge color=\"neutral\" variant=\"soft\" size=\"sm\">{Encode(raw)}</otai-badge>",
            "checkbox" => $"<otai-checkbox-field disabled{(raw == "true" ? " checked" : "")}></otai-checkbox-field>",
            _ => throw new OtaiDeskRejectedException($"Unknown view: {view}"),
        };
    }

    private static string Control(string name, string input, string? value, bool required, IReadOnlyList<string>? options)
    {
        var requiredAttribute = required && input != "checkbox" ? " required" : "";
        return input switch
        {
            "text" or "user" or "duration" or "location" or "city" or "state" => Box(name, "text", value, requiredAttribute, null),
            "email" => Box(name, "email", value, requiredAttribute, null),
            "password" => Box(name, "password", value, requiredAttribute, "off"),
            "number" => Box(name, "number", value, requiredAttribute, null),
            "date" => Box(name, "date", value, requiredAttribute, null),
            "time" => Box(name, "time", value, requiredAttribute, null),
            "timestamp" => Box(name, "datetime-local", TimestampInput(value), requiredAttribute, null),
            "url" => Box(name, "url", value, requiredAttribute, null),
            "tel" => Box(name, "tel", value, requiredAttribute, null),
            "textarea" => $"<otai-textarea name=\"{Encode(name)}\"{requiredAttribute} value=\"{Encode(value)}\"></otai-textarea>",
            "checkbox" => $"<otai-checkbox-field name=\"{Encode(name)}\" value=\"true\"{(value == "true" ? " checked" : "")}></otai-checkbox-field>",
            "select" or "country" or "language" => Select(name, value, requiredAttribute, FieldCatalog.Choices(input, options)),
            _ => throw new OtaiDeskRejectedException($"Unknown input: {input}"),
        };
    }

    private static string LinkOrText(string prefix, string raw, bool linked)
    {
        if (!linked)
        {
            return $"<span>{Encode(raw)}</span>";
        }
        var href = prefix.Length == 0 ? raw.Trim() : prefix + raw.Trim();
        return $"<a href=\"{Encode(href)}\">{Encode(raw.Trim())}</a>";
    }

    private static string Box(string name, string type, string? value, string requiredAttribute, string? autoComplete)
    {
        var complete = autoComplete is null ? "" : $" autocomplete=\"{autoComplete}\"";
        return $"<otai-text-input-field type=\"{type}\" name=\"{Encode(name)}\" value=\"{Encode(value)}\"{requiredAttribute}{complete}></otai-text-input-field>";
    }

    private static string Select(string name, string? value, string requiredAttribute, IReadOnlyList<FieldChoice> options)
    {
        var markup = new StringBuilder();
        markup.Append(CultureInfo.InvariantCulture, $"<otai-select name=\"{Encode(name)}\"{requiredAttribute} value=\"{Encode(value)}\">");
        markup.Append("<option value=\"\"></option>");
        foreach (var option in options)
        {
            markup.Append(CultureInfo.InvariantCulture, $"<option value=\"{Encode(option.Value)}\">{Encode(option.Label)}</option>");
        }
        markup.Append("</otai-select>");
        return markup.ToString();
    }

    private static string? TimestampInput(string? value)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            return value;
        }
        return DateTime.TryParse(value, CultureInfo.InvariantCulture, DateTimeStyles.None, out var parsed)
            ? parsed.ToString("yyyy-MM-ddTHH:mm", CultureInfo.InvariantCulture)
            : value;
    }

    private static string Timestamp(string value)
    {
        return DateTime.TryParse(value, CultureInfo.InvariantCulture, DateTimeStyles.None, out var parsed)
            ? parsed.ToString("yyyy-MM-dd HH:mm", CultureInfo.InvariantCulture)
            : value;
    }

    private static string Encode(string? value) => WebUtility.HtmlEncode(value ?? "");
}
