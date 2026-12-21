using Microsoft.EntityFrameworkCore;
using OtaiDesk.Data;
using OtaiDesk.Domain;
using OtaiDesk.Modules.Search.Application;
using OtaiDesk.Modules.Search.Contracts;

namespace OtaiDesk.Modules.Search.Infrastructure;

public sealed class DeskSearchCorpus(OtaiDeskDb db, DeskDbGate gate) : ISearchCorpus
{
    public async Task<SearchCorpus> Collect(Guid organizationId)
    {
        await using var hold = await gate.EnterAsync();
        var records = new List<SearchDocument>();
        records.AddRange(await Tickets(organizationId));
        records.AddRange(await Articles(organizationId));
        records.AddRange(await Faqs(organizationId));
        records.AddRange(await Items(organizationId));
        records.AddRange(await Users(organizationId));
        records.AddRange(await Accounts(organizationId));
        records.AddRange(await Attributes(organizationId));
        records.AddRange(await Roles(organizationId));
        var installed = await db.PackageInstalls.AsNoTracking().Select(row => row.Id).ToListAsync();
        return new SearchCorpus(records, installed.ToHashSet(StringComparer.Ordinal));
    }

    private async Task<IReadOnlyList<SearchDocument>> Tickets(Guid organizationId)
    {
        var tickets = await db.Database.SqlQueryRaw<TicketLine>(
            """
            SELECT "Id", "TicketNumber", "Title", "Status", "Queue", "Priority", "TicketType", "Service"
            FROM "Tickets"
            WHERE "OrganizationId" = {0} AND "ArchivedAt" IS NULL
            """,
            organizationId).ToListAsync();
        var values = await db.Database.SqlQueryRaw<ValueLine>(
            """
            SELECT v."TicketId" AS "OwnerId", d."Label" AS "Label", v."Value" AS "Value"
            FROM "TicketAttributeValues" v
            INNER JOIN "AttributeDefinitions" d ON d."Id" = v."DefinitionId"
            INNER JOIN "Tickets" t ON t."Id" = v."TicketId"
            WHERE t."OrganizationId" = {0} AND t."ArchivedAt" IS NULL
            """,
            organizationId).ToListAsync();
        var byTicket = values.GroupBy(row => row.OwnerId).ToDictionary(group => group.Key, group => group.ToList());
        return tickets.Select(ticket =>
        {
            var extra = byTicket.TryGetValue(ticket.Id, out var rows) ? string.Join(' ', rows.Select(row => row.Label + " " + row.Value)) : "";
            var text = string.Join(' ', new[] { ticket.TicketNumber, ticket.Title, ticket.Status, ticket.Queue, ticket.Priority, ticket.TicketType, ticket.Service, extra }.Where(part => !string.IsNullOrWhiteSpace(part)));
            return new SearchDocument(SearchIds.For(organizationId, "ticket", ticket.Id.ToString("N")), "ticket", ticket.TicketNumber + " " + ticket.Title, text, "/tickets/" + ticket.Id.ToString("D"), Rights.TicketsRead, false);
        }).ToList();
    }

    private async Task<IReadOnlyList<SearchDocument>> Articles(Guid organizationId)
    {
        var articles = await db.Database.SqlQueryRaw<ArticleLine>(
            """
            SELECT a."Id", a."TicketId", a."Subject", a."Body", a."IsInternal"
            FROM "Articles" a
            INNER JOIN "Tickets" t ON t."Id" = a."TicketId"
            WHERE t."OrganizationId" = {0} AND t."ArchivedAt" IS NULL
            """,
            organizationId).ToListAsync();
        return articles.Select(article => new SearchDocument(
            SearchIds.For(organizationId, "article", article.Id.ToString("N")),
            "article",
            article.Subject,
            article.Subject + " " + article.Body,
            "/tickets/" + article.TicketId.ToString("D"),
            article.IsInternal ? Rights.TicketsWrite : Rights.TicketsRead,
            article.IsInternal)).ToList();
    }

    private async Task<IReadOnlyList<SearchDocument>> Faqs(Guid organizationId)
    {
        var faqs = await db.Database.SqlQueryRaw<FaqLine>(
            """
            SELECT "Id", "Question", "Answer" FROM "Faqs"
            WHERE "OrganizationId" = {0} AND "ArchivedAt" IS NULL
            """,
            organizationId).ToListAsync();
        return faqs.Select(faq => new SearchDocument(
            SearchIds.For(organizationId, "faq", faq.Id.ToString("N")),
            "faq",
            faq.Question,
            faq.Question + " " + faq.Answer,
            "/knowledge",
            Rights.FaqRead,
            false)).ToList();
    }

