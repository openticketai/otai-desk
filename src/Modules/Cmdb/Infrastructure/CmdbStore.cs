using Microsoft.EntityFrameworkCore;
using OtaiDesk.Data;
using OtaiDesk.Domain;
using OtaiDesk.Modules.Cmdb.Application;
using OtaiDesk.Modules.Cmdb.Domain;

namespace OtaiDesk.Modules.Cmdb.Infrastructure;

public sealed class CmdbStore(OtaiDeskDb db) : ICmdbStore
{
    public Task<bool> IsInstalled() => db.PackageInstalls.AnyAsync(row => row.Id == PackageCatalog.Cmdb.Id);

    public async Task EnsureBuiltIn(Guid organizationId)
    {
        var file = CmdbCatalogFile.Read();
        var classes = await db.Set<CiClassRow>().Where(row => row.OrganizationId == organizationId).ToListAsync();
        foreach (var entry in file.Classes)
        {
            var name = Required(entry.Name, "class");
            if (classes.All(row => row.Name != name))
            {
                var row = new CiClassRow { Id = Guid.NewGuid(), OrganizationId = organizationId, Name = name };
                db.Set<CiClassRow>().Add(row);
                classes.Add(row);
            }
        }
        foreach (var entry in file.Classes)
        {
            var row = classes.Single(item => item.Name == entry.Name.Trim());
            row.ParentId = entry.Parent is null ? null : classes.Single(item => item.Name == Required(entry.Parent, "parent")).Id;
        }
        var attributes = await db.Set<CiFactRow>().Where(row => row.OrganizationId == organizationId).ToListAsync();
        foreach (var entry in file.Classes)
        {
            var owner = classes.Single(item => item.Name == entry.Name.Trim());
            foreach (var attribute in entry.Attributes)
            {
                var name = Required(attribute.Name, "attribute");
                if (attributes.Any(row => row.ClassId == owner.Id && row.Name == name))
                {
                    continue;
                }
                var kind = FieldCatalog.RequireType(attribute.Type).ValueKind;
                Guid? target = null;
                if (kind == FieldCatalog.ConfigurationItem.ValueKind)
                {
                    target = classes.Single(item => item.Name == Required(attribute.Class, "class")).Id;
                }
                var row = new CiFactRow
                {
                    Id = Guid.NewGuid(),
                    OrganizationId = organizationId,
                    ClassId = owner.Id,
                    Name = name,
                    Label = Required(attribute.Label, "label"),
                    ValueKind = kind,
                    GroupName = Required(attribute.Group, "group"),
                    TargetClassId = target,
                };
                db.Set<CiFactRow>().Add(row);
                attributes.Add(row);
            }
        }
        foreach (var entry in file.Classes)
        {
            var owner = classes.Single(item => item.Name == entry.Name.Trim());
            if (entry.Screen.Count == 0 || await db.Set<CiCardRow>().AnyAsync(row => row.ClassId == owner.Id))
            {
                continue;
            }
            var position = 0;
            foreach (var card in entry.Screen)
            {
                if (card.Span is < 1 or > 4)
                {
                    throw new OtaiDeskRejectedException("A card spans 1 to 4 columns");
                }
                db.Set<CiCardRow>().Add(new CiCardRow
                {
                    Id = Guid.NewGuid(),
                    OrganizationId = organizationId,
                    ClassId = owner.Id,
                    Title = Required(card.Title, "title"),
                    Span = card.Span,
                    Position = position,
                    FieldsJson = CmdbCatalogFile.Fields(card.Fields),
                });
                position++;
            }
        }
        foreach (var entry in file.Classes)
        {
            foreach (var attribute in entry.Attributes)
            {
                await PrivilegeRows.EnsurePair(db, "cmdb", PrivilegeCatalog.Key(entry.Name, attribute.Name), attribute.Label, entry.Name.Trim());
            }
        }
        await db.SaveChangesAsync();
    }

    public async Task<IReadOnlyList<CiClass>> Classes(Guid organizationId) =>
        (await db.Set<CiClassRow>().Where(row => row.OrganizationId == organizationId).OrderBy(row => row.Name).ToListAsync()).Select(Map).ToList();

    public async Task<CiClass?> FindClass(Guid organizationId, Guid id)
    {
        var row = await db.Set<CiClassRow>().FirstOrDefaultAsync(item => item.OrganizationId == organizationId && item.Id == id);
        return row is null ? null : new CiClass(row.Id, row.OrganizationId, row.Name, row.ParentId);
    }

    public void AddClass(CiClass row) => db.Set<CiClassRow>().Add(new CiClassRow
    {
        Id = row.Id,
        OrganizationId = row.OrganizationId,
        Name = row.Name,
        ParentId = row.ParentId,
    });

    public void SetParent(Guid organizationId, Guid id, Guid? parentId)
    {
        var row = db.Set<CiClassRow>().First(item => item.OrganizationId == organizationId && item.Id == id);
        row.ParentId = parentId;
    }

    public async Task<IReadOnlyList<CiFact>> Attributes(Guid organizationId) =>
        (await db.Set<CiFactRow>().Where(row => row.OrganizationId == organizationId).OrderBy(row => row.Name).ToListAsync()).Select(Map).ToList();

