using OtaiDesk.Domain;

namespace OtaiDesk.Modules.Sla.Domain;

public sealed record WorkWindow(DayOfWeek Day, int StartMinute, int EndMinute);

public static class WorkCalendar
{
    public static string Write(IReadOnlyList<WorkWindow> windows)
    {
        if (windows.Count == 0)
        {
            throw new OtaiDeskRejectedException("SLA calendar has no working time");
        }
        return string.Join(",", windows.Select(window => $"{(int)window.Day}:{Checked(window).StartMinute}-{window.EndMinute}"));
    }

    public static IReadOnlyList<WorkWindow> Read(string calendar)
    {
        if (string.IsNullOrWhiteSpace(calendar))
        {
            throw new OtaiDeskRejectedException("SLA calendar is missing");
        }
        return calendar.Split(',').Select(Parse).ToList();
    }

    public static TimeZoneInfo Zone(string id)
    {
        if (TimeZoneInfo.TryFindSystemTimeZoneById(id, out var zone))
        {
            return zone;
        }
        if (id == "Europe/Berlin" && TimeZoneInfo.TryFindSystemTimeZoneById("W. Europe Standard Time", out zone))
        {
            return zone;
        }
        throw new OtaiDeskRejectedException($"Unknown time zone: {id}");
    }

    public static DateTimeOffset AddMinutes(DateTimeOffset startUtc, int minutes, string timeZone, string calendar)
    {
        if (minutes < 0)
        {
            throw new OtaiDeskRejectedException("SLA minutes cannot be negative");
        }
        var windows = Read(calendar);
        if (minutes == 0)
        {
            return startUtc;
        }
        var zone = Zone(timeZone);
        var local = TimeZoneInfo.ConvertTime(startUtc, zone).DateTime;
        local = new DateTime(local.Year, local.Month, local.Day, local.Hour, local.Minute, 0, DateTimeKind.Unspecified);
        var remaining = minutes;
        for (var step = 0; step < 4000 && remaining > 0; step++)
        {
            var open = OpenWindow(local, windows);
            if (open is null)
            {
                local = NextOpening(local, windows);
                continue;
            }
            var available = open.EndMinute - MinuteOfDay(local);
            if (available >= remaining)
            {
                local = local.AddMinutes(remaining);
                remaining = 0;
                break;
            }
            remaining -= available;
            local = local.Date.AddMinutes(open.EndMinute);
        }
        if (remaining > 0)
        {
            throw new OtaiDeskRejectedException("SLA calendar has no working time");
        }
        var utc = TimeZoneInfo.ConvertTimeToUtc(DateTime.SpecifyKind(local, DateTimeKind.Unspecified), zone);
        return new DateTimeOffset(utc, TimeSpan.Zero);
    }

    private static WorkWindow Parse(string token)
    {
        var parts = token.Split(':');
        if (parts.Length != 2)
        {
            throw new OtaiDeskRejectedException("SLA calendar is invalid");
        }
        var range = parts[1].Split('-');
        if (range.Length != 2 || !int.TryParse(parts[0], out var day) || !int.TryParse(range[0], out var start) || !int.TryParse(range[1], out var end))
        {
            throw new OtaiDeskRejectedException("SLA calendar is invalid");
        }
        if (day is < 0 or > 6)
        {
            throw new OtaiDeskRejectedException("SLA calendar is invalid");
        }
        return Checked(new WorkWindow((DayOfWeek)day, start, end));
    }

    private static WorkWindow Checked(WorkWindow window)
    {
        if (window.StartMinute < 0 || window.EndMinute > 1440 || window.EndMinute <= window.StartMinute)
        {
            throw new OtaiDeskRejectedException("SLA calendar window is invalid");
        }
        return window;
    }

    private static int MinuteOfDay(DateTime local) => (local.Hour * 60) + local.Minute;

    private static WorkWindow? OpenWindow(DateTime local, IReadOnlyList<WorkWindow> windows)
    {
        var minute = MinuteOfDay(local);
        return windows.FirstOrDefault(window => window.Day == local.DayOfWeek && minute >= window.StartMinute && minute < window.EndMinute);
    }

    private static DateTime NextOpening(DateTime local, IReadOnlyList<WorkWindow> windows)
    {
        for (var day = 0; day < 8; day++)
        {
            var date = local.Date.AddDays(day);
            foreach (var window in windows.Where(item => item.Day == date.DayOfWeek).OrderBy(item => item.StartMinute))
            {
                var start = date.AddMinutes(window.StartMinute);
                if (start >= local)
                {
                    return start;
                }
            }
        }
        throw new OtaiDeskRejectedException("SLA calendar has no working time");
    }
}
