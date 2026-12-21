namespace OtaiDesk.Modules.Admin.Application;

public sealed record OperationSettings(int BackupIntervalSeconds, int RetentionDays);

public sealed record UpdateStatus(string State, string Detail);

public interface IOperationStore
{
    Task<OperationSettings?> Read(Guid organizationId);

    Task Save(Guid organizationId, OperationSettings settings);
}

public interface IUpdateRunner
{
    Task<UpdateStatus> Status();

    Task<UpdateStatus> Trigger();
}
