using System.Collections;
using System.Globalization;
using System.Resources;
using OtaiDesk.Domain;

namespace OtaiDesk.Localization;

public readonly record struct WordingText(string Value, bool Found);

public static class WordingLookup
{
    public static WordingText Resolve(string name, CultureInfo culture, string? replacement)
    {
        if (!string.IsNullOrEmpty(replacement))
        {
            return new WordingText(replacement, true);
        }
        if (culture.TwoLetterISOLanguageName == "de" && PackageCatalog.German(name) is string packaged)
        {
            return new WordingText(packaged, true);
        }
        return new WordingText(DeskTextCatalog.Resource(name, culture), DeskTextCatalog.Has(name));
    }
}

public static class DeskTextCatalog
{
    private static readonly ResourceManager Manager = new("OtaiDesk.Localization.DeskText", typeof(DeskText).Assembly);

    private static readonly HashSet<string> Names = Load();

    public static bool Has(string name) => Names.Contains(name);

    public static IReadOnlyList<string> All() => Names.Order(StringComparer.Ordinal).ToList();

    public static string German(string name)
    {
        if (PackageCatalog.German(name) is string packaged)
        {
            return packaged;
        }
        return Manager.GetString(name, CultureInfo.GetCultureInfo("de")) ?? name;
    }

    public static string Resource(string name, CultureInfo culture) => Manager.GetString(name, culture) ?? name;

    private static HashSet<string> Load()
    {
        var names = new HashSet<string>(StringComparer.Ordinal);
        var set = Manager.GetResourceSet(CultureInfo.InvariantCulture, true, true) ?? throw new InvalidOperationException("Desk text catalog is missing");
        foreach (DictionaryEntry entry in set)
        {
            if (entry.Key is string key)
            {
                names.Add(key);
            }
        }
        names.UnionWith(PackageCatalog.Shipped.SelectMany(package => package.German.Keys));
        return names;
    }
}
