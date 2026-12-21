using Microsoft.EntityFrameworkCore;
using OtaiDesk.Data;
using OtaiDesk.Domain;
using OtaiDesk.Modules.Admin.Application;

namespace OtaiDesk.Modules.Admin.Infrastructure;

public sealed partial class AdminStore
{
    public async Task AddProvider(Guid organizationId, AuthProviderItem item)
    {
        db.Set<AuthProviderRow>().Add(new AuthProviderRow
        {
            Id = item.Id,
            OrganizationId = organizationId,
            Name = item.Name,
            Kind = item.Kind,
            Issuer = item.Issuer,
            ClientId = item.ClientId,
            Enabled = item.Enabled,
            BuiltIn = item.BuiltIn,
        });
        await db.SaveChangesAsync();
    }

    public async Task UpdateProvider(Guid organizationId, AuthProviderItem item)
    {
        var row = await LiveProvider(organizationId, item.Id);
        row.Name = item.Name;
        row.Kind = item.Kind;
        row.Issuer = item.Issuer;
        row.ClientId = item.ClientId;
        row.Enabled = item.Enabled;
        await db.SaveChangesAsync();
    }

    public async Task<PasswordPolicyItem?> ReadPolicy(Guid organizationId)
    {
        var row = await db.Set<PasswordPolicyRow>().FirstOrDefaultAsync(item => item.OrganizationId == organizationId);
        return row is null ? null : new PasswordPolicyItem(row.MinLength, row.Upper, row.Lower, row.Digit, row.Symbol);
    }

    public async Task SavePolicy(Guid organizationId, PasswordPolicyItem item)
    {
        var row = await db.Set<PasswordPolicyRow>().FirstOrDefaultAsync(policy => policy.OrganizationId == organizationId);
        if (row is null)
        {
            db.Set<PasswordPolicyRow>().Add(new PasswordPolicyRow
            {
                OrganizationId = organizationId,
                MinLength = item.MinLength,
                Upper = item.Upper,
                Lower = item.Lower,
                Digit = item.Digit,
                Symbol = item.Symbol,
            });
        }
        else
        {
            row.MinLength = item.MinLength;
            row.Upper = item.Upper;
            row.Lower = item.Lower;
            row.Digit = item.Digit;
            row.Symbol = item.Symbol;
        }
        await db.SaveChangesAsync();
    }

    public async Task<BackupSecret?> ReadBackup(Guid organizationId)
    {
        var row = await db.Set<BackupAccountRow>().FirstOrDefaultAsync(item => item.OrganizationId == organizationId);
        return row is null ? null : new BackupSecret(row.Username, row.PasswordHash);
    }

    public async Task SaveBackup(Guid organizationId, string username, string passwordHash)
    {
        var row = await db.Set<BackupAccountRow>().FirstOrDefaultAsync(item => item.OrganizationId == organizationId);
        if (row is null)
        {
            db.Set<BackupAccountRow>().Add(new BackupAccountRow
            {
                OrganizationId = organizationId,
                Username = username,
                PasswordHash = passwordHash,
            });
        }
        else
        {
            row.Username = username;
            row.PasswordHash = passwordHash;
        }
        await db.SaveChangesAsync();
    }

    public async Task ArchiveProvider(Guid organizationId, Guid id, DateTimeOffset at)
    {
        var row = await LiveProvider(organizationId, id);
        row.ArchivedAt = at;
        await db.SaveChangesAsync();
    }

    public async Task AddBackup(Guid organizationId, BackupItem item)
    {
        db.Set<BackupRecordRow>().Add(new BackupRecordRow
        {
            Id = item.Id,
            OrganizationId = organizationId,
            Name = item.Name,
            Note = item.Note,
            CreatedAt = item.CreatedAt,
            RestoreRequestedAt = item.RestoreRequestedAt,
        });
        await db.SaveChangesAsync();
    }

    public async Task UpdateBackup(Guid organizationId, Guid id, string name, string note)
    {
        var row = await LiveBackup(organizationId, id);
        row.Name = name;
        row.Note = note;
        await db.SaveChangesAsync();
    }

    public async Task ArchiveBackup(Guid organizationId, Guid id, DateTimeOffset at)
    {
        var row = await LiveBackup(organizationId, id);
        row.ArchivedAt = at;
        await db.SaveChangesAsync();
    }

    public async Task MarkRestored(Guid organizationId, Guid id, DateTimeOffset at)
    {
        var row = await LiveBackup(organizationId, id);
        row.RestoreRequestedAt = at;
        await db.SaveChangesAsync();
    }

    private async Task<AuthProviderRow> LiveProvider(Guid organizationId, Guid id)
    {
        return await db.Set<AuthProviderRow>().FirstOrDefaultAsync(row => row.Id == id && row.OrganizationId == organizationId && row.ArchivedAt == null) ?? throw new OtaiDeskRejectedException("Provider not found");
    }

    private async Task<BackupRecordRow> LiveBackup(Guid organizationId, Guid id)
    {
        return await db.Set<BackupRecordRow>().FirstOrDefaultAsync(row => row.Id == id && row.OrganizationId == organizationId && row.ArchivedAt == null) ?? throw new OtaiDeskRejectedException("Backup not found");
    }
}
