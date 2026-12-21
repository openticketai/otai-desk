using OtaiDesk.Modules.Cmdb.Domain;

namespace OtaiDesk.Modules.Cmdb.Application;

public interface ICmdbStore
{
    Task<bool> IsInstalled();

    Task EnsureBuiltIn(Guid organizationId);

    Task<IReadOnlyList<CiClass>> Classes(Guid organizationId);

    Task<CiClass?> FindClass(Guid organizationId, Guid id);

    void AddClass(CiClass row);

    void SetParent(Guid organizationId, Guid id, Guid? parentId);

    Task<IReadOnlyList<CiFact>> Attributes(Guid organizationId);

    Task AddAttribute(CiFact row);

    Task<IReadOnlyList<CiCard>> Cards(Guid organizationId, Guid classId);

    void AddCard(CiCard row);

    Task<IReadOnlyList<CiItem>> Items(Guid organizationId);

    Task<CiItem?> FindItem(Guid organizationId, Guid id);

    void AddItem(CiItem row);

    void UpdateItem(CiItem row);

    Task<IReadOnlyDictionary<Guid, string>> Values(Guid itemId);

    void ReplaceValues(Guid itemId, IReadOnlyList<CiValue> values);

    Task<IReadOnlyList<CiItem>> Referring(Guid organizationId, Guid itemId);

    Task<IReadOnlyList<Guid>> TicketIds(Guid itemId);

    void LinkTicket(Guid itemId, Guid ticketId);

    Task Save();
}
