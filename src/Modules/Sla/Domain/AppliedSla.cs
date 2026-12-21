namespace OtaiDesk.Modules.Sla.Domain;

public sealed class AppliedSla
{
    private AppliedSla(Guid id, Guid organizationId, string templateId, string name, string summary, string timeZone, int responseMinutes, int updateMinutes, int solutionMinutes, string calendar, DateTimeOffset appliedAt)
    {
        Id = id;
        OrganizationId = organizationId;
        TemplateId = templateId;
        Name = name;
        Summary = summary;
        TimeZone = timeZone;
        ResponseMinutes = responseMinutes;
        UpdateMinutes = updateMinutes;
        SolutionMinutes = solutionMinutes;
        Calendar = calendar;
        AppliedAt = appliedAt;
    }

    public Guid Id { get; private set; }
    public Guid OrganizationId { get; private set; }
    public string TemplateId { get; private set; }
    public string Name { get; private set; }
    public string Summary { get; private set; }
    public string TimeZone { get; private set; }
    public int ResponseMinutes { get; private set; }
    public int UpdateMinutes { get; private set; }
    public int SolutionMinutes { get; private set; }
    public string Calendar { get; private set; }
    public DateTimeOffset AppliedAt { get; private set; }

    public static AppliedSla From(SlaTemplate template, Guid organizationId, DateTimeOffset appliedAt)
    {
        return new AppliedSla(
            Guid.NewGuid(),
            organizationId,
            template.Id,
            template.Name,
            template.Summary,
            template.TimeZone,
            template.ResponseMinutes,
            template.UpdateMinutes,
            template.SolutionMinutes,
            template.Calendar,
            appliedAt);
    }

    public DateTimeOffset ResponseDue(DateTimeOffset openedAt) => WorkCalendar.AddMinutes(openedAt, ResponseMinutes, TimeZone, Calendar);

    public DateTimeOffset UpdateDue(DateTimeOffset openedAt) => WorkCalendar.AddMinutes(openedAt, UpdateMinutes, TimeZone, Calendar);

    public DateTimeOffset SolutionDue(DateTimeOffset openedAt) => WorkCalendar.AddMinutes(openedAt, SolutionMinutes, TimeZone, Calendar);
}
