using OtaiDesk.Domain;

namespace OtaiDesk.Modules.Events.Domain;

public static class DeskEventTypes
{
    public static readonly string[] All =
    [
        "ticket.created",
        "ticket.replied",
        "ticket.moved",
        "ticket.updated",
        "ticket.escalation_due",
        "faq.created",
        "faq.updated",
    ];

    public static IReadOnlyList<string> Require(IReadOnlyList<string> events)
    {
        var chosen = events.Select(name => name.Trim()).Where(name => name.Length > 0).Distinct(StringComparer.Ordinal).ToArray();
        if (chosen.Length == 0)
        {
            throw new OtaiDeskRejectedException("Choose at least one event.");
        }
        var unknown = chosen.Where(name => !All.Contains(name)).ToArray();
        if (unknown.Length > 0)
        {
            throw new OtaiDeskRejectedException($"Unknown event: {string.Join(", ", unknown)}");
        }
        return chosen;
    }
}
