using System.Net;
using System.Net.Sockets;
using OtaiDesk.Domain;
using OtaiDesk.Modules.Events.Application;

namespace OtaiDesk.Modules.Events.Infrastructure;

public sealed class DnsWebhookLookup : IWebhookLookup
{
    public async Task<IReadOnlyList<IPAddress>> Resolve(string host)
    {
        try
        {
            return await Dns.GetHostAddressesAsync(host);
        }
        catch (SocketException)
        {
            throw new OtaiDeskRejectedException($"Webhook host does not resolve: {host}");
        }
    }
}
