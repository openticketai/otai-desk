using System.Globalization;
using System.Text.RegularExpressions;

namespace OtaiDesk.Domain;

public static class Rights
{
    public const string TicketsRead = "tickets:read";
    public const string TicketsWrite = "tickets:write";
    public const string AttributesManage = "attributes:manage";
    public const string UsersManage = "users:manage";
    public const string ProfileFirstName = "profile:first-name";
    public const string ProfileLastName = "profile:last-name";
    public const string ProfileEmail = "profile:email";
    public const string ProfilePassword = "profile:password";
    public const string ScreenDashboard = "screen:dashboard";
    public const string ScreenTickets = "screen:tickets";
    public const string ScreenUsers = "screen:users";
    public const string ScreenOrganization = "screen:organization";
    public const string ScreenAttributes = "screen:attributes";
    public const string ScreenPackages = "screen:packages";
    public const string ScreenWording = "screen:wording";
    public const string ScreenAccess = "screen:access";
    public const string ScreenEmail = "screen:email";
    public const string ScreenNotifications = "screen:notifications";
    public const string ScreenTicketSettings = "screen:ticket-settings";
    public const string ScreenAuth = "screen:auth";
    public const string ScreenBackups = "screen:backups";
    public const string ScreenUpdates = "screen:updates";
    public const string ScreenRetention = "screen:retention";
    public const string ScreenStudio = "screen:studio";
    public const string ScreenKnowledge = "screen:knowledge";
    public const string ScreenSla = "screen:sla";
    public const string ScreenCmdb = "screen:cmdb";
    public const string ScreenSettings = "screen:settings";
    public const string FaqRead = "faq:read";
    public const string FaqCreate = "faq:create";
    public const string FaqEdit = "faq:edit";

    public static readonly string[] Profile = [ProfileFirstName, ProfileLastName, ProfileEmail, ProfilePassword];

    public static readonly PrivilegeSpec[] Catalog;
    public static readonly string[] All;
    public static readonly IReadOnlyDictionary<string, string> Descriptions;
    public static readonly IReadOnlyDictionary<string, string[]> ByRole;

    static Rights()
    {
        Catalog = PrivilegeCatalog.BuiltIn();
        All = Catalog.Select(item => item.Name).ToArray();
        Descriptions = Catalog.ToDictionary(item => item.Name, item => item.Description);
        var work = WorkRights();
        ByRole = new Dictionary<string, string[]>
        {
            ["admin"] = All,
            ["agent"] = work,
            ["employee"] = work,
        };
    }

    public static bool IsBuiltIn(string name) => Descriptions.ContainsKey(name) || PrivilegeCatalog.IsAttribute(name);

    private static string[] WorkRights()
    {
        var names = new List<string>
        {
            TicketsRead,
            TicketsWrite,
            ScreenDashboard,
            ScreenTickets,
            ScreenStudio,
            ScreenSettings,
            ScreenKnowledge,
            ScreenCmdb,
            FaqRead,
            FaqCreate,
            FaqEdit,
        };
        names.AddRange(Profile);
        names.AddRange(Catalog.Where(AttributeForWork).Select(item => item.Name));
        return names.ToArray();
    }

    private static bool AttributeForWork(PrivilegeSpec item) =>
        item.Name.StartsWith("ticket:", StringComparison.Ordinal)
        || item.Name.StartsWith("cmdb:name:", StringComparison.Ordinal)
        || item.Name.StartsWith("cmdb:number:", StringComparison.Ordinal);
}

public static class ProfilePassword
{
    public const string Action = "UPDATE_PASSWORD";
    public const string Item = "kc_action";
}

public static class Providers
{
    public static readonly string[] All = ["desk", "otobo", "znuny", "zammad"];

    public static string Require(string? raw)
    {
        var name = raw?.Trim();
        if (string.IsNullOrEmpty(name))
        {
            return "desk";
        }
        if (!All.Contains(name))
        {
            throw new OtaiDeskRejectedException($"Unknown ticket provider: {name}");
        }
        return name;
    }
}

public static class Designs
{
    public const string LightForrest = "light-forrest";
    public const string DarkForrest = "dark-forrest";
    public const string DarkOtai = "dark-otai";

    public static readonly string[] BuiltIn = [LightForrest, DarkForrest, DarkOtai];

    public static bool IsBuiltIn(string id) => BuiltIn.Contains(id);
}

