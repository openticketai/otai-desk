using OtaiDesk.Domain;

namespace OtaiDesk.Modules.Sla.Domain;

public sealed record SlaTemplate(string Id, string Name, string Summary, string TimeZone, int ResponseMinutes, int UpdateMinutes, int SolutionMinutes, string Calendar);

public static class SlaTemplates
{
    private static readonly string Office = WorkCalendar.Write(
    [
        new WorkWindow(DayOfWeek.Monday, 8 * 60, 17 * 60),
        new WorkWindow(DayOfWeek.Tuesday, 8 * 60, 17 * 60),
        new WorkWindow(DayOfWeek.Wednesday, 8 * 60, 17 * 60),
        new WorkWindow(DayOfWeek.Thursday, 8 * 60, 17 * 60),
        new WorkWindow(DayOfWeek.Friday, 8 * 60, 17 * 60),
    ]);

    private static readonly string AllHours = WorkCalendar.Write(
        Enum.GetValues<DayOfWeek>().Select(day => new WorkWindow(day, 0, 1440)).ToList());

    public static readonly SlaTemplate NextBusinessDay = new(
        "next-business-day",
        "Next business day",
        "A reply within 4 working hours. A follow-up within 8. Solved within two working days. Monday to Friday, 08:00–17:00.",
        "Europe/Berlin",
        4 * 60,
        8 * 60,
        16 * 60,
        Office);

    public static readonly SlaTemplate SameDay = new(
        "same-day",
        "Same day",
        "A reply within 1 working hour. A follow-up within 4. Solved the same working day. Monday to Friday, 08:00–17:00.",
        "Europe/Berlin",
        60,
        4 * 60,
        8 * 60,
        Office);

    public static readonly SlaTemplate AlwaysOn = new(
        "always-on",
        "Always on",
        "A reply within 15 minutes. A follow-up within 1 hour. Solved within 4 hours. Nights and weekends count.",
        "UTC",
        15,
        60,
        4 * 60,
        AllHours);

    public static readonly IReadOnlyList<SlaTemplate> All = [NextBusinessDay, SameDay, AlwaysOn];

    public static SlaTemplate Require(string id)
    {
        var template = All.FirstOrDefault(item => item.Id == id);
        return template ?? throw new OtaiDeskRejectedException($"Unknown SLA template: {id}");
    }
}