    private async Task<IReadOnlyList<SearchDocument>> Items(Guid organizationId)
    {
        var items = await db.Database.SqlQueryRaw<ItemLine>(
            """
            SELECT i."Id", i."Number", i."Name", c."Name" AS "ClassName"
            FROM "ConfigItems" i
            INNER JOIN "ConfigItemClasses" c ON c."Id" = i."ClassId"
            WHERE i."OrganizationId" = {0} AND i."ArchivedAt" IS NULL
            """,
            organizationId).ToListAsync();
        var values = await db.Database.SqlQueryRaw<ValueLine>(
            """
            SELECT v."ItemId" AS "OwnerId", a."Label" AS "Label", v."Value" AS "Value"
            FROM "ConfigItemValues" v
            INNER JOIN "ConfigItemAttributes" a ON a."Id" = v."AttributeId"
            INNER JOIN "ConfigItems" i ON i."Id" = v."ItemId"
            WHERE i."OrganizationId" = {0} AND i."ArchivedAt" IS NULL
            """,
            organizationId).ToListAsync();
        var byItem = values.GroupBy(row => row.OwnerId).ToDictionary(group => group.Key, group => group.ToList());
        return items.Select(item =>
        {
            var extra = byItem.TryGetValue(item.Id, out var rows) ? string.Join(' ', rows.Select(row => row.Label + " " + row.Value)) : "";
            return new SearchDocument(
                SearchIds.For(organizationId, "item", item.Id.ToString("N")),
                "configuration_item",
                item.Number + " " + item.Name,
                string.Join(' ', new[] { item.Number, item.Name, item.ClassName, extra }.Where(part => !string.IsNullOrWhiteSpace(part))),
                "/cmdb/items/" + item.Id.ToString("D"),
                Rights.ScreenCmdb,
                false);
        }).ToList();
    }

    private async Task<IReadOnlyList<SearchDocument>> Users(Guid organizationId)
    {
        var users = await db.Users.AsNoTracking().Where(row => row.OrganizationId == organizationId && row.IsActive).ToListAsync();
        return users.Select(user => new SearchDocument(
            SearchIds.For(organizationId, "user", user.Id.ToString("N")),
            "user",
            user.DisplayName,
            user.DisplayName + " " + user.Email + " " + user.FirstName + " " + user.LastName,
            "/users",
            Rights.ScreenUsers,
            false)).ToList();
    }

    private async Task<IReadOnlyList<SearchDocument>> Accounts(Guid organizationId)
    {
        var accounts = await db.CustomerAccounts.AsNoTracking().Where(row => row.OrganizationId == organizationId && row.ArchivedAt == null).ToListAsync();
        return accounts.Select(account => new SearchDocument(
            SearchIds.For(organizationId, "account", account.Id.ToString("N")),
            "account",
            account.Name,
            account.Name + " " + account.Domain,
            "/accounts",
            Rights.ScreenOrganization,
            false)).ToList();
    }

    private async Task<IReadOnlyList<SearchDocument>> Attributes(Guid organizationId)
    {
        var definitions = await db.AttributeDefinitions.AsNoTracking().Where(row => row.OrganizationId == organizationId && row.ArchivedAt == null).ToListAsync();
        return definitions.Select(definition => new SearchDocument(
            SearchIds.For(organizationId, "attribute", definition.Id.ToString("N")),
            "attribute",
            definition.Label,
            definition.Label + " " + definition.Name,
            "/attributes",
            Rights.ScreenAttributes,
            false)).ToList();
    }

    private async Task<IReadOnlyList<SearchDocument>> Roles(Guid organizationId)
    {
        var roles = await db.Roles.AsNoTracking().Where(row => row.ArchivedAt == null).ToListAsync();
        return roles.Select(role => new SearchDocument(
            SearchIds.For(organizationId, "role", role.Id.ToString("N")),
            "role",
            role.Name,
            role.Name,
            "/admin/access",
            Rights.ScreenAccess,
            false)).ToList();
    }
}

public sealed class TicketLine
{
    public Guid Id { get; set; }
    public string TicketNumber { get; set; } = "";
    public string Title { get; set; } = "";
    public string Status { get; set; } = "";
    public string? Queue { get; set; }
    public string? Priority { get; set; }
    public string? TicketType { get; set; }
    public string? Service { get; set; }
}

public sealed class ArticleLine
{
    public Guid Id { get; set; }
    public Guid TicketId { get; set; }
    public string Subject { get; set; } = "";
    public string Body { get; set; } = "";
    public bool IsInternal { get; set; }
}

public sealed class FaqLine
{
    public Guid Id { get; set; }
    public string Question { get; set; } = "";
    public string Answer { get; set; } = "";
}

public sealed class ItemLine
{
    public Guid Id { get; set; }
    public string Number { get; set; } = "";
    public string Name { get; set; } = "";
    public string ClassName { get; set; } = "";
}

public sealed class ValueLine
{
    public Guid OwnerId { get; set; }
    public string Label { get; set; } = "";
    public string Value { get; set; } = "";
}
