using System.Xml.Linq;

namespace OtaiDesk.Translate;

public static class StringCatalog
{
    public static Dictionary<string, string> Read(string path)
    {
        var entries = new Dictionary<string, string>(StringComparer.Ordinal);
        var document = XDocument.Load(path);
        foreach (var data in document.Root?.Elements("data") ?? [])
        {
            var key = (string?)data.Attribute("name") ?? throw new InvalidOperationException("A catalog row has no name");
            var value = data.Element("value")?.Value ?? throw new InvalidOperationException($"{key} has no value");
            entries[key] = value;
        }
        return entries;
    }

    public static void Write(string path, IReadOnlyDictionary<string, string> entries)
    {
        var directory = Path.GetDirectoryName(path);
        if (!string.IsNullOrEmpty(directory))
        {
            Directory.CreateDirectory(directory);
        }
        var root = new XElement("root",
            Header("resmimetype", "text/microsoft-resx"),
            Header("version", "2.0"),
            Header("reader", "System.Resources.ResXResourceReader, System.Windows.Forms, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b77a5c561934e089"),
            Header("writer", "System.Resources.ResXResourceWriter, System.Windows.Forms, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b77a5c561934e089"));
        foreach (var pair in entries.OrderBy(item => item.Key, StringComparer.Ordinal))
        {
            root.Add(new XElement("data",
                new XAttribute("name", pair.Key),
                new XAttribute(XNamespace.Xml + "space", "preserve"),
                new XElement("value", pair.Value)));
        }
        var document = new XDocument(new XDeclaration("1.0", "utf-8", null), root);
        document.Save(path);
    }

    public static IReadOnlyList<string> Missing(IReadOnlyDictionary<string, string> english, IReadOnlyDictionary<string, string> german)
    {
        return english.Keys.Where(key => !german.TryGetValue(key, out var value) || string.IsNullOrWhiteSpace(value)).Order(StringComparer.Ordinal).ToList();
    }

    public static Dictionary<string, string> Apply(IReadOnlyDictionary<string, string> english, IReadOnlyDictionary<string, string> german, IReadOnlyDictionary<string, string> translated)
    {
        var result = new Dictionary<string, string>(StringComparer.Ordinal);
        foreach (var key in english.Keys)
        {
            if (german.TryGetValue(key, out var current) && !string.IsNullOrWhiteSpace(current))
            {
                result[key] = current;
                continue;
            }
            if (!translated.TryGetValue(key, out var value) || string.IsNullOrWhiteSpace(value))
            {
                throw new InvalidOperationException($"Missing German for {key}");
            }
            result[key] = value.Trim();
        }
        return result;
    }

    private static XElement Header(string name, string value) =>
        new("resheader", new XAttribute("name", name), new XElement("value", value));
}
