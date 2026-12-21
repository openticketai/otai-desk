using System.Collections.Concurrent;
using System.Threading.Channels;

namespace OtaiDesk.Cache;

public sealed class MemoryDeskCache : IDeskCache, IWorkSignal
{
    private readonly ConcurrentDictionary<string, Entry> rows = new();
    private readonly ConcurrentDictionary<string, Channel<bool>> signals = new();

    public Task<string?> Read(string key)
    {
        if (!rows.TryGetValue(key, out var entry) || entry.Until <= DateTimeOffset.UtcNow)
        {
            return Task.FromResult<string?>(null);
        }
        return Task.FromResult<string?>(entry.Value);
    }

    public Task Write(string key, string value, TimeSpan life)
    {
        rows[key] = new Entry(value, DateTimeOffset.UtcNow + life);
        return Task.CompletedTask;
    }

    public Task Drop(string key)
    {
        rows.TryRemove(key, out _);
        return Task.CompletedTask;
    }

    public Task Ping() => Task.CompletedTask;

    public async Task Signal(string name) => await ChannelFor(name).Writer.WriteAsync(true);

    public async Task<bool> Wait(string name, TimeSpan patience, CancellationToken cancellation)
    {
        using var timeout = CancellationTokenSource.CreateLinkedTokenSource(cancellation);
        timeout.CancelAfter(patience);
        try
        {
            return await ChannelFor(name).Reader.ReadAsync(timeout.Token);
        }
        catch (OperationCanceledException) when (!cancellation.IsCancellationRequested)
        {
            return false;
        }
    }

    private Channel<bool> ChannelFor(string name) => signals.GetOrAdd(name, _ => Channel.CreateUnbounded<bool>());

    private sealed record Entry(string Value, DateTimeOffset Until);
}
