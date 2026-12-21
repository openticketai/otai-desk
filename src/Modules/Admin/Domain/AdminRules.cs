using System.Net.Mail;
using OtaiDesk.Domain;

namespace OtaiDesk.Modules.Admin.Domain;

public static class AdminText
{
    public static string Require(string? raw, string field)
    {
        var value = raw?.Trim() ?? "";
        if (value.Length == 0)
        {
            throw new OtaiDeskRejectedException($"{field} is required");
        }
        return value;
    }

    public static string RequireEmail(string? raw)
    {
        var value = Require(raw, "email");
        try
        {
            var address = new MailAddress(value);
            if (!string.Equals(address.Address, value, StringComparison.Ordinal))
            {
                throw new FormatException();
            }
        }
        catch (FormatException)
        {
            throw new OtaiDeskRejectedException($"Invalid email: {value}");
        }
        return value;
    }

    public static string RequireAudience(string? raw)
    {
        var value = Require(raw, "audience");
        if (value.Contains('@'))
        {
            return RequireEmail(value);
        }
        return value;
    }

    public static int RequirePort(int port)
    {
        if (port is < 1 or > 65535)
        {
            throw new OtaiDeskRejectedException($"Invalid port: {port}");
        }
        return port;
    }

    public static string OneOf(string? raw, string field, IReadOnlyList<string> allowed)
    {
        var value = Require(raw, field);
        if (!allowed.Contains(value))
        {
            throw new OtaiDeskRejectedException($"Unknown {field}: {value}");
        }
        return value;
    }
}

public static class BuiltIns
{
    private static readonly string[] Roles = ["admin", "agent", "employee"];

    public static bool IsRole(string name) => Roles.Contains(name);

    public static bool IsPrivilege(string name) => Rights.IsBuiltIn(name);
}

public static class MailDirections
{
    public const string Inbound = "inbound";
    public const string Outbound = "outbound";

    public static readonly string[] All = [Inbound, Outbound];
}

public static class MailAuth
{
    public const string Password = "password";
    public const string Microsoft365 = "microsoft365";

    public static readonly string[] All = [Password, Microsoft365];
}

public static class Microsoft365Mail
{
    public const string ImapHost = "outlook.office365.com";
    public const int ImapPort = 993;
    public const string SmtpHost = "smtp.office365.com";
    public const int SmtpPort = 587;
    public const string Mechanism = "xoauth2";

    public static (string Host, int Port) Endpoint(string direction) =>
        direction == MailDirections.Inbound ? (ImapHost, ImapPort) : (SmtpHost, SmtpPort);
}

public static class NotificationEvents
{
    public static readonly string[] All = ["ticket.created", "ticket.updated", "article.created"];
}

public static class TicketSettingKind
{
    public const string Status = "status";
    public const string Priority = "priority";
    public const string Type = "type";
    public const string Service = "service";

    public static readonly string[] All = [Status, Priority, Type, Service];
}

public static class AuthKind
{
    public const string Password = "password";
    public const string Oidc = "oidc";
    public const string Ldap = "ldap";

    public static readonly string[] All = [Password, Oidc, Ldap];
}

public static class OidcSignIn
{
    public const string Name = "OpenID Connect";
}

public static class BackupSignIn
{
    public const string Name = "Backup password";
    public const string PreviousName = "Password";
}
