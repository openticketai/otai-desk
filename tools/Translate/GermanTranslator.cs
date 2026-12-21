using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using System.Text.Json.Nodes;

namespace OtaiDesk.Translate;

public sealed class GermanTranslator(HttpClient http, string model)
{
    private static readonly HashSet<string> SameInGerman = new(StringComparer.Ordinal)
    {
        "Ticket", "Tickets", "Name", "Status", "Text", "Desk",
        "OTAI Desk", "OTAI Studio", "Open ITSM Hub", "FAQ", "CMDB", "SLA",
        "light-forrest", "dark-forrest", "dark-otai",
    };

    public const string Instructions = """
        You translate OTAI Desk user-interface strings from English to German.
        Use formal German (Sie) when the string addresses a person.
        Keep these tokens unchanged: OTAI Desk, OTAI Studio, Open ITSM Hub, light-forrest, dark-forrest, dark-otai, FAQ, CMDB.
        Ticket stays Ticket. Tickets stays Tickets. Name, Status, Text, and Desk stay as written.
        Queue becomes Warteschlange. Priority becomes Priorität. Dashboard becomes Übersicht. Service becomes Dienst. Skin becomes Erscheinungsbild.
        Return one JSON object. Each key is the English string exactly as given. Each value is the German translation.
        Do not add keys. Do not leave a value empty. Do not copy the English string unless it is one of the words that stay. Do not wrap the JSON in Markdown.
        """;

    public async Task<IReadOnlyDictionary<string, string>> Translate(IReadOnlyList<string> english)
    {
        var strings = new JsonObject();
        foreach (var key in english)
        {
            strings[key] = key;
        }
        var payload = new JsonObject
        {
            ["model"] = model,
            ["temperature"] = 0,
            ["max_tokens"] = 8000,
            ["response_format"] = new JsonObject { ["type"] = "json_object" },
            ["messages"] = new JsonArray
            {
                new JsonObject { ["role"] = "system", ["content"] = Instructions },
                new JsonObject { ["role"] = "user", ["content"] = strings.ToJsonString() },
            },
        };
        using var request = new HttpRequestMessage(HttpMethod.Post, "chat/completions");
        request.Content = JsonContent.Create(payload);
        using var response = await http.SendAsync(request);
        var body = await response.Content.ReadAsStringAsync();
        if (!response.IsSuccessStatusCode)
        {
            throw new InvalidOperationException($"Translation request failed ({(int)response.StatusCode}): {Trim(body)}");
        }
        using var document = JsonDocument.Parse(body);
        var content = document.RootElement.GetProperty("choices")[0].GetProperty("message").GetProperty("content").GetString()
            ?? throw new InvalidOperationException("The model returned an empty message");
        return ReadMap(JsonElement.Parse(JsonBody(content)), english);
    }

    public static Dictionary<string, string> ReadMap(JsonElement root, IReadOnlyList<string> keys)
    {
        if (root.ValueKind != JsonValueKind.Object)
        {
            throw new InvalidOperationException("The model returned a non-object");
        }
        var direct = MapOf(root);
        if (keys.All(direct.ContainsKey))
        {
            return RequireGerman(direct, keys);
        }
        foreach (var property in root.EnumerateObject())
        {
            if (property.Value.ValueKind != JsonValueKind.Object)
            {
                continue;
            }
            var nested = MapOf(property.Value);
            if (keys.All(nested.ContainsKey))
            {
                return RequireGerman(nested, keys);
            }
        }
        var missing = keys.First(key => !direct.ContainsKey(key));
        throw new InvalidOperationException($"The model omitted {missing}");
    }

    public static string JsonBody(string content)
    {
        var trimmed = content.Trim();
        if (!trimmed.StartsWith("```", StringComparison.Ordinal))
        {
            return trimmed;
        }
        var first = trimmed.IndexOf('\n');
        var last = trimmed.LastIndexOf("```", StringComparison.Ordinal);
        if (first < 0 || last <= first)
        {
            throw new InvalidOperationException("The model wrapped JSON in an unreadable fence");
        }
        return trimmed[(first + 1)..last].Trim();
    }

    private static Dictionary<string, string> RequireGerman(Dictionary<string, string> map, IReadOnlyList<string> keys)
    {
        foreach (var key in keys)
        {
            var value = map[key].Trim();
            if (value.Length == 0)
            {
                throw new InvalidOperationException($"German for {key} is empty");
            }
            if (string.Equals(value, key, StringComparison.Ordinal) && !SameInGerman.Contains(key))
            {
                throw new InvalidOperationException($"German for {key} is only the English string");
            }
            map[key] = value;
        }
        return map;
    }

    private static Dictionary<string, string> MapOf(JsonElement root)
    {
        var map = new Dictionary<string, string>(StringComparer.Ordinal);
        foreach (var property in root.EnumerateObject())
        {
            if (property.Value.ValueKind == JsonValueKind.String)
            {
                map[property.Name] = property.Value.GetString() ?? "";
            }
        }
        return map;
    }

    private static string Trim(string body) => body.Length <= 400 ? body : body[..400];

    public static HttpClient Client(string baseUrl, string apiKey)
    {
        var http = new HttpClient { BaseAddress = new Uri(baseUrl.TrimEnd('/') + "/"), Timeout = TimeSpan.FromMinutes(3) };
        http.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", apiKey);
        return http;
    }
}
