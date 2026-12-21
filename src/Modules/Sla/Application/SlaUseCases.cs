using OtaiDesk.Data;
using OtaiDesk.Domain;
using OtaiDesk.Modules.Sla.Contracts;
using OtaiDesk.Modules.Sla.Domain;
using OtaiDesk.Shared;

namespace OtaiDesk.Modules.Sla.Application;

public sealed record SlaTemplateCard(string Id, string Name, string Summary, bool Applied);

public sealed class SlaUseCases(ISlaStore store, TimeProvider clock, DeskDbGate gate) : ISlaClocks
{
    public async Task<IReadOnlyList<SlaTemplateCard>> Templates(Actor actor)
    {
        await using var hold = await gate.EnterAsync();
        await RequireInstalled();
        var current = await store.Current(actor.OrganizationId);
        return SlaTemplates.All.Select(template => new SlaTemplateCard(template.Id, template.Name, template.Summary, current?.TemplateId == template.Id)).ToList();
    }

    public async Task Apply(Actor actor, string templateId)
    {
        await using var hold = await gate.EnterAsync();
        await RequireInstalled();
        var template = SlaTemplates.Require(templateId);
        var current = await store.Current(actor.OrganizationId);
        if (current is not null)
        {
            store.Remove(current);
        }
        store.Add(AppliedSla.From(template, actor.OrganizationId, clock.GetUtcNow()));
        await store.Save();
    }

    public async Task Attach(Actor actor, Guid ticketId, DateTimeOffset openedAt)
    {
        await using var hold = await gate.EnterAsync();
        if (!await store.IsInstalled())
        {
            return;
        }
        if (await store.FindClock(actor.OrganizationId, ticketId) is not null)
        {
            return;
        }
        var sla = await store.Current(actor.OrganizationId);
        if (sla is null)
        {
            return;
        }
        store.AddClock(SlaClock.Start(ticketId, actor.OrganizationId, sla, openedAt));
    }

    public async Task NoteReply(Actor actor, Guid ticketId, DateTimeOffset at, string senderType)
    {
        await using var hold = await gate.EnterAsync();
        if (!SlaClock.IsServiceReply(senderType))
        {
            return;
        }
        var row = await OpenClock(actor, ticketId);
        row?.NoteServiceReply(at);
    }

    public async Task NoteSolved(Actor actor, Guid ticketId, DateTimeOffset at, string status)
    {
        await using var hold = await gate.EnterAsync();
        if (!SlaClock.IsSolved(status))
        {
            return;
        }
        var row = await OpenClock(actor, ticketId);
        row?.MeetSolution(at);
    }

    public async Task<SlaClockView?> ForTicket(Actor actor, Guid ticketId, DateTimeOffset now)
    {
        await using var hold = await gate.EnterAsync();
        var row = await OpenClock(actor, ticketId);
        if (row is null)
        {
            return null;
        }
        if (row.Evaluate(now))
        {
            await store.Save();
        }
        return new SlaClockView(
            row.SlaName,
            row.ResponseDue,
            row.ResponseMetAt is not null,
            row.UpdateDue,
            row.UpdateMetAt is not null,
            row.SolutionDue,
            row.SolutionMetAt is not null,
            row.Escalation);
    }

    private async Task<SlaClock?> OpenClock(Actor actor, Guid ticketId)
    {
        if (!await store.IsInstalled())
        {
            return null;
        }
        return await store.FindClock(actor.OrganizationId, ticketId);
    }

    private async Task RequireInstalled()
    {
        if (!await store.IsInstalled())
        {
            throw new OtaiDeskRejectedException("Install the SLA package first.");
        }
    }
}
