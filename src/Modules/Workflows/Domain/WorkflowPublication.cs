namespace OtaiDesk.Modules.Workflows.Domain;

public sealed class WorkflowPublication
{
    private WorkflowPublication(Guid id, Guid organizationId, string name, int version, bool active, string definition)
    {
        Id = id;
        OrganizationId = organizationId;
        Name = name;
        Version = version;
        Active = active;
        Definition = definition;
    }

    public Guid Id { get; private set; }

    public Guid OrganizationId { get; private set; }

    public string Name { get; private set; }

    public int Version { get; private set; }

    public bool Active { get; private set; }

    public string Definition { get; private set; }

    public static WorkflowPublication Create(Guid organizationId, string name, int version, string definition) =>
        new(Guid.NewGuid(), organizationId, name, version, true, definition);

    public void Retire() => Active = false;
}
