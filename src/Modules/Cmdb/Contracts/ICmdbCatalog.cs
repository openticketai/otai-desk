using OtaiDesk.Shared;

namespace OtaiDesk.Modules.Cmdb.Contracts;

public sealed record CmdbHit(Guid Id, string Number, string Name, string ClassName);

public interface ICmdbCatalog
{
    Task EnsureCatalog(Actor actor);

    Task<IReadOnlyList<CmdbHit>> List(Actor actor);
}
