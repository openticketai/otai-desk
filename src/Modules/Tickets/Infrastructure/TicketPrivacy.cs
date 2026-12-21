using Microsoft.EntityFrameworkCore;
using OtaiDesk.Data;
using OtaiDesk.Modules.Tickets.Contracts;
using OtaiDesk.Modules.Tickets.Domain;

namespace OtaiDesk.Modules.Tickets.Infrastructure;

public sealed class TicketPrivacy(OtaiDeskDb db) : ITicketPrivacy
{
    public async Task Blank(Guid organizationId, Guid userId, string archivedEmail)
    {
        var requested = await db.Set<Ticket>()
            .Include(ticket => ticket.Articles)
            .Include(ticket => ticket.Values)
            .Where(ticket => ticket.OrganizationId == organizationId && ticket.RequesterId == userId)
            .ToListAsync();
        foreach (var ticket in requested)
        {
            ticket.RemoveRequesterData(archivedEmail);
        }
        var authored = await db.Set<Ticket>()
            .Include(ticket => ticket.Articles)
            .Where(ticket => ticket.OrganizationId == organizationId && ticket.RequesterId != userId && ticket.Articles.Any(article => article.AuthorUserId == userId))
            .ToListAsync();
        foreach (var ticket in authored)
        {
            ticket.RemoveAuthoredArticles(userId, archivedEmail);
        }
        await db.SaveChangesAsync();
    }

    public async Task DeleteExpired(Guid organizationId, DateTimeOffset ticketsBefore, DateTimeOffset articlesBefore)
    {
        var tickets = await db.Set<Ticket>()
            .Include(ticket => ticket.Articles)
            .Include(ticket => ticket.Values)
            .Where(ticket => ticket.OrganizationId == organizationId)
            .ToListAsync();
        foreach (var ticket in tickets.Where(ticket => ticket.CreatedAt < ticketsBefore))
        {
            db.RemoveRange(ticket.Articles);
            db.RemoveRange(ticket.Values);
            db.Remove(ticket);
        }
        await db.SaveChangesAsync();
        var remainingIds = tickets.Where(ticket => ticket.CreatedAt >= ticketsBefore).Select(ticket => ticket.Id).ToList();
        var articles = await db.Set<Article>().Where(article => remainingIds.Contains(article.TicketId)).ToListAsync();
        db.RemoveRange(articles.Where(article => article.CreatedAt < articlesBefore));
        await db.SaveChangesAsync();
    }
}
