namespace OtaiDesk.Cache;

public static class WorkSignals
{
    public const string Outbox = "outbox";
}

public interface IDeskCache
{
    Task<string?> Read(string key);

    Task Write(string key, string value, TimeSpan life);

    Task Drop(string key);

    Task Ping();
}

public interface IWorkSignal
{
    Task Signal(string name);

    Task<bool> Wait(string name, TimeSpan patience, CancellationToken cancellation);
}
