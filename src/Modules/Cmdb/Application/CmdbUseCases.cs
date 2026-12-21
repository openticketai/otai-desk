using OtaiDesk.Data;
using OtaiDesk.Domain;
using OtaiDesk.Modules.Cmdb.Contracts;
using OtaiDesk.Modules.Cmdb.Domain;
using OtaiDesk.Modules.Tickets.Contracts;
using OtaiDesk.Shared;

namespace OtaiDesk.Modules.Cmdb.Application;

public sealed partial class CmdbUseCases(ICmdbStore store, ITicketCatalog tickets, DeskDbGate gate) : ICmdbCatalog
{
    public async Task<IReadOnlyList<CmdbHit>> List(Actor actor)
    {
        await using var hold = await gate.EnterAsync();
        if (!actor.Rights.Contains(Rights.TicketsRead) || !await store.IsInstalled())
        {
            return [];
        }
        var names = (await store.Classes(actor.OrganizationId)).ToDictionary(row => row.Id, row => row.Name);
        var items = await store.Items(actor.OrganizationId);
        return items.Select(item => new CmdbHit(item.Id, item.Number, item.Name, names[item.ClassId])).ToList();
    }

    public async Task EnsureCatalog(Actor actor)
    {
        await using var hold = await gate.EnterAsync();
        Require(actor, Rights.TicketsRead);
        await RequireInstalled();
        await store.EnsureBuiltIn(actor.OrganizationId);
    }

    public async Task<IReadOnlyList<ClassRow>> Classes(Actor actor)
    {
        await using var hold = await gate.EnterAsync();
        Require(actor, Rights.TicketsRead);
        await RequireInstalled();
        var classes = await store.Classes(actor.OrganizationId);
        var names = classes.ToDictionary(row => row.Id, row => row.Name);
        return classes.Select(row => new ClassRow(row.Id, row.Name, row.ParentId, row.ParentId is Guid parent ? names[parent] : null)).ToList();
    }

    public async Task<Guid> CreateClass(Actor actor, string name, Guid? parentId)
    {
        await using var hold = await gate.EnterAsync();
        Require(actor, Rights.TicketsWrite);
        await RequireInstalled();
        var classes = await store.Classes(actor.OrganizationId);
        var trimmed = Required(name, "name");
        if (classes.Any(row => row.Name.Equals(trimmed, StringComparison.OrdinalIgnoreCase)))
        {
            throw new OtaiDeskRejectedException($"Class {trimmed} already exists");
        }
        if (parentId is Guid parent && classes.All(row => row.Id != parent))
        {
            throw new OtaiDeskRejectedException("Unknown class");
        }
        var id = Guid.NewGuid();
        var parents = classes.ToDictionary(row => row.Id, row => row.ParentId);
        parents[id] = parentId;
        _ = ClassTree.Chain(id, parents);
        store.AddClass(new CiClass(id, actor.OrganizationId, trimmed, parentId));
        await store.Save();
        return id;
    }

    public async Task SetParent(Actor actor, Guid classId, Guid? parentId)
    {
        await using var hold = await gate.EnterAsync();
        Require(actor, Rights.TicketsWrite);
        await RequireInstalled();
        var classes = await store.Classes(actor.OrganizationId);
        if (classes.All(row => row.Id != classId) || (parentId is Guid parent && classes.All(row => row.Id != parent)))
        {
            throw new OtaiDeskRejectedException("Unknown class");
        }
        var parents = classes.ToDictionary(row => row.Id, row => row.Id == classId ? parentId : row.ParentId);
        _ = ClassTree.Chain(classId, parents);
        store.SetParent(actor.OrganizationId, classId, parentId);
        await store.Save();
    }

    public async Task AddAttribute(Actor actor, Guid classId, string name, string label, string valueKind, string groupName, Guid? targetClassId)
    {
        await using var hold = await gate.EnterAsync();
        Require(actor, Rights.TicketsWrite);
        await RequireInstalled();
        var classes = await store.Classes(actor.OrganizationId);
        var attributes = await store.Attributes(actor.OrganizationId);
        if (classes.All(row => row.Id != classId))
        {
            throw new OtaiDeskRejectedException("Unknown class");
        }
        var trimmed = Required(name, "name");
        if (trimmed is ClassTree.Name or ClassTree.Number || Effective(classId, classes, attributes).Any(row => row.Name == trimmed))
        {
            throw new OtaiDeskRejectedException($"Unknown attribute: {trimmed}");
        }
        var kind = FieldCatalog.RequireType(valueKind).ValueKind;
        if (kind == FieldCatalog.ConfigurationItem.ValueKind)
        {
            if (targetClassId is not Guid target || classes.All(row => row.Id != target))
            {
                throw new OtaiDeskRejectedException("A configuration item attribute names a class");
            }
        }
        else if (targetClassId is not null)
        {
            throw new OtaiDeskRejectedException("A configuration item attribute names a class");
        }
        await store.AddAttribute(new CiFact(Guid.NewGuid(), actor.OrganizationId, classId, trimmed, Required(label, "label"), kind, Required(groupName, "group"), targetClassId));
        await store.Save();
    }

    public async Task AddCard(Actor actor, Guid classId, string title, int span, IReadOnlyList<IReadOnlyList<string>> fields)
    {
        await using var hold = await gate.EnterAsync();
        Require(actor, Rights.TicketsWrite);
        await RequireInstalled();
        if (span is < 1 or > 4 || fields.Count == 0 || fields.Any(row => row.Count == 0))
        {
            throw new OtaiDeskRejectedException("A card spans 1 to 4 columns");
        }
        var classes = await store.Classes(actor.OrganizationId);
        var allowed = Effective(classId, classes, await store.Attributes(actor.OrganizationId)).Select(row => row.Name).Append(ClassTree.Name).Append(ClassTree.Number).ToHashSet(StringComparer.Ordinal);
        if (fields.SelectMany(row => row).Any(key => !allowed.Contains(key)))
        {
            throw new OtaiDeskRejectedException("Unknown attribute");
        }
        var position = (await store.Cards(actor.OrganizationId, classId)).Count;
        store.AddCard(new CiCard(Guid.NewGuid(), actor.OrganizationId, classId, Required(title, "title"), span, position, fields));
        await store.Save();
    }

    private async Task RequireInstalled()
    {
        if (!await store.IsInstalled())
        {
            throw new OtaiDeskRejectedException("Install the CMDB package to use Configuration items.");
        }
    }

    private static void Require(Actor actor, string right)
    {
        if (!actor.Rights.Contains(right))
        {
            throw new OtaiDeskRejectedException("You cannot change configuration items");
        }
    }

    private static string Required(string raw, string field)
    {
        var value = raw.Trim();
        if (value.Length == 0)
        {
            throw new OtaiDeskRejectedException($"{field} is required");
        }
        return value;
    }

    private static List<CiFact> Effective(Guid classId, IReadOnlyList<CiClass> classes, IReadOnlyList<CiFact> attributes)
    {
        var parents = classes.ToDictionary(row => row.Id, row => row.ParentId);
        return ClassTree.Chain(classId, parents).SelectMany(id => attributes.Where(row => row.ClassId == id)).ToList();
    }
}
