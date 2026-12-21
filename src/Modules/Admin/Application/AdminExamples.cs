using OtaiDesk.Modules.Admin.Domain;
using OtaiDesk.Services;
using OtaiDesk.Shared;

namespace OtaiDesk.Modules.Admin.Application;

public sealed class AdminExamples(AdminUseCases admin, IDeskEnvironment mode)
{
    public async Task AddQueues(Actor actor)
    {
        mode.RequireDevelopment();
        var existing = (await admin.Load(actor)).Queues.Select(queue => queue.Name).ToHashSet(StringComparer.OrdinalIgnoreCase);
        foreach (var name in Queues)
        {
            if (!existing.Contains(name))
            {
                await admin.CreateQueue(actor, name);
            }
        }
    }

    public async Task AddSettings(Actor actor)
    {
        mode.RequireDevelopment();
        var existing = (await admin.Load(actor)).Settings
            .Select(item => (item.Kind, item.Name))
            .ToHashSet(PairComparer.Instance);
        foreach (var sample in Settings)
        {
            if (!existing.Contains((sample.Kind, sample.Name)))
            {
                await admin.CreateSetting(actor, sample.Kind, sample.Name);
            }
        }
    }

    private static readonly string[] Queues = ["Network", "Office", "Accounts"];

    private static readonly SettingSample[] Settings =
    [
        new(TicketSettingKind.Status, "open"),
        new(TicketSettingKind.Status, "pending"),
        new(TicketSettingKind.Status, "closed"),
        new(TicketSettingKind.Priority, "low"),
        new(TicketSettingKind.Priority, "normal"),
        new(TicketSettingKind.Priority, "high"),
        new(TicketSettingKind.Type, "incident"),
        new(TicketSettingKind.Type, "request"),
        new(TicketSettingKind.Service, "vpn"),
        new(TicketSettingKind.Service, "mail"),
        new(TicketSettingKind.Service, "print"),
        new(TicketSettingKind.Service, "files"),
        new(TicketSettingKind.Service, "workplace"),
    ];

    private sealed record SettingSample(string Kind, string Name);

    private sealed class PairComparer : IEqualityComparer<(string Kind, string Name)>
    {
        public static readonly PairComparer Instance = new();

        public bool Equals((string Kind, string Name) left, (string Kind, string Name) right) =>
            string.Equals(left.Kind, right.Kind, StringComparison.OrdinalIgnoreCase)
            && string.Equals(left.Name, right.Name, StringComparison.OrdinalIgnoreCase);

        public int GetHashCode((string Kind, string Name) pair) =>
            HashCode.Combine(pair.Kind.ToUpperInvariant(), pair.Name.ToUpperInvariant());
    }
}
