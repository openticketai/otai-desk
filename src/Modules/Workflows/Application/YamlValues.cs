using System.Collections;
using System.Globalization;
using System.Text.Json.Nodes;
using OtaiDesk.Domain;
using YamlDotNet.Serialization;

namespace OtaiDesk.Modules.Workflows.Application;

public static class YamlValues
{
    private static readonly IDeserializer Deserializer = new DeserializerBuilder().Build();

    public static JsonNode Read(string yaml)
    {
        object? raw;
        try
        {
            raw = Deserializer.Deserialize(new StringReader(yaml));
        }
        catch (YamlDotNet.Core.YamlException ex)
        {
            throw new OtaiDeskRejectedException(ex.Message);
        }

        if (Convert(raw) is not JsonObject document)
        {
            throw new OtaiDeskRejectedException("A workflow is a mapping.");
        }

        return document;
    }

    private static JsonNode? Convert(object? value) => value switch
    {
        null => null,
        string text => Scalar(text),
        bool flag => JsonValue.Create(flag),
        byte or sbyte or short or ushort or int or uint or long or ulong => JsonValue.Create(System.Convert.ToInt64(value, CultureInfo.InvariantCulture)),
        float or double or decimal => JsonValue.Create(System.Convert.ToDouble(value, CultureInfo.InvariantCulture)),
        IDictionary dictionary => Object(dictionary),
        IEnumerable sequence => Array(sequence),
        _ => throw new OtaiDeskRejectedException($"Unsupported YAML value: {value.GetType().Name}."),
    };

    private static JsonObject Object(IDictionary dictionary)
    {
        var node = new JsonObject();
        foreach (DictionaryEntry entry in dictionary)
        {
            if (entry.Key is not string name)
            {
                throw new OtaiDeskRejectedException("A workflow key is a string.");
            }

            node[name] = Convert(entry.Value);
        }

        return node;
    }

    private static JsonArray Array(IEnumerable sequence)
    {
        var node = new JsonArray();
        foreach (var item in sequence)
        {
            node.Add(Convert(item));
        }

        return node;
    }

    private static JsonNode Scalar(string text)
    {
        if (text == "true")
        {
            return JsonValue.Create(true);
        }

        if (text == "false")
        {
            return JsonValue.Create(false);
        }

        if (long.TryParse(text, NumberStyles.None, CultureInfo.InvariantCulture, out var number) && (text == "0" || !text.StartsWith('0')))
        {
            return JsonValue.Create(number);
        }

        return JsonValue.Create(text);
    }
}
