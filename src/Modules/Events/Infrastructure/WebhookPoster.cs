using System.Net.Sockets;
using System.Text;
using OtaiDesk.Modules.Events.Application;
using OtaiDesk.Modules.Events.Domain;

namespace OtaiDesk.Modules.Events.Infrastructure;

public sealed class WebhookPoster : IWebhookPoster, IDisposable
{
    private static readonly AsyncLocal<Uri?> Current = new();
    private readonly HttpClient client;

    public WebhookPoster(IWebhookLookup lookup)
    {
        var handler = new SocketsHttpHandler
        {
            AllowAutoRedirect = false,
            ConnectCallback = (context, cancellationToken) => Connect(lookup, context, cancellationToken),
        };
        client = new HttpClient(handler) { Timeout = TimeSpan.FromSeconds(5) };
    }

    public async Task<bool> Post(Uri url, string body, IReadOnlyDictionary<string, string> headers, CancellationToken cancellationToken)
    {
        Current.Value = url;
        try
        {
            using var request = new HttpRequestMessage(HttpMethod.Post, url);
            request.Content = new StringContent(body, Encoding.UTF8, "application/json");
            foreach (var (name, value) in headers)
            {
                request.Headers.TryAddWithoutValidation(name, value);
            }
            using var response = await client.SendAsync(request, cancellationToken);
            return response.IsSuccessStatusCode;
        }
        finally
        {
            Current.Value = null;
        }
    }

    public void Dispose() => client.Dispose();

    private static async ValueTask<Stream> Connect(IWebhookLookup lookup, SocketsHttpConnectionContext context, CancellationToken cancellationToken)
    {
        var url = Current.Value ?? throw new InvalidOperationException("Webhook URL is missing.");
        var addresses = await lookup.Resolve(context.DnsEndPoint.Host);
        WebhookEndpoint.RequireReachable(WebhookEndpoint.Parse(url.AbsoluteUri), addresses);
        var chosen = addresses[0];
        var socket = new Socket(chosen.AddressFamily, SocketType.Stream, ProtocolType.Tcp);
        try
        {
            await socket.ConnectAsync(new System.Net.IPEndPoint(chosen, context.DnsEndPoint.Port), cancellationToken);
            return new NetworkStream(socket, ownsSocket: true);
        }
        catch
        {
            socket.Dispose();
            throw;
        }
    }
}
