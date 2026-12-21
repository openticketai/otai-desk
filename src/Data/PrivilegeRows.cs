using Microsoft.EntityFrameworkCore;
using OtaiDesk.Domain;

namespace OtaiDesk.Data;

public static class PrivilegeRows
{
    public static async Task EnsurePair(OtaiDeskDb db, string scope, string key, string label, string? owner)
    {
        await Ensure(db, PrivilegeCatalog.Name(scope, key, false), PrivilegeCatalog.Describe(label, false, owner), read: true);
        await Ensure(db, PrivilegeCatalog.Name(scope, key, true), PrivilegeCatalog.Describe(label, true, owner), read: false);
    }

    private static async Task Ensure(OtaiDeskDb db, string name, string description, bool read)
    {
        var row = await db.Rights.FirstOrDefaultAsync(item => item.Name == name);
        if (row is null)
        {
            row = new RightRow { Id = Guid.NewGuid(), Name = name, Description = description };
            db.Rights.Add(row);
        }
        else if (row.Description.Length == 0)
        {
            row.Description = description;
        }
        var follow = read ? Rights.TicketsRead : Rights.TicketsWrite;
        var roles = await db.Roles.Include(role => role.Rights).Where(role => role.ArchivedAt == null).ToListAsync();
        foreach (var role in roles)
        {
            if (role.Rights.Count == 0 || role.Rights.Any(right => right.Name == name))
            {
                continue;
            }
            if (role.Rights.Any(right => right.Name == follow || right.Name == Rights.UsersManage))
            {
                role.Rights.Add(row);
            }
        }
        await db.SaveChangesAsync();
    }
}
