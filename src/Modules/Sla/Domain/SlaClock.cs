namespace OtaiDesk.Modules.Sla.Domain;

public sealed class SlaClock
{
    private SlaClock(Guid ticketId, Guid organizationId, string slaName, DateTimeOffset responseDue, DateTimeOffset updateDue, DateTimeOffset solutionDue)
    {
        TicketId = ticketId;
        OrganizationId = organizationId;
        SlaName = slaName;
        ResponseDue = responseDue;
        UpdateDue = updateDue;
        SolutionDue = solutionDue;
    }

    public Guid TicketId { get; private set; }
    public Guid OrganizationId { get; private set; }
    public string SlaName { get; private set; }
    public DateTimeOffset ResponseDue { get; private set; }
    public DateTimeOffset UpdateDue { get; private set; }
    public DateTimeOffset SolutionDue { get; private set; }
    public DateTimeOffset? ResponseMetAt { get; private set; }
    public DateTimeOffset? UpdateMetAt { get; private set; }
    public DateTimeOffset? SolutionMetAt { get; private set; }
    public DateTimeOffset? EscalatedAt { get; private set; }
    public string? Escalation { get; private set; }

    public static SlaClock Start(Guid ticketId, Guid organizationId, AppliedSla sla, DateTimeOffset openedAt)
    {
        return new SlaClock(ticketId, organizationId, sla.Name, sla.ResponseDue(openedAt), sla.UpdateDue(openedAt), sla.SolutionDue(openedAt));
    }

    public static bool IsServiceReply(string senderType)
    {
        var name = senderType.Trim().ToLowerInvariant();
        return name is "agent" or "admin";
    }

    public static bool IsSolved(string status)
    {
        var name = status.Trim().ToLowerInvariant();
        return name is "closed" or "resolved" or "solved";
    }

    public bool NoteServiceReply(DateTimeOffset at)
    {
        if (ResponseMetAt is null)
        {
            ResponseMetAt = at;
            return true;
        }
        if (UpdateMetAt is null)
        {
            UpdateMetAt = at;
            return true;
        }
        return false;
    }

    public bool MeetSolution(DateTimeOffset at)
    {
        var changed = false;
        if (ResponseMetAt is null)
        {
            ResponseMetAt = at;
            changed = true;
        }
        if (UpdateMetAt is null)
        {
            UpdateMetAt = at;
            changed = true;
        }
        if (SolutionMetAt is null)
        {
            SolutionMetAt = at;
            changed = true;
        }
        return changed;
    }

    public bool Evaluate(DateTimeOffset now)
    {
        if (EscalatedAt is not null)
        {
            return false;
        }
        string? reason = null;
        if (ResponseMetAt is null && now > ResponseDue)
        {
            reason = "Response time passed";
        }
        else if (UpdateMetAt is null && now > UpdateDue)
        {
            reason = "Follow-up time passed";
        }
        else if (SolutionMetAt is null && now > SolutionDue)
        {
            reason = "Solution time passed";
        }
        if (reason is null)
        {
            return false;
        }
        EscalatedAt = now;
        Escalation = reason;
        return true;
    }
}
