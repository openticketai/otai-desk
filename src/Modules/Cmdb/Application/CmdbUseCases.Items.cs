using OtaiDesk.Domain;
using OtaiDesk.Modules.Cmdb.Domain;
using OtaiDesk.Modules.Tickets.Contracts;
using OtaiDesk.Shared;

namespace OtaiDesk.Modules.Cmdb.Application;

public sealed partial class CmdbUseCases
{
    public async Task<Guid> SaveItem(Actor actor, Guid? itemId, Guid classId, string name, string number, IReadOnlyDictionary<string, string> attributes)
    {
        await using var hold = await gate.EnterAsync();
        Require(actor, Rights.TicketsWrite);
        await RequireInstalled();
        var classes = await store.Classes(actor.OrganizationId);
        var definitions = Effective(classId, classes, await store.Attributes(actor.OrganizationId));
        var itemName = Required(name, "name");
        var itemNumber = Required(number, "number");
        var items = await store.Items(actor.OrganizationId);
        if (items.Any(row => row.Id != itemId && row.Number.Equals(itemNumber, StringComparison.OrdinalIgnoreCase)))
        {
            throw new OtaiDeskRejectedException($"Number {itemNumber} is already used");
        }
        var id = itemId ?? Guid.NewGuid();
        if (itemId is Guid existing)
        {
            var current = await store.FindItem(actor.OrganizationId, existing) ?? throw new OtaiDeskRejectedException("Unknown configuration item");
            store.UpdateItem(current with { ClassId = classId, Name = itemName, Number = itemNumber });
        }
        else
        {
            store.AddItem(new CiItem(id, actor.OrganizationId, classId, itemName, itemNumber, null));
        }
        store.ReplaceValues(id, await CheckedValues(actor.OrganizationId, id, classes, definitions, attributes));
        await store.Save();
        return id;
    }

    public async Task<ItemEditor> Editor(Actor actor, Guid classId, Guid? itemId)
    {
        await using var hold = await gate.EnterAsync();
        Require(actor, Rights.TicketsRead);
        await RequireInstalled();
        var classes = await store.Classes(actor.OrganizationId);
        var itemClass = classes.FirstOrDefault(row => row.Id == classId) ?? throw new OtaiDeskRejectedException("Unknown class");
        var definitions = Effective(classId, classes, await store.Attributes(actor.OrganizationId));
        var parents = classes.ToDictionary(row => row.Id, row => row.ParentId);
        var items = await store.Items(actor.OrganizationId);
        CiItem? item = null;
        IReadOnlyDictionary<Guid, string> stored = new Dictionary<Guid, string>();
        if (itemId is Guid id)
        {
            item = await store.FindItem(actor.OrganizationId, id) ?? throw new OtaiDeskRejectedException("Unknown configuration item");
            stored = await store.Values(id);
        }
        var fields = new List<ItemField>();
        foreach (var definition in definitions)
        {
            stored.TryGetValue(definition.Id, out var value);
            var choices = new List<FieldChoice>();
            if (definition.TargetClassId is Guid target)
            {
                var allowed = ClassTree.Descendants(target, parents);
                choices.AddRange(items.Where(row => allowed.Contains(row.ClassId) && row.Id != itemId).Select(row => new FieldChoice(row.Id.ToString(), $"{row.Number} {row.Name}")));
            }
            fields.Add(new ItemField(definition.Name, definition.Label, FieldCatalog.RequireType(definition.ValueKind).PrimaryInput, value, choices));
        }
        return new ItemEditor(classId, itemClass.Name, item?.Id, item?.Name ?? "", item?.Number ?? "", fields);
    }

    public async Task<OpenItem> Open(Actor actor, Guid itemId)
    {
        await using var hold = await gate.EnterAsync();
        Require(actor, Rights.TicketsRead);
        await RequireInstalled();
        var classes = await store.Classes(actor.OrganizationId);
        var names = classes.ToDictionary(row => row.Id, row => row.Name);
        var item = await store.FindItem(actor.OrganizationId, itemId) ?? throw new OtaiDeskRejectedException("Unknown configuration item");
        var definitions = Effective(item.ClassId, classes, await store.Attributes(actor.OrganizationId));
        var stored = await store.Values(item.Id);
        var items = await store.Items(actor.OrganizationId);
        var byId = items.ToDictionary(row => row.Id);
        var shown = definitions.Select(definition => Shown(definition, stored, byId)).ToList();
        var cards = names[item.ClassId] == ClassTree.Computer ? [] : await Cards(actor.OrganizationId, item.ClassId, definitions);
        var related = (await store.Referring(actor.OrganizationId, item.Id)).Select(row => new RelatedItem(row.Id, names[row.ClassId], row.Name, row.Number)).ToList();
        return new OpenItem(item.Id, item.ClassId, names[item.ClassId], item.Name, item.Number, names[item.ClassId] == ClassTree.Computer, shown, cards, related, await Linked(actor, item.Id));
    }

