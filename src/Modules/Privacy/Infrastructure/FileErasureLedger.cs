using OtaiDesk.Modules.Privacy.Application;

namespace OtaiDesk.Modules.Privacy.Infrastructure;

public sealed class FileErasureLedger(string directory) : IErasureLedger
{
    private readonly object gate = new();
    private string FilePath => Path.Combine(directory, "erasure-ledger.txt");

    public Task Record(Guid id)
    {
        lock (gate)
        {
            Directory.CreateDirectory(directory);
            var text = id.ToString("D");
            var lines = File.Exists(FilePath) ? File.ReadAllLines(FilePath) : [];
            if (!lines.Contains(text, StringComparer.OrdinalIgnoreCase))
            {
                File.AppendAllText(FilePath, text + Environment.NewLine);
            }
        }
        return Task.CompletedTask;
    }

    public Task<IReadOnlyList<Guid>> Read()
    {
        lock (gate)
        {
            if (!File.Exists(FilePath))
            {
                return Task.FromResult<IReadOnlyList<Guid>>([]);
            }
            var ids = new List<Guid>();
            foreach (var line in File.ReadAllLines(FilePath))
            {
                if (Guid.TryParse(line, out var id))
                {
                    ids.Add(id);
                }
            }
            return Task.FromResult<IReadOnlyList<Guid>>(ids);
        }
    }
}