    public async Task AddAttribute(CiFact row)
    {
        db.Set<CiFactRow>().Add(new CiFactRow
        {
            Id = row.Id,
            OrganizationId = row.OrganizationId,
            ClassId = row.ClassId,
            Name = row.Name,
            Label = row.Label,
            ValueKind = row.ValueKind,
            GroupName = row.GroupName,
            TargetClassId = row.TargetClassId,
        });
        var owner = await db.Set<CiClassRow>().FirstAsync(item => item.Id == row.ClassId);
        await PrivilegeRows.EnsurePair(db, "cmdb", PrivilegeCatalog.Key(owner.Name, row.Name), row.Label, owner.Name);
    }

    public async Task<IReadOnlyList<CiCard>> Cards(Guid organizationId, Guid classId) =>
        (await db.Set<CiCardRow>().Where(row => row.OrganizationId == organizationId && row.ClassId == classId).OrderBy(row => row.Position).ToListAsync()).Select(Map).ToList();

    public void AddCard(CiCard row) => db.Set<CiCardRow>().Add(new CiCardRow
    {
        Id = row.Id,
        OrganizationId = row.OrganizationId,
        ClassId = row.ClassId,
        Title = row.Title,
        Span = row.Span,
        Position = row.Position,
        FieldsJson = CmdbCatalogFile.Fields(row.Fields),
    });

    public async Task<IReadOnlyList<CiItem>> Items(Guid organizationId) =>
        (await db.Set<CiItemRow>().Where(row => row.OrganizationId == organizationId && row.ArchivedAt == null).OrderBy(row => row.Number).ToListAsync()).Select(Map).ToList();

    public async Task<CiItem?> FindItem(Guid organizationId, Guid id)
    {
        var row = await db.Set<CiItemRow>().FirstOrDefaultAsync(item => item.OrganizationId == organizationId && item.Id == id && item.ArchivedAt == null);
        return row is null ? null : new CiItem(row.Id, row.OrganizationId, row.ClassId, row.Name, row.Number, row.ArchivedAt);
    }

    public void AddItem(CiItem row) => db.Set<CiItemRow>().Add(new CiItemRow
    {
        Id = row.Id,
        OrganizationId = row.OrganizationId,
        ClassId = row.ClassId,
        Name = row.Name,
        Number = row.Number,
    });

    public void UpdateItem(CiItem row)
    {
        var stored = db.Set<CiItemRow>().First(item => item.Id == row.Id);
        stored.Name = row.Name;
        stored.Number = row.Number;
        stored.ClassId = row.ClassId;
    }

    public async Task<IReadOnlyDictionary<Guid, string>> Values(Guid itemId) =>
        await db.Set<CiValueRow>().Where(row => row.ItemId == itemId).ToDictionaryAsync(row => row.AttributeId, row => row.Value);

    public void ReplaceValues(Guid itemId, IReadOnlyList<CiValue> values)
    {
        db.Set<CiValueRow>().RemoveRange(db.Set<CiValueRow>().Where(row => row.ItemId == itemId));
        foreach (var value in values)
        {
            db.Set<CiValueRow>().Add(new CiValueRow { Id = value.Id, ItemId = value.ItemId, AttributeId = value.AttributeId, Value = value.Value });
        }
    }

    public async Task<IReadOnlyList<CiItem>> Referring(Guid organizationId, Guid itemId)
    {
        var token = itemId.ToString();
        var attributeIds = db.Set<CiFactRow>()
            .Where(row => row.OrganizationId == organizationId && row.ValueKind == FieldCatalog.ConfigurationItem.ValueKind)
            .Select(row => row.Id);
        var itemIds = db.Set<CiValueRow>().Where(row => attributeIds.Contains(row.AttributeId) && row.Value == token).Select(row => row.ItemId);
        var rows = await db.Set<CiItemRow>().Where(row => itemIds.Contains(row.Id) && row.ArchivedAt == null).ToListAsync();
        return rows.Select(Map).ToList();
    }

    public async Task<IReadOnlyList<Guid>> TicketIds(Guid itemId) =>
        await db.Set<CiTicketRow>().Where(row => row.ItemId == itemId).Select(row => row.TicketId).ToListAsync();

    public void LinkTicket(Guid itemId, Guid ticketId)
    {
        if (!db.Set<CiTicketRow>().Any(row => row.ItemId == itemId && row.TicketId == ticketId))
        {
            db.Set<CiTicketRow>().Add(new CiTicketRow { ItemId = itemId, TicketId = ticketId });
        }
    }

    public Task Save() => db.SaveChangesAsync();

    private static CiClass Map(CiClassRow row) => new(row.Id, row.OrganizationId, row.Name, row.ParentId);

    private static CiFact Map(CiFactRow row) =>
        new(row.Id, row.OrganizationId, row.ClassId, row.Name, row.Label, row.ValueKind, row.GroupName, row.TargetClassId);

    private static CiCard Map(CiCardRow row) =>
        new(row.Id, row.OrganizationId, row.ClassId, row.Title, row.Span, row.Position, CmdbCatalogFile.Fields(row.FieldsJson));

    private static CiItem Map(CiItemRow row) => new(row.Id, row.OrganizationId, row.ClassId, row.Name, row.Number, row.ArchivedAt);

    private static string Required(string? raw, string field)
    {
        var value = raw?.Trim() ?? "";
        if (value.Length == 0)
        {
            throw new OtaiDeskRejectedException($"{field} is required");
        }
        return value;
    }
}
