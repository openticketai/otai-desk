using OtaiDesk.Domain;

namespace OtaiDesk.Modules.Cmdb.Domain;

public static class ClassTree
{
    public const string Computer = "Computer";
    public const string Name = "name";
    public const string Number = "number";

    public static IReadOnlyList<Guid> Chain(Guid classId, IReadOnlyDictionary<Guid, Guid?> parents)
    {
        var chain = new List<Guid>();
        var seen = new HashSet<Guid>();
        Guid? current = classId;
        while (current is Guid id)
        {
            if (!parents.TryGetValue(id, out var parent))
            {
                throw new OtaiDeskRejectedException("Unknown class");
            }
            if (!seen.Add(id))
            {
                throw new OtaiDeskRejectedException("A class parent loops");
            }
            chain.Add(id);
            current = parent;
        }
        chain.Reverse();
        return chain;
    }

    public static IReadOnlyList<Guid> Descendants(Guid root, IReadOnlyDictionary<Guid, Guid?> parents)
    {
        if (!parents.ContainsKey(root))
        {
            throw new OtaiDeskRejectedException("Unknown class");
        }
        var result = new List<Guid> { root };
        var grew = true;
        while (grew)
        {
            grew = false;
            foreach (var (id, parent) in parents)
            {
                if (parent is Guid owner && result.Contains(owner) && !result.Contains(id))
                {
                    result.Add(id);
                    grew = true;
                }
            }
        }
        return result;
    }
}
