using Microsoft.EntityFrameworkCore;
using OtaiDesk.Data;
using OtaiDesk.Modules.Tickets.Application;
using OtaiDesk.Modules.Tickets.Contracts;
using OtaiDesk.Modules.Tickets.Domain;

namespace OtaiDesk.Modules.Tickets.Infrastructure;

public sealed class TicketStore(OtaiDeskDb db) : ITicketStore
{
    public async Task<IReadOnlyList<Ticket>> Search(Guid organizationId, TicketQuery query, Guid actorId) => await Matching(organizationId, query, actorId);

    public async Task<int> Count(Guid organizationId, TicketQuery query, Guid actorId) => (await Matching(organizationId, query, actorId)).Count;

    public async Task<Ticket?> Find(Guid organizationId, Guid id)
    {
        return await db.Set<Ticket>()
            .Include(row => row.Values)
            .Include(row => row.Articles)
            .FirstOrDefaultAsync(row => row.Id == id && row.OrganizationId == organizationId);
    }

    public async Task<int> Count(Guid organizationId) => await db.Set<Ticket>().CountAsync(row => row.OrganizationId == organizationId);

    public void Add(Ticket ticket) => db.Set<Ticket>().Add(ticket);

    public async Task Save() => await db.SaveChangesAsync();

    private async Task<IReadOnlyList<Ticket>> Matching(Guid organizationId, TicketQuery query, Guid actorId)
    {
        var sql = query.Filters.Where(clause => TicketColumns.SqlFields.Contains(clause.Field)).ToList();
        var rest = query.Filters.Where(clause => !TicketColumns.SqlFields.Contains(clause.Field)).ToList();
        IQueryable<Ticket> rows = db.Set<Ticket>().Include(row => row.Values).Where(row => row.OrganizationId == organizationId && row.ArchivedAt == null);
        foreach (var clause in sql)
        {
            rows = TicketQueryFilter.ApplySql(rows, clause);
        }
        var list = await rows.ToListAsync();
        if (rest.Count == 0)
        {
            return list;
        }
        var users = await db.Users.Where(row => row.OrganizationId == organizationId).ToDictionaryAsync(row => row.Id, row => row.DisplayName);
        var definitions = await db.AttributeDefinitions
            .Where(row => row.OrganizationId == organizationId && row.ArchivedAt == null)
            .ToDictionaryAsync(row => row.Id, row => row.Name);
        return list.Where(ticket => rest.All(clause => TicketQueryFilter.MatchesRest(ticket, clause, users, definitions, actorId))).ToList();
    }
}
