using System.Net;
using System.Net.Sockets;
using OtaiDesk.Domain;

namespace OtaiDesk.Modules.Events.Domain;

public sealed record WebhookEndpoint(string Url, string Scheme, string Host, int Port, IPAddress? Literal)
{
    public static WebhookEndpoint Parse(string raw)
    {
        if (!Uri.TryCreate(raw.Trim(), UriKind.Absolute, out var uri) || uri.Scheme is not ("https" or "http"))
        {
            throw new OtaiDeskRejectedException("Webhook URL must be an absolute http or https URL.");
        }
        if (!string.IsNullOrEmpty(uri.UserInfo) || uri.Fragment.Length > 0 || string.IsNullOrEmpty(uri.IdnHost))
        {
            throw new OtaiDeskRejectedException("Webhook URL must not carry user info or a fragment.");
        }
        var host = uri.IdnHost.TrimEnd('.');
        if (IsBlockedHost(host))
        {
            throw new OtaiDeskRejectedException($"Webhook host is refused: {host}");
        }
        IPAddress? literal = IPAddress.TryParse(uri.Host, out var parsed) ? Normalize(parsed) : null;
        if (literal is not null && IsBlocked(literal))
        {
            throw new OtaiDeskRejectedException($"Webhook address is refused: {literal}");
        }
        return new WebhookEndpoint(uri.AbsoluteUri, uri.Scheme, host, uri.Port, literal);
    }

    public static void RequireReachable(WebhookEndpoint endpoint, IReadOnlyList<IPAddress> addresses)
    {
        if (addresses.Count == 0)
        {
            throw new OtaiDeskRejectedException($"Webhook host does not resolve: {endpoint.Host}");
        }
        var resolved = addresses.Select(Normalize).ToArray();
        if (resolved.Any(IsBlocked))
        {
            throw new OtaiDeskRejectedException($"Webhook address is refused: {endpoint.Host}");
        }
        if (endpoint.Scheme == "http" && resolved.Any(address => !IsPrivate(address)))
        {
            throw new OtaiDeskRejectedException("An http webhook must point at a private network address. Use https for a public host.");
        }
    }

    private static bool IsBlockedHost(string host)
    {
        var name = host.ToLowerInvariant();
        if (name is "localhost" or "metadata" or "metadata.google.internal" or "metadata.internal")
        {
            return true;
        }
        return name.EndsWith(".localhost", StringComparison.Ordinal) || name.EndsWith(".local", StringComparison.Ordinal) || name.EndsWith(".internal", StringComparison.Ordinal);
    }

    private static IPAddress Normalize(IPAddress address) => address.IsIPv4MappedToIPv6 ? address.MapToIPv4() : address;

    private static bool IsBlocked(IPAddress address)
    {
        if (IPAddress.IsLoopback(address) || address.Equals(IPAddress.Any) || address.Equals(IPAddress.IPv6Any) || address.IsIPv6LinkLocal || address.IsIPv6Multicast)
        {
            return true;
        }
        if (address.AddressFamily != AddressFamily.InterNetwork)
        {
            return false;
        }
        var bytes = address.GetAddressBytes();
        return bytes[0] == 0 || bytes[0] >= 224 || (bytes[0] == 169 && bytes[1] == 254);
    }

    private static bool IsPrivate(IPAddress address)
    {
        if (address.AddressFamily == AddressFamily.InterNetwork)
        {
            var bytes = address.GetAddressBytes();
            return bytes[0] == 10 || (bytes[0] == 172 && bytes[1] >= 16 && bytes[1] <= 31) || (bytes[0] == 192 && bytes[1] == 168);
        }
        var v6 = address.GetAddressBytes();
        return (v6[0] & 0xfe) == 0xfc;
    }
}
