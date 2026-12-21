using Microsoft.EntityFrameworkCore;
using OtaiDesk.Data;
using OtaiDesk.Modules.Admin.Application;

namespace OtaiDesk.Modules.Admin.Infrastructure;

public sealed class OperationStore(OtaiDeskDb db) : IOperationStore
{
    public async Task<OperationSettings?> Read(Guid organizationId)
    {
        var row = await db.Set<OperationSettingsRow>().FirstOrDefaultAsync(item => item.OrganizationId == organizationId);
        return row is null ? null : new OperationSettings(row.BackupIntervalSeconds, row.RetentionDays);
    }

    public async Task Save(Guid organizationId, OperationSettings settings)
    {
        var row = await db.Set<OperationSettingsRow>().FirstOrDefaultAsync(item => item.OrganizationId == organizationId);
        if (row is null)
        {
            db.Set<OperationSettingsRow>().Add(new OperationSettingsRow
            {
                OrganizationId = organizationId,
                BackupIntervalSeconds = settings.BackupIntervalSeconds,
                RetentionDays = settings.RetentionDays,
            });
        }
        else
        {
            row.BackupIntervalSeconds = settings.BackupIntervalSeconds;
            row.RetentionDays = settings.RetentionDays;
        }
        await db.SaveChangesAsync();
    }
}