    public async Task LinkTicket(Actor actor, Guid itemId, string ticketNumber)
    {
        await using var hold = await gate.EnterAsync();
        Require(actor, Rights.TicketsWrite);
        await RequireInstalled();
        _ = await store.FindItem(actor.OrganizationId, itemId) ?? throw new OtaiDeskRejectedException("Unknown configuration item");
        var number = Required(ticketNumber, "ticket");
        var hits = await tickets.Search(actor, new TicketQuery([new TicketClause("number", "equals", number)]));
        var hit = hits.FirstOrDefault(row => row.Number.Equals(number, StringComparison.OrdinalIgnoreCase)) ?? throw new OtaiDeskRejectedException($"Unknown ticket: {number}");
        store.LinkTicket(itemId, hit.Id);
        await store.Save();
    }

    private async Task<IReadOnlyList<CiValue>> CheckedValues(Guid organizationId, Guid itemId, IReadOnlyList<CiClass> classes, IReadOnlyList<CiFact> definitions, IReadOnlyDictionary<string, string> attributes)
    {
        var byName = definitions.ToDictionary(row => row.Name);
        var parents = classes.ToDictionary(row => row.Id, row => row.ParentId);
        var values = new List<CiValue>();
        foreach (var (name, raw) in attributes)
        {
            if (!byName.TryGetValue(name, out var definition))
            {
                throw new OtaiDeskRejectedException($"Unknown attribute: {name}");
            }
            var text = raw.Trim();
            if (text.Length == 0)
            {
                continue;
            }
            if (definition.ValueKind == FieldCatalog.ConfigurationItem.ValueKind)
            {
                await RequireReference(organizationId, itemId, definition, text, classes, parents);
            }
            else
            {
                AttributeKinds.CheckValue(new AttributeDefinitionSnapshot(definition.Name, definition.ValueKind, false, null), text);
            }
            values.Add(new CiValue(Guid.NewGuid(), itemId, definition.Id, text));
        }
        return values;
    }

    private async Task RequireReference(Guid organizationId, Guid itemId, CiFact definition, string text, IReadOnlyList<CiClass> classes, IReadOnlyDictionary<Guid, Guid?> parents)
    {
        if (!Guid.TryParse(text, out var targetId) || targetId == itemId)
        {
            throw new OtaiDeskRejectedException($"{definition.Label} must be a {classes.First(row => row.Id == definition.TargetClassId).Name}");
        }
        var target = await store.FindItem(organizationId, targetId) ?? throw new OtaiDeskRejectedException($"{definition.Label} must be a {classes.First(row => row.Id == definition.TargetClassId).Name}");
        var allowed = ClassTree.Descendants(definition.TargetClassId ?? Guid.Empty, parents);
        if (!allowed.Contains(target.ClassId))
        {
            throw new OtaiDeskRejectedException($"{definition.Label} must be a {classes.First(row => row.Id == definition.TargetClassId).Name}");
        }
    }

    private async Task<IReadOnlyList<ShownCard>> Cards(Guid organizationId, Guid classId, IReadOnlyList<CiFact> definitions)
    {
        var stored = await store.Cards(organizationId, classId);
        if (stored.Count > 0)
        {
            return stored.Select(card => new ShownCard(card.Title, card.Span, card.Fields)).ToList();
        }
        return definitions.GroupBy(row => row.GroupName).Select(group => new ShownCard(group.Key, 2, Pairs(group.Select(row => row.Name)))).ToList();
    }

    private async Task<IReadOnlyList<LinkedTicket>> Linked(Actor actor, Guid itemId)
    {
        var ids = await store.TicketIds(itemId);
        if (ids.Count == 0)
        {
            return [];
        }
        var hits = await tickets.Search(actor, new TicketQuery([]));
        return hits.Where(hit => ids.Contains(hit.Id)).Select(hit => new LinkedTicket(hit.Id, hit.Number, hit.Title, hit.Status)).ToList();
    }

    private static ShownFact Shown(CiFact definition, IReadOnlyDictionary<Guid, string> stored, IReadOnlyDictionary<Guid, CiItem> items)
    {
        stored.TryGetValue(definition.Id, out var value);
        string? display = value;
        if (definition.ValueKind == FieldCatalog.ConfigurationItem.ValueKind && Guid.TryParse(value, out var id) && items.TryGetValue(id, out var item))
        {
            display = item.Name;
        }
        return new ShownFact(definition.Name, definition.Label, definition.GroupName, value, display);
    }

    private static IReadOnlyList<IReadOnlyList<string>> Pairs(IEnumerable<string> names)
    {
        var list = names.ToList();
        var rows = new List<IReadOnlyList<string>>();
        for (var index = 0; index < list.Count; index += 2)
        {
            rows.Add(list.Skip(index).Take(2).ToList());
        }
        return rows;
    }
}
