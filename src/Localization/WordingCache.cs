using OtaiDesk.Data;

namespace OtaiDesk.Localization;

public sealed class WordingCache
{
    private readonly Lock gate = new();
    private Dictionary<Guid, Dictionary<string, Dictionary<string, string>>> rows = [];
    private bool loaded;

    public bool Loaded
    {
        get
        {
            lock (gate)
            {
                return loaded;
            }
        }
    }

    public string? Find(Guid organizationId, string culture, string name)
    {
        lock (gate)
        {
            if (!rows.TryGetValue(organizationId, out var cultures) || !cultures.TryGetValue(culture, out var names))
            {
                return null;
            }
            return names.TryGetValue(name, out var value) ? value : null;
        }
    }

    public void Load(IReadOnlyList<TextOverrideRow> stored)
    {
        lock (gate)
        {
            if (loaded)
            {
                return;
            }
            Fill(stored);
            loaded = true;
        }
    }

    public void Replace(IReadOnlyList<TextOverrideRow> stored)
    {
        lock (gate)
        {
            rows = [];
            Fill(stored);
            loaded = true;
        }
    }

    public string Export()
    {
        lock (gate)
        {
            var stored = new List<TextOverrideRow>();
            foreach (var (organizationId, cultures) in rows)
            {
                foreach (var (culture, names) in cultures)
                {
                    foreach (var (name, value) in names)
                    {
                        stored.Add(new TextOverrideRow { Id = Guid.Empty, OrganizationId = organizationId, Culture = culture, Name = name, Value = value });
                    }
                }
            }
            return WordingSnapshot.Write(stored);
        }
    }

    public void Import(string json)
    {
        var entries = WordingSnapshot.Read(json);
        lock (gate)
        {
            rows = [];
            foreach (var entry in entries)
            {
                Put(entry.OrganizationId, entry.Culture, entry.Name, entry.Value);
            }
            loaded = true;
        }
    }

    public void Set(Guid organizationId, string culture, string name, string value)
    {
        lock (gate)
        {
            Put(organizationId, culture, name, value);
        }
    }

    public void Clear(Guid organizationId, string culture, string name)
    {
        lock (gate)
        {
            if (!rows.TryGetValue(organizationId, out var cultures) || !cultures.TryGetValue(culture, out var names))
            {
                return;
            }
            names.Remove(name);
        }
    }

    private void Fill(IReadOnlyList<TextOverrideRow> stored)
    {
        foreach (var row in stored)
        {
            Put(row.OrganizationId, row.Culture, row.Name, row.Value);
        }
    }

    private void Put(Guid organizationId, string culture, string name, string value)
    {
        if (!rows.TryGetValue(organizationId, out var cultures))
        {
            cultures = [];
            rows[organizationId] = cultures;
        }
        if (!cultures.TryGetValue(culture, out var names))
        {
            names = new Dictionary<string, string>(StringComparer.Ordinal);
            cultures[culture] = names;
        }
        names[name] = value;
    }
}
