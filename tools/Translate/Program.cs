using OtaiDesk.Translate;

if (args.Contains("--help"))
{
    Console.WriteLine("Translate Desk English strings to German.");
    Console.WriteLine("dotnet run --project otai-desk/tools/Translate -- --english <DeskText.resx> --german <DeskText.de.resx> --base-url <url> --model <model>");
    Console.WriteLine("Set OTAI_TRANSLATE_API_KEY or OPENROUTER_API_KEY.");
    return;
}

var englishPath = RequiredArg(args, "--english");
var germanPath = RequiredArg(args, "--german");
var baseUrl = RequiredArg(args, "--base-url");
var model = RequiredArg(args, "--model");
var apiKey = Environment.GetEnvironmentVariable("OTAI_TRANSLATE_API_KEY");
if (string.IsNullOrWhiteSpace(apiKey))
{
    apiKey = Environment.GetEnvironmentVariable("OPENROUTER_API_KEY");
}
if (string.IsNullOrWhiteSpace(apiKey))
{
    apiKey = Environment.GetEnvironmentVariable("OPEN_ROUTER_API_KEY");
}
if (string.IsNullOrWhiteSpace(apiKey))
{
    throw new InvalidOperationException("Set OTAI_TRANSLATE_API_KEY or OPENROUTER_API_KEY");
}

var english = StringCatalog.Read(englishPath);
var german = File.Exists(germanPath) ? StringCatalog.Read(germanPath) : new Dictionary<string, string>(StringComparer.Ordinal);
var missing = StringCatalog.Missing(english, german);
IReadOnlyDictionary<string, string> translated = new Dictionary<string, string>();
if (missing.Count > 0)
{
    using var http = GermanTranslator.Client(baseUrl, apiKey);
    translated = await new GermanTranslator(http, model).Translate(missing);
    Console.WriteLine($"Translated {missing.Count} strings.");
}
else
{
    Console.WriteLine("German already covers the English catalog.");
}
StringCatalog.Write(germanPath, StringCatalog.Apply(english, german, translated));

static string RequiredArg(string[] args, string name)
{
    var index = Array.IndexOf(args, name);
    if (index < 0 || index + 1 >= args.Length || string.IsNullOrWhiteSpace(args[index + 1]))
    {
        throw new InvalidOperationException($"{name} is required");
    }
    return args[index + 1];
}
