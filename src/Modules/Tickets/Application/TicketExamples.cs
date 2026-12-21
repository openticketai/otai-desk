using OtaiDesk.Modules.Tickets.Contracts;
using OtaiDesk.Modules.Tickets.Domain;
using OtaiDesk.Services;
using OtaiDesk.Shared;

namespace OtaiDesk.Modules.Tickets.Application;

public sealed class TicketExamples(TicketUseCases tickets, IDeskEnvironment mode) : ITicketExamples
{
    public async Task Add(Actor actor)
    {
        mode.RequireDevelopment();
        var known = await tickets.Definitions(actor);
        var titles = (await tickets.Search(actor, new TicketFilter(null, null, null)))
            .Select(item => item.Ticket.Title)
            .ToHashSet(StringComparer.OrdinalIgnoreCase);
        foreach (var sample in Samples)
        {
            if (titles.Contains(sample.Title))
            {
                continue;
            }
            var created = await tickets.Create(actor, new NewTicket(
                sample.Title,
                sample.Status,
                new TicketFields(sample.Queue, sample.Priority, sample.Type, sample.Service),
                Attributes(known, sample)));
            await tickets.Reply(actor, created.Ticket.Id, new ArticleDraft(sample.Body, sample.Title, actor.Email, "text/plain", "customer", false));
        }
    }

    private static Dictionary<string, string> Attributes(IReadOnlyList<TicketAttributeDefinition> known, Sample sample)
    {
        var posted = new Dictionary<string, string>();
        Put(posted, known, "description", sample.Body);
        Put(posted, known, "source", "manual");
        Put(posted, known, "severity", sample.Priority switch
        {
            "high" => "sev2",
            "low" => "sev4",
            _ => "sev3",
        });
        return posted;
    }

    private static void Put(Dictionary<string, string> posted, IReadOnlyList<TicketAttributeDefinition> known, string name, string value)
    {
        if (known.Any(definition => definition.Name == name))
        {
            posted[name] = value;
        }
    }

    private static readonly Sample[] Samples =
    [
        new("VPN drops every hour", "open", "Network", "high", "incident", "vpn", "The tunnel disconnects about once an hour. I am in the Berlin office on the guest Wi-Fi."),
        new("Laptop shows a black screen", "open", "Office", "high", "incident", "workplace", "After the logo the screen stays black. The power light is on."),
        new("Need access to the finance share", "pending", "Accounts", "normal", "request", "files", "I start on the finance team on Monday and need read access to the finance share."),
        new("Printer on floor 3 is offline", "open", "Office", "low", "incident", "print", "The printer by the stairs shows offline. Jobs from this morning are stuck."),
        new("Mail is not arriving", "open", "Network", "normal", "incident", "mail", "Messages from outside the company have not arrived since this morning."),
    ];

    private sealed record Sample(string Title, string Status, string Queue, string Priority, string Type, string Service, string Body);
}
