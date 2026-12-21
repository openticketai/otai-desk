using System.Security.Cryptography;
using System.Text;
using Microsoft.EntityFrameworkCore;
using OtaiDesk.Data;
using OtaiDesk.Domain;
using OtaiDesk.Modules.Admin.Application;

namespace OtaiDesk.Modules.Admin.Infrastructure;

public sealed class MicrosoftMailStore(OtaiDeskDb db, string secretKey) : IMicrosoftMailStore
{
    public async Task SaveApp(Guid organizationId, string tenantId, string clientId, string? clientSecret)
    {
        var row = await db.Set<MicrosoftMailAppRow>().FirstOrDefaultAsync(item => item.OrganizationId == organizationId);
        if (row is null)
        {
            var secret = clientSecret ?? throw new OtaiDeskRejectedException("secret is required");
            var (nonce, cipher) = MailSecretBox.Seal(secretKey, Encoding.UTF8.GetBytes(secret));
            db.Set<MicrosoftMailAppRow>().Add(new MicrosoftMailAppRow
            {
                OrganizationId = organizationId,
                TenantId = tenantId,
                ClientId = clientId,
                SecretNonce = nonce,
                SecretCipher = cipher,
            });
        }
        else
        {
            row.TenantId = tenantId;
            row.ClientId = clientId;
            if (clientSecret is not null)
            {
                var (nonce, cipher) = MailSecretBox.Seal(secretKey, Encoding.UTF8.GetBytes(clientSecret));
                row.SecretNonce = nonce;
                row.SecretCipher = cipher;
            }
        }
        await db.SaveChangesAsync();
    }

    public async Task<MicrosoftMailApp?> App(Guid organizationId)
    {
        var row = await db.Set<MicrosoftMailAppRow>().FirstOrDefaultAsync(item => item.OrganizationId == organizationId);
        return row is null ? null : new MicrosoftMailApp(row.TenantId, row.ClientId, row.SecretCipher.Length > 0);
    }

    public async Task<MicrosoftAppCredentials> Credentials(Guid organizationId)
    {
        var row = await db.Set<MicrosoftMailAppRow>().FirstOrDefaultAsync(item => item.OrganizationId == organizationId) ?? throw new OtaiDeskRejectedException("Save the Microsoft 365 app first");
        return new MicrosoftAppCredentials(row.TenantId, row.ClientId, Open(row.SecretNonce, row.SecretCipher));
    }

    public async Task SavePending(MailOAuthPending pending)
    {
        db.Set<MailOAuthStateRow>().Add(new MailOAuthStateRow
        {
            State = pending.State,
            OrganizationId = pending.OrganizationId,
            Name = pending.Name,
            Direction = pending.Direction,
            CodeVerifier = pending.CodeVerifier,
            RedirectUri = pending.RedirectUri,
            ExpiresAt = pending.ExpiresAt,
        });
        await db.SaveChangesAsync();
    }

    public async Task<MailOAuthPending?> TakePending(string state)
    {
        var row = await db.Set<MailOAuthStateRow>().FirstOrDefaultAsync(item => item.State == state);
        if (row is null)
        {
            return null;
        }
        var pending = new MailOAuthPending(row.State, row.OrganizationId, row.Name, row.Direction, row.CodeVerifier, row.RedirectUri, row.ExpiresAt);
        db.Remove(row);
        await db.SaveChangesAsync();
        return pending;
    }

    public async Task AddConnected(Guid organizationId, MailAccountItem item, string refreshToken)
    {
        var (nonce, cipher) = MailSecretBox.Seal(secretKey, Encoding.UTF8.GetBytes(refreshToken));
        db.Set<MailAccountRow>().Add(new MailAccountRow
        {
            Id = item.Id,
            OrganizationId = organizationId,
            Name = item.Name,
            Direction = item.Direction,
            Host = item.Host,
            Port = item.Port,
            Username = item.Username,
            Secret = "",
            Auth = item.Auth,
            RefreshNonce = nonce,
            RefreshCipher = cipher,
        });
        await db.SaveChangesAsync();
    }

    public async Task<string> RefreshToken(Guid organizationId, Guid accountId)
    {
        var row = await Live(organizationId, accountId);
        if (row.RefreshCipher.Length == 0)
        {
            throw new OtaiDeskRejectedException("Microsoft 365 is not connected");
        }
        return Open(row.RefreshNonce, row.RefreshCipher);
    }

    public async Task ReplaceRefresh(Guid organizationId, Guid accountId, string refreshToken)
    {
        var row = await Live(organizationId, accountId);
        var (nonce, cipher) = MailSecretBox.Seal(secretKey, Encoding.UTF8.GetBytes(refreshToken));
        row.RefreshNonce = nonce;
        row.RefreshCipher = cipher;
        await db.SaveChangesAsync();
    }

    private async Task<MailAccountRow> Live(Guid organizationId, Guid accountId)
    {
        return await db.Set<MailAccountRow>().FirstOrDefaultAsync(row => row.Id == accountId && row.OrganizationId == organizationId && row.ArchivedAt == null)
            ?? throw new OtaiDeskRejectedException("Account not found");
    }

    private string Open(byte[] nonce, byte[] cipher)
    {
        try
        {
            return Encoding.UTF8.GetString(MailSecretBox.Open(secretKey, nonce, cipher));
        }
        catch (CryptographicException)
        {
            throw new OtaiDeskRejectedException("Mail secret cannot be read");
        }
    }
}
