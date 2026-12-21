using OtaiDesk.Domain;

namespace OtaiDesk.Modules.Views.Domain;

public static class ViewEngine
{
    public static void Check(ViewSpec spec, IReadOnlySet<string> allowed)
    {
        if (spec.Columns.Count == 0)
        {
            throw new OtaiDeskRejectedException("Pick a column");
        }
        var seen = new HashSet<string>(StringComparer.Ordinal);
        foreach (var column in spec.Columns)
        {
            RequireField(column, allowed);
            if (!seen.Add(column))
            {
                throw new OtaiDeskRejectedException($"Column {column} is repeated");
            }
        }
        foreach (var filter in spec.Filters)
        {
            RequireField(filter.Field, allowed);
            if (filter.Operator is not ("equals" or "contains"))
            {
                throw new OtaiDeskRejectedException($"Filter {filter.Operator} is not allowed");
            }
            if (filter.Value.Trim().Length == 0)
            {
                throw new OtaiDeskRejectedException("Filter value is required");
            }
        }
        RequireField(spec.Sort.Field, allowed);
    }

    public static IReadOnlyList<ViewRecord> Apply(ViewSpec spec, IReadOnlyList<ViewRecord> rows, Guid actorId)
    {
        var filtered = rows.Where(row => spec.Filters.All(filter => Matches(row, filter, actorId))).ToList();
        IOrderedEnumerable<ViewRecord> ordered = spec.Sort.Descending
            ? filtered.OrderByDescending(row => SortKey(row, spec.Sort.Field), StringComparer.OrdinalIgnoreCase)
            : filtered.OrderBy(row => SortKey(row, spec.Sort.Field), StringComparer.OrdinalIgnoreCase);
        return ordered.ThenBy(row => row.Id, StringComparer.Ordinal).ToList();
    }

    private static bool Matches(ViewRecord row, ViewFilter filter, Guid actorId)
    {
        row.Cells.TryGetValue(filter.Field, out var cell);
        var text = cell?.Text ?? "";
        var sortKey = cell?.SortKey ?? "";
        if (filter.Value.Equals("me", StringComparison.OrdinalIgnoreCase) && filter.Field is "assignee" or "requester")
        {
            return filter.Operator == "equals" && sortKey.Equals(actorId.ToString(), StringComparison.OrdinalIgnoreCase);
        }
        return filter.Operator switch
        {
            "equals" => text.Equals(filter.Value, StringComparison.OrdinalIgnoreCase),
            "contains" => text.Contains(filter.Value, StringComparison.OrdinalIgnoreCase),
            _ => throw new OtaiDeskRejectedException($"Filter {filter.Operator} is not allowed"),
        };
    }

    private static string SortKey(ViewRecord row, string field)
    {
        return row.Cells.TryGetValue(field, out var cell) ? cell.SortKey : "";
    }

    private static void RequireField(string field, IReadOnlySet<string> allowed)
    {
        if (!allowed.Contains(field))
        {
            throw new OtaiDeskRejectedException($"Unknown field: {field}");
        }
    }
}

public static class ViewFields
{
    public static IReadOnlyList<ViewField> For(string objectKind) => objectKind switch
    {
        ViewObjects.Faq => [new("question", "Question"), new("answer", "Answer"), new("updated", "Updated")],
        ViewObjects.Account => [new("name", "Name"), new("domain", "Domain"), new("created", "Created")],
        ViewObjects.ConfigurationItem => [new("number", "Number"), new("name", "Name"), new("class", "Class")],
        _ => throw new OtaiDeskRejectedException($"Unknown object: {objectKind}"),
    };
}
