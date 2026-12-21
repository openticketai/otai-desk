using System.Text.Json;
using OtaiDesk.Domain;
using YamlDotNet.Serialization;
using YamlDotNet.Serialization.NamingConventions;

namespace OtaiDesk.Modules.Cmdb.Infrastructure;

public sealed class CmdbClassFile
{
    public string Name { get; set; } = "";
    public string? Parent { get; set; }
    public List<CmdbAttributeFile> Attributes { get; set; } = [];
    public List<CmdbCardFile> Screen { get; set; } = [];
}

public sealed class CmdbAttributeFile
{
    public string Name { get; set; } = "";
    public string Label { get; set; } = "";
    public string Type { get; set; } = "";
    public string Group { get; set; } = "";
    public string? Class { get; set; }
}

public sealed class CmdbCardFile
{
    public string Title { get; set; } = "";
    public int Span { get; set; }
    public List<List<string>> Fields { get; set; } = [];
}

public sealed class CmdbFile
{
    public List<CmdbClassFile> Classes { get; set; } = [];
}

public static class CmdbCatalogFile
{
    private static readonly IDeserializer Deserializer = new DeserializerBuilder()
        .WithNamingConvention(CamelCaseNamingConvention.Instance)
        .Build();

    public static CmdbFile Read()
    {
        var stream = typeof(CmdbCatalogFile).Assembly.GetManifestResourceStream("OtaiDesk.Modules.Cmdb.classes.yaml");
        if (stream is null)
        {
            throw new OtaiDeskRejectedException("CMDB catalog is missing");
        }
        using var reader = new StreamReader(stream);
        try
        {
            return Deserializer.Deserialize<CmdbFile>(reader) ?? throw new OtaiDeskRejectedException("CMDB catalog is empty");
        }
        catch (YamlDotNet.Core.YamlException ex)
        {
            throw new OtaiDeskRejectedException(ex.Message);
        }
    }

    public static string Fields(IReadOnlyList<IReadOnlyList<string>> rows) => JsonSerializer.Serialize(rows);

    public static IReadOnlyList<IReadOnlyList<string>> Fields(string json) =>
        JsonSerializer.Deserialize<List<List<string>>>(json) ?? [];
}
