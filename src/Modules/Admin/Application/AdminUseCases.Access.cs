using OtaiDesk.Domain;
using OtaiDesk.Modules.Admin.Domain;
using OtaiDesk.Shared;

namespace OtaiDesk.Modules.Admin.Application;

public sealed partial class AdminUseCases
{
    public async Task<QueueItem> CreateQueue(Actor actor, string name)
    {
        await using var hold = await gate.EnterAsync();
        var snapshot = await Read(actor);
        var clean = AdminText.Require(name, "name");
        Unique(clean, snapshot.Queues.Select(queue => queue.Name), "Queue");
        var item = new QueueItem(Guid.NewGuid(), clean);
        await store.AddQueue(actor.OrganizationId, item);
        return item;
    }

    public async Task UpdateQueue(Actor actor, Guid id, string name)
    {
        await using var hold = await gate.EnterAsync();
        var snapshot = await Read(actor);
        _ = Find(snapshot.Queues, id, queue => queue.Id, "Queue");
        var clean = AdminText.Require(name, "name");
        Unique(clean, snapshot.Queues.Where(queue => queue.Id != id).Select(queue => queue.Name), "Queue");
        await store.RenameQueue(actor.OrganizationId, id, clean);
    }

    public async Task ArchiveQueue(Actor actor, Guid id)
    {
        await using var hold = await gate.EnterAsync();
        var snapshot = await Read(actor);
        _ = Find(snapshot.Queues, id, queue => queue.Id, "Queue");
        await store.ArchiveQueue(actor.OrganizationId, id, Now());
    }

    public async Task<RoleItem> CreateRole(Actor actor, string name, IReadOnlyList<Guid> privilegeIds)
    {
        await using var hold = await gate.EnterAsync();
        var snapshot = await Read(actor);
        var clean = AdminText.Require(name, "name");
        Unique(clean, snapshot.Roles.Select(role => role.Name), "Role");
        var ids = PrivilegeIds(snapshot, privilegeIds);
        var item = new RoleItem(Guid.NewGuid(), clean, BuiltIns.IsRole(clean), ids);
        await store.AddRole(item);
        return item;
    }

    public async Task UpdateRole(Actor actor, Guid id, string name, IReadOnlyList<Guid> privilegeIds)
    {
        await using var hold = await gate.EnterAsync();
        var snapshot = await Read(actor);
        var role = Find(snapshot.Roles, id, item => item.Id, "Role");
        var clean = AdminText.Require(name, "name");
        if (role.BuiltIn && !string.Equals(role.Name, clean, StringComparison.Ordinal))
        {
            throw new OtaiDeskRejectedException("This role stays");
        }
        Unique(clean, snapshot.Roles.Where(item => item.Id != id).Select(item => item.Name), "Role");
        var ids = PrivilegeIds(snapshot, privilegeIds);
        await store.UpdateRole(new RoleItem(id, clean, role.BuiltIn, ids));
    }

    public async Task ArchiveRole(Actor actor, Guid id)
    {
        await using var hold = await gate.EnterAsync();
        var snapshot = await Read(actor);
        var role = Find(snapshot.Roles, id, item => item.Id, "Role");
        if (role.BuiltIn || BuiltIns.IsRole(role.Name))
        {
            throw new OtaiDeskRejectedException("This role stays");
        }
        await store.ArchiveRole(id, Now());
    }

    public async Task<PrivilegeItem> CreatePrivilege(Actor actor, string name, string description)
    {
        await using var hold = await gate.EnterAsync();
        var snapshot = await Read(actor);
        var clean = AdminText.Require(name, "name");
        var text = AdminText.Require(description, "description");
        Unique(clean, snapshot.Privileges.Select(item => item.Name), "Privilege");
        var item = new PrivilegeItem(Guid.NewGuid(), clean, text, BuiltIns.IsPrivilege(clean));
        await store.AddPrivilege(item);
        return item;
    }

    public async Task UpdatePrivilege(Actor actor, Guid id, string name, string description)
    {
        await using var hold = await gate.EnterAsync();
        var snapshot = await Read(actor);
        var privilege = Find(snapshot.Privileges, id, item => item.Id, "Privilege");
        var clean = AdminText.Require(name, "name");
        var text = AdminText.Require(description, "description");
        if (BuiltIns.IsPrivilege(privilege.Name) && !string.Equals(privilege.Name, clean, StringComparison.Ordinal))
        {
            throw new OtaiDeskRejectedException("This privilege stays");
        }
        if (BuiltIns.IsPrivilege(clean) && !BuiltIns.IsPrivilege(privilege.Name))
        {
            throw new OtaiDeskRejectedException("This privilege stays");
        }
        Unique(clean, snapshot.Privileges.Where(item => item.Id != id).Select(item => item.Name), "Privilege");
        await store.UpdatePrivilege(id, clean, text);
    }

    public async Task ArchivePrivilege(Actor actor, Guid id)
    {
        await using var hold = await gate.EnterAsync();
        var snapshot = await Read(actor);
        var privilege = Find(snapshot.Privileges, id, item => item.Id, "Privilege");
        if (privilege.System || BuiltIns.IsPrivilege(privilege.Name))
        {
            throw new OtaiDeskRejectedException("This privilege stays");
        }
        await store.ArchivePrivilege(id, Now());
    }

    public async Task<GrantItem> CreateGrant(Actor actor, Guid roleId, Guid queueId, Guid privilegeId)
    {
        await using var hold = await gate.EnterAsync();
        var snapshot = await Read(actor);
        var grant = Grant(snapshot, Guid.NewGuid(), roleId, queueId, privilegeId, null);
        await store.AddGrant(actor.OrganizationId, grant);
        return grant;
    }

    public async Task UpdateGrant(Actor actor, Guid id, Guid roleId, Guid queueId, Guid privilegeId)
    {
        await using var hold = await gate.EnterAsync();
        var snapshot = await Read(actor);
        _ = Find(snapshot.Grants, id, item => item.Id, "Grant");
        var grant = Grant(snapshot, id, roleId, queueId, privilegeId, id);
        await store.UpdateGrant(actor.OrganizationId, grant);
    }

    public async Task ArchiveGrant(Actor actor, Guid id)
    {
        await using var hold = await gate.EnterAsync();
        var snapshot = await Read(actor);
        _ = Find(snapshot.Grants, id, item => item.Id, "Grant");
        await store.ArchiveGrant(actor.OrganizationId, id, Now());
    }

    private static GrantItem Grant(AdminSnapshot snapshot, Guid id, Guid roleId, Guid queueId, Guid privilegeId, Guid? except)
    {
        var role = Find(snapshot.Roles, roleId, item => item.Id, "Role");
        var queue = Find(snapshot.Queues, queueId, item => item.Id, "Queue");
        var privilege = Find(snapshot.Privileges, privilegeId, item => item.Id, "Privilege");
        if (snapshot.Grants.Any(item => item.Id != except && item.RoleId == roleId && item.QueueId == queueId && item.PrivilegeId == privilegeId))
        {
            throw new OtaiDeskRejectedException("Grant already exists");
        }
        return new GrantItem(id, role.Id, role.Name, queue.Id, queue.Name, privilege.Id, privilege.Name);
    }
}
