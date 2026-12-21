using OtaiDesk.Data;
using OtaiDesk.Domain;
using OtaiDesk.Shared;

namespace OtaiDesk.Modules.Admin.Application;

public sealed class OperationUseCases(IOperationStore store, IUpdateRunner runner, DeskDbGate gate)
{
    public const int DefaultIntervalSeconds = 86400;
    public const int DefaultRetentionDays = 7;

    public async Task<OperationSettings> Load(Actor actor)
    {
        await using var hold = await gate.EnterAsync();
        return await store.Read(actor.OrganizationId) ?? new OperationSettings(DefaultIntervalSeconds, DefaultRetentionDays);
    }

    public async Task<OperationSettings> Save(Actor actor, int backupIntervalSeconds, int retentionDays)
    {
        await using var hold = await gate.EnterAsync();
        if (backupIntervalSeconds < 60)
        {
            throw new OtaiDeskRejectedException("Backup interval must be at least 60 seconds");
        }
        if (retentionDays < 1)
        {
            throw new OtaiDeskRejectedException("Retention must be at least 1 day");
        }
        var settings = new OperationSettings(backupIntervalSeconds, retentionDays);
        await store.Save(actor.OrganizationId, settings);
        return settings;
    }

    public Task<UpdateStatus> Status(Actor actor)
    {
        _ = actor;
        return runner.Status();
    }

    public Task<UpdateStatus> Trigger(Actor actor)
    {
        _ = actor;
        return runner.Trigger();
    }
}
