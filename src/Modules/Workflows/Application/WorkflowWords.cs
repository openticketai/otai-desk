using System.Text.RegularExpressions;

namespace OtaiDesk.Modules.Workflows.Application;

internal static partial class WorkflowWords
{
    [GeneratedRegex("^[a-z][a-z0-9_]*$", RegexOptions.CultureInvariant)]
    public static partial Regex Id();

    [GeneratedRegex("^[a-z][a-z0-9_.]*$", RegexOptions.CultureInvariant)]
    public static partial Regex Path();

    [GeneratedRegex("^[1-9][0-9]*(m|h|d)$", RegexOptions.CultureInvariant)]
    public static partial Regex Wait();
}
