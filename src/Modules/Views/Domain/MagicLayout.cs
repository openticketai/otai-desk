using OtaiDesk.Domain;

namespace OtaiDesk.Modules.Views.Domain;

public sealed record DashboardSpan(int Index, int Width);

public sealed record DashboardShelf(IReadOnlyList<DashboardSpan> Spans);

public static class MagicLayout
{
    public const int Tracks = 4;

    public static int Width(string kind, int columns, int rows)
    {
        if (kind == WidgetKinds.Count || columns == 0)
        {
            return 1;
        }
        if (columns <= 3 && rows <= 6)
        {
            return 2;
        }
        return Tracks;
    }

    public static IReadOnlyList<DashboardShelf> Pack(IReadOnlyList<int> widths)
    {
        var shelves = new List<DashboardShelf>();
        var open = new List<DashboardSpan>();
        var used = 0;
        for (var index = 0; index < widths.Count; index++)
        {
            var width = widths[index];
            if (width is < 1 or > Tracks)
            {
                throw new OtaiDeskRejectedException("A widget does not fit the dashboard");
            }
            if (used > 0 && used + width > Tracks)
            {
                shelves.Add(new DashboardShelf(open));
                open = [];
                used = 0;
            }
            open.Add(new DashboardSpan(index, width));
            used += width;
            if (used == Tracks)
            {
                shelves.Add(new DashboardShelf(open));
                open = [];
                used = 0;
            }
        }
        if (open.Count > 0)
        {
            shelves.Add(new DashboardShelf(open));
        }
        return shelves;
    }
}
