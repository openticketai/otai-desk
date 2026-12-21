namespace OtaiDesk.Domain;

public sealed record PrivilegeSpec(string Name, string Description);

public static class PrivilegeCatalog
{
    public static readonly (string Name, string Label)[] TicketColumns =
    [
        ("status", "Status"),
        ("queue", "Queue"),
        ("priority", "Priority"),
        ("type", "Type"),
        ("service", "Service"),
    ];

    public static readonly (string Name, string Label)[] TicketFields =
    [
        ("description", "Description"),
        ("source", "Source"),
        ("severity", "Severity"),
        ("category", "Category"),
        ("impact", "Impact"),
        ("customer_visible", "Customer visible"),
        ("due_on", "Due on"),
        ("assignee", "Assignee"),
        ("requester", "Requester"),
        ("resolver", "Resolver"),
        ("opened_at", "Opened at"),
        ("resolved_at", "Resolved at"),
        ("closed_at", "Closed at"),
    ];

    public static PrivilegeSpec[] BuiltIn()
    {
        var specs = new List<PrivilegeSpec>
        {
            Spec(Rights.TicketsRead, "Read tickets."),
            Spec(Rights.TicketsWrite, "Change tickets."),
            Spec(Rights.AttributesManage, "Manage attribute definitions."),
            Spec(Rights.UsersManage, "Manage users."),
            Spec(Rights.ProfileFirstName, "Change your first name."),
            Spec(Rights.ProfileLastName, "Change your last name."),
            Spec(Rights.ProfileEmail, "Change your email."),
            Spec(Rights.ProfilePassword, "Change your password."),
            Spec(Rights.ScreenDashboard, "Open the Dashboard."),
            Spec(Rights.ScreenTickets, "Open Tickets."),
            Spec(Rights.ScreenUsers, "Open Users."),
            Spec(Rights.ScreenOrganization, "Open Organization."),
            Spec(Rights.ScreenAttributes, "Open Attributes."),
            Spec(Rights.ScreenPackages, "Open Packages."),
            Spec(Rights.ScreenWording, "Open Wording."),
            Spec(Rights.ScreenAccess, "Open Queues, roles, and privileges."),
            Spec(Rights.ScreenEmail, "Open Email management."),
            Spec(Rights.ScreenNotifications, "Open Notification management."),
            Spec(Rights.ScreenTicketSettings, "Open Ticket settings."),
            Spec(Rights.ScreenAuth, "Open Auth management."),
            Spec(Rights.ScreenBackups, "Open Backups and restore."),
            Spec(Rights.ScreenUpdates, "Open Updates."),
            Spec(Rights.ScreenRetention, "Open Data retention."),
            Spec(Rights.ScreenStudio, "Open OTAI Studio."),
            Spec(Rights.ScreenKnowledge, "Open Knowledge."),
            Spec(Rights.ScreenSla, "Open SLA."),
            Spec(Rights.ScreenCmdb, "Open CMDB."),
            Spec(Rights.ScreenSettings, "Open Personal settings."),
            Spec(Rights.FaqRead, "Read FAQ entries."),
            Spec(Rights.FaqCreate, "Create FAQ entries."),
            Spec(Rights.FaqEdit, "Edit FAQ entries."),
            Spec(Name("cmdb", "name", false), "Read the Name attribute on a configuration item."),
            Spec(Name("cmdb", "name", true), "Change the Name attribute on a configuration item."),
            Spec(Name("cmdb", "number", false), "Read the Number attribute on a configuration item."),
            Spec(Name("cmdb", "number", true), "Change the Number attribute on a configuration item."),
        };
        foreach (var field in TicketColumns.Concat(TicketFields))
        {
            specs.Add(Spec(Name("ticket", field.Name, false), Describe(field.Label, false, null)));
            specs.Add(Spec(Name("ticket", field.Name, true), Describe(field.Label, true, null)));
        }
        return specs.ToArray();
    }

    public static string Name(string scope, string key, bool write) => $"{scope}:{key}:{(write ? "write" : "read")}";

    public static string Key(string owner, string attribute)
    {
        return $"{Slug(owner)}_{Slug(attribute)}";
    }

    public static string Describe(string label, bool write, string? owner)
    {
        var action = write ? "Change" : "Read";
        return owner is null ? $"{action} the {label} attribute." : $"{action} the {label} attribute on {owner}.";
    }

    public static bool IsAttribute(string name)
    {
        var parts = name.Split(':');
        return parts.Length == 3 && parts[0] is "ticket" or "cmdb" && parts[2] is "read" or "write" && Token(parts[1]);
    }

    public static bool Follows(string name, IReadOnlySet<string> held)
    {
        if (Rights.Profile.Contains(name))
        {
            return true;
        }
        if (name == Rights.ScreenSettings)
        {
            return held.Contains(Rights.TicketsRead) || held.Contains(Rights.UsersManage) || held.Any(Rights.Profile.Contains);
        }
        if (name.StartsWith("screen:", StringComparison.Ordinal))
        {
            return ScreenFollows(name, held);
        }
        if (name == Rights.FaqRead)
        {
            return held.Contains(Rights.TicketsRead);
        }
        if (name is Rights.FaqCreate or Rights.FaqEdit)
        {
            return held.Contains(Rights.TicketsWrite);
        }
        if (!IsAttribute(name))
        {
            return false;
        }
        return name.EndsWith(":write", StringComparison.Ordinal)
            ? held.Contains(Rights.TicketsWrite) || held.Contains(Rights.UsersManage)
            : held.Contains(Rights.TicketsRead) || held.Contains(Rights.UsersManage);
    }

    private static bool ScreenFollows(string name, IReadOnlySet<string> held)
    {
        if (name is Rights.ScreenDashboard or Rights.ScreenTickets or Rights.ScreenStudio or Rights.ScreenKnowledge or Rights.ScreenCmdb)
        {
            return held.Contains(Rights.TicketsRead);
        }
        if (name == Rights.ScreenAttributes)
        {
            return held.Contains(Rights.AttributesManage);
        }
        return held.Contains(Rights.UsersManage);
    }

    private static PrivilegeSpec Spec(string name, string description) => new(name, description);

    private static string Slug(string value)
    {
        var characters = value.Trim().ToLowerInvariant().Select(character => char.IsAsciiLetterOrDigit(character) ? character : '_').ToArray();
        return new string(characters);
    }

    private static bool Token(string value) => value.Length > 0 && value.All(character => char.IsAsciiLetterOrDigit(character) || character is '_' or '-');
}
