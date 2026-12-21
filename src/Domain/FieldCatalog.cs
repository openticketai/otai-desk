namespace OtaiDesk.Domain;

public sealed record FieldType(string ValueKind, string[] Inputs, string[] Views, string PrimaryInput, string PrimaryView);

public sealed record FieldChoice(string Value, string Label);

public static class FieldCatalog
{
    public static readonly FieldType String = new("string", ["text", "textarea"], ["text", "prose"], "text", "text");
    public static readonly FieldType Number = new("number", ["number", "text"], ["number", "text"], "number", "number");
    public static readonly FieldType Boolean = new("boolean", ["checkbox", "select"], ["checkbox", "text"], "checkbox", "checkbox");
    public static readonly FieldType Date = new("date", ["date"], ["date", "text"], "date", "date");
    public static readonly FieldType Time = new("time", ["time"], ["time", "text"], "time", "time");
    public static readonly FieldType Timestamp = new("datetime", ["timestamp"], ["timestamp", "text"], "timestamp", "timestamp");
    public static readonly FieldType Duration = new("duration", ["duration"], ["duration", "text"], "duration", "duration");
    public static readonly FieldType Email = new("email", ["email", "text"], ["email", "text"], "email", "email");
    public static readonly FieldType Password = new("password", ["password"], ["password"], "password", "password");
    public static readonly FieldType Url = new("url", ["url", "text"], ["url", "text"], "url", "url");
    public static readonly FieldType Phone = new("phone", ["tel", "text"], ["tel", "text"], "tel", "tel");
    public static readonly FieldType Location = new("location", ["location"], ["location", "text"], "location", "location");
    public static readonly FieldType City = new("city", ["city"], ["city", "text"], "city", "city");
    public static readonly FieldType State = new("state", ["state"], ["state", "text"], "state", "state");
    public static readonly FieldType Country = new("country", ["country"], ["country", "text"], "country", "country");
    public static readonly FieldType Language = new("language", ["language"], ["language", "text"], "language", "language");
    public static readonly FieldType User = new("user", ["user", "text"], ["user", "text"], "user", "user");
    public static readonly FieldType Select = new("select", ["select"], ["badge", "text"], "select", "badge");
    public static readonly FieldType ConfigurationItem = new("configuration_item", ["configuration_item"], ["text"], "configuration_item", "text");

    public static readonly FieldType[] All =
    [
        String, Number, Boolean, Date, Time, Timestamp, Duration, Email, Password, Url, Phone,
        Location, City, State, Country, Language, User, Select, ConfigurationItem,
    ];

    public static FieldType RequireType(string valueKind)
    {
        foreach (var type in All)
        {
            if (type.ValueKind == valueKind)
            {
                return type;
            }
        }
        throw new OtaiDeskRejectedException($"Unknown attribute kind: {valueKind}");
    }

    public static void RequirePair(string valueKind, string inputKind, string viewKind)
    {
        var type = RequireType(valueKind);
        if (!type.Inputs.Contains(inputKind))
        {
            throw new OtaiDeskRejectedException($"Input {inputKind} is not allowed for {valueKind}");
        }
        if (!type.Views.Contains(viewKind))
        {
            throw new OtaiDeskRejectedException($"View {viewKind} is not allowed for {valueKind}");
        }
    }

    public static IReadOnlyList<FieldChoice> Choices(string inputKind, IReadOnlyList<string>? options)
    {
        if (inputKind == "country")
        {
            return StandardValues.CountryChoices;
        }
        if (inputKind == "language")
        {
            return StandardValues.LanguageChoices;
        }
        var values = inputKind == "select" && (options is null || options.Count == 0) ? ["false", "true"] : options ?? [];
        return values.Select(value => new FieldChoice(value, value)).ToArray();
    }

    public static string? ReadPosted(string inputKind, IReadOnlyList<string?> posted)
    {
        if (inputKind == "checkbox")
        {
            return posted.Contains("true") ? "true" : "false";
        }
        var raw = posted.LastOrDefault(value => !string.IsNullOrWhiteSpace(value))?.Trim() ?? "";
        return raw.Length == 0 ? null : raw;
    }
}
