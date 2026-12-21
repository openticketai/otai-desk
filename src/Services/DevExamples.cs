using OtaiDesk.Domain;
using OtaiDesk.Shared;

namespace OtaiDesk.Services;

public sealed class DevExamples(DeskService desk, IDeskEnvironment mode)
{
    public async Task AddFaqs(Actor actor)
    {
        mode.RequireDevelopment();
        var existing = (await desk.ListFaqs(actor)).Select(faq => faq.Question).ToHashSet(StringComparer.OrdinalIgnoreCase);
        foreach (var sample in Faqs)
        {
            if (!existing.Contains(sample.Question))
            {
                await desk.CreateFaq(actor, sample.Question, sample.Answer);
            }
        }
    }

    public async Task AddUsers(Actor actor)
    {
        mode.RequireDevelopment();
        var existing = (await desk.ListUsers(actor)).Select(user => user.Email).ToHashSet(StringComparer.OrdinalIgnoreCase);
        foreach (var sample in Users)
        {
            if (!existing.Contains(sample.Email))
            {
                await desk.CreateUser(actor, sample.Email, sample.Name, sample.Role, sample.Design);
            }
        }
    }

    public async Task AddAccounts(Actor actor)
    {
        mode.RequireDevelopment();
        var existing = (await desk.ListAccounts(actor)).Select(account => account.Name).ToHashSet(StringComparer.OrdinalIgnoreCase);
        foreach (var sample in Accounts)
        {
            if (!existing.Contains(sample.Name))
            {
                await desk.CreateAccount(actor, sample.Name, sample.Domain);
            }
        }
    }

    public async Task AddAttributes(Actor actor)
    {
        mode.RequireDevelopment();
        var existing = (await desk.ListDefinitions(actor)).Select(definition => definition.Name).ToHashSet(StringComparer.OrdinalIgnoreCase);
        foreach (var sample in Attributes)
        {
            if (!existing.Contains(sample.Name))
            {
                await desk.CreateDefinition(actor, sample.Name, sample.Label, sample.Description, sample.Kind, sample.Input, sample.View, sample.Group, false, sample.Options);
            }
        }
    }

    private static readonly FaqSample[] Faqs =
    [
        new("How do I reset my password?", "Open the sign-in page and choose Forgot password. If the mail does not arrive, open a ticket and an agent resets it for you."),
        new("Why does the VPN drop after a few minutes?", "Reconnect once. If it drops again, note the time and whether you are in the office or at home. The network queue checks the tunnel."),
        new("How do I request new software?", "Open a ticket, set the type to request, and name the application. Your manager approves it before it is installed."),
        new("Where do I see my open tickets?", "Sign in and open Tickets. The open view lists everything that is still with the service desk."),
        new("How do I add a colleague?", "An administrator opens Users and creates the person with their work email and the employee role."),
    ];

    private static readonly UserSample[] Users =
    [
        new("mira.klein@example.test", "Mira Klein", "agent", Designs.LightForrest),
        new("jonas.weber@example.test", "Jonas Weber", "employee", Designs.DarkForrest),
        new("samira.novak@example.test", "Samira Novak", "agent", Designs.LightForrest),
    ];

    private static readonly AccountSample[] Accounts =
    [
        new("Northwind Clinic", "northwind.example"),
        new("Harbor Logistics", "harbor.example"),
        new("Stadtwerke Muster", "stadtwerke.example"),
    ];

    private static readonly AttributeSample[] Attributes =
    [
        new("floor", "Floor", "Floor the person works on", "select", "select", "badge", "Classification", "1, 2, 3, 4"),
        new("site_phone", "Site phone", "Front desk phone", "phone", "tel", "tel", "Details", null),
        new("office_city", "Office city", "City of the office", "city", "city", "city", "Details", null),
    ];

    private sealed record FaqSample(string Question, string Answer);

    private sealed record UserSample(string Email, string Name, string Role, string Design);

    private sealed record AccountSample(string Name, string Domain);

    private sealed record AttributeSample(string Name, string Label, string Description, string Kind, string Input, string View, string Group, string? Options);
}