public sealed record DesignColors(string Bg, string Surface, string Border, string Text, string TextDim, string Accent, string Radius, string Space)
{
    private static readonly Regex Hex = new("^#[0-9a-fA-F]{6}$", RegexOptions.CultureInvariant);
    private static readonly Regex Length = new("^(0|[0-9]+(\\.[0-9]+)?)(rem|px)$", RegexOptions.CultureInvariant);

    public static DesignColors Parse(string bg, string surface, string border, string text, string textDim, string accent, string radius, string space)
    {
        return new DesignColors(
            HexOf(bg),
            HexOf(surface),
            HexOf(border),
            HexOf(text),
            HexOf(textDim),
            HexOf(accent),
            LengthOf(radius, "rounding", 0, 2),
            LengthOf(space, "distance", 0.125, 0.5));
    }

    public static DesignColors LightForrest { get; } = Parse("#f3f6f1", "#ffffff", "#c5d1c0", "#1c2b1f", "#5c6b5e", "#2a6249", "0.5rem", "0.25rem");

    public static DesignColors DarkForrest { get; } = Parse("#121a14", "#1c2820", "#2e4034", "#e7f0e6", "#a8bba8", "#7dba8a", "0.5rem", "0.25rem");

    public static DesignColors DarkOtai { get; } = Parse("#0f0814", "#1d1023", "#3c2249", "#f2f0f5", "#c9b0d9", "#1fd5ff", "0.5rem", "0.25rem");

    private static string HexOf(string raw)
    {
        var value = raw.Trim();
        if (!Hex.IsMatch(value))
        {
            throw new OtaiDeskRejectedException($"Skin color must be #rrggbb: {raw}");
        }
        return value.ToLowerInvariant();
    }

    private static string LengthOf(string raw, string name, double minRem, double maxRem)
    {
        var value = raw.Trim().ToLowerInvariant();
        var match = Length.Match(value);
        if (!match.Success)
        {
            throw new OtaiDeskRejectedException($"Skin {name} must be a rem or px length: {raw}");
        }
        var number = double.Parse(match.Groups[1].Value, CultureInfo.InvariantCulture);
        var rem = match.Groups[3].Value == "px" ? number / 16d : number;
        if (rem < minRem || rem > maxRem)
        {
            throw new OtaiDeskRejectedException($"Skin {name} must be between {minRem}rem and {maxRem}rem: {raw}");
        }
        return value;
    }
}

public static class AttributeKinds
{
    public static readonly string[] All = FieldCatalog.All.Select(type => type.ValueKind).ToArray();
    public static readonly string[] TicketColumns = ["status", "queue", "priority", "type", "service"];

    public static void CheckWrite(IEnumerable<AttributeDefinitionSnapshot> definitions, IReadOnlyDictionary<string, string> attributes, bool requireAll)
    {
        var byName = definitions.ToDictionary(definition => definition.Name);
        foreach (var (name, raw) in attributes)
        {
            if (TicketColumns.Contains(name) || !byName.TryGetValue(name, out var definition))
            {
                throw new OtaiDeskRejectedException($"Unknown attribute: {name}");
            }
            CheckValue(definition, raw);
        }
        if (!requireAll)
        {
            return;
        }
        var missing = definitions.Where(definition => definition.Required && !attributes.ContainsKey(definition.Name)).Select(definition => definition.Name).Order().ToArray();
        if (missing.Length > 0)
        {
            throw new OtaiDeskRejectedException($"Missing attributes: {string.Join(", ", missing)}");
        }
    }

    public static void CheckValue(AttributeDefinitionSnapshot definition, string raw)
    {
        _ = FieldCatalog.RequireType(definition.ValueKind);
        if (!StandardValues.Accepts(definition.ValueKind, raw, definition.Options))
        {
            var detail = definition.ValueKind == "password" ? "" : $": {raw}";
            throw new OtaiDeskRejectedException($"Invalid value for {definition.Name}{detail}");
        }
    }
}

public sealed record AttributeDefinitionSnapshot(string Name, string ValueKind, bool Required, IReadOnlyList<string>? Options);

public sealed class OtaiDeskRejectedException(string message) : Exception(message);

public sealed class ConnectorUnwiredException(string provider)
    : Exception($"Ticket provider '{provider}' is not wired. otai-ts-connector is not connected.");
