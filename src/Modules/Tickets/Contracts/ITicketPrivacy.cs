namespace OtaiDesk.Modules.Tickets.Contracts;

public interface ITicketPrivacy
{
    Task Blank(Guid organizationId, Guid userId, string archivedEmail);

    Task DeleteExpired(Guid organizationId, DateTimeOffset ticketsBefore, DateTimeOffset articlesBefore);
}
