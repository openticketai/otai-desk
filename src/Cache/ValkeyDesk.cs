using StackExchange.Redis;

namespace OtaiDesk.Cache;

public sealed class ValkeyDesk(IConnectionMultiplexer valkey) : IDeskCache, IWorkSignal
{
    public async Task<string?> Read(string key)
    {
        var value = await Database().StringGetAsync(CacheKey(key));
        return value.IsNull ? null : value.ToString();
    }

    public async Task Write(string key, string value, TimeSpan life) => await Database().StringSetAsync(CacheKey(key), value, life);

    public async Task Drop(string key) => await Database().KeyDeleteAsync(CacheKey(key));

    public async Task Ping() => await Database().PingAsync();

    public async Task Signal(string name)
    {
        var key = SignalKey(name);
        var database = Database();
        await database.ListLeftPushAsync(key, "1");
        await database.ListTrimAsync(key, 0, 0);
    }

    public async Task<bool> Wait(string name, TimeSpan patience, CancellationToken cancellation)
    {
        var deadline = DateTimeOffset.UtcNow + patience;
        var key = SignalKey(name);
        while (DateTimeOffset.UtcNow < deadline)
        {
            cancellation.ThrowIfCancellationRequested();
            var result = await Database().ExecuteAsync("BLPOP", key, 1);
            if (!result.IsNull)
            {
                return true;
            }
        }
        return false;
    }

    private IDatabase Database() => valkey.GetDatabase();

    private static string CacheKey(string key) => "desk:cache:" + key;

    private static string SignalKey(string name) => "desk:signal:" + name;
}
