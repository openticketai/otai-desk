using System.Data;
using System.Globalization;
using Microsoft.EntityFrameworkCore;
using OtaiDesk.Data;

namespace OtaiDesk.Modules.Admin.Infrastructure;

public static class AdminSchema
{
    public static void Build(ModelBuilder model)
    {
        Map<QueueRow>(model, "Queues");
        Map<QueueGrantRow>(model, "QueueGrants");
        Map<MailAddressRow>(model, "MailAddresses");
        Map<MailAccountRow>(model, "MailAccounts");
        model.Entity<MicrosoftMailAppRow>(row =>
        {
            row.ToTable("MicrosoftMailApps");
            row.HasKey(item => item.OrganizationId);
            row.Property(item => item.OrganizationId).ValueGeneratedNever();
        });
        model.Entity<MailOAuthStateRow>(row =>
        {
            row.ToTable("MailOAuthStates");
            row.HasKey(item => item.State);
        });
        Map<NotificationRow>(model, "Notifications");
        Map<TicketSettingRow>(model, "TicketSettings");
        Map<AuthProviderRow>(model, "AuthProviders");
        Map<BackupRecordRow>(model, "BackupRecords");
        model.Entity<PasswordPolicyRow>(row =>
        {
            row.ToTable("PasswordPolicies");
            row.HasKey(item => item.OrganizationId);
            row.Property(item => item.OrganizationId).ValueGeneratedNever();
        });
        model.Entity<BackupAccountRow>(row =>
        {
            row.ToTable("BackupAccounts");
            row.HasKey(item => item.OrganizationId);
            row.Property(item => item.OrganizationId).ValueGeneratedNever();
        });
        model.Entity<OperationSettingsRow>(row =>
        {
            row.ToTable("OperationSettings");
            row.HasKey(item => item.OrganizationId);
            row.Property(item => item.OrganizationId).ValueGeneratedNever();
        });
    }

    public static async Task Ensure(OtaiDeskDb db)
    {
        var sqlite = (db.Database.ProviderName ?? "").Contains("Sqlite", StringComparison.Ordinal);
        if (sqlite)
        {
            await EnsureSqlite(db);
        }
        else
        {
            await EnsurePostgres(db);
        }
        await AddColumn(db, "Auth", sqlite);
        await AddColumn(db, "RefreshNonce", sqlite);
        await AddColumn(db, "RefreshCipher", sqlite);
    }

    private static void Map<T>(ModelBuilder model, string table)
        where T : class
    {
        model.Entity<T>(row =>
        {
            row.ToTable(table);
            row.Property("Id").ValueGeneratedNever();
        });
    }

    private static async Task EnsureSqlite(OtaiDeskDb db)
    {
        await db.Database.ExecuteSqlRawAsync("""
            CREATE TABLE IF NOT EXISTS "Queues" (
                "Id" TEXT NOT NULL CONSTRAINT "PK_Queues" PRIMARY KEY,
                "OrganizationId" TEXT NOT NULL,
                "Name" TEXT NOT NULL,
                "ArchivedAt" TEXT NULL
            )
            """);
        await db.Database.ExecuteSqlRawAsync("""
            CREATE TABLE IF NOT EXISTS "QueueGrants" (
                "Id" TEXT NOT NULL CONSTRAINT "PK_QueueGrants" PRIMARY KEY,
                "OrganizationId" TEXT NOT NULL,
                "RoleId" TEXT NOT NULL,
                "QueueId" TEXT NOT NULL,
                "RightId" TEXT NOT NULL,
                "ArchivedAt" TEXT NULL
            )
            """);
        await db.Database.ExecuteSqlRawAsync("""
            CREATE TABLE IF NOT EXISTS "MailAddresses" (
                "Id" TEXT NOT NULL CONSTRAINT "PK_MailAddresses" PRIMARY KEY,
                "OrganizationId" TEXT NOT NULL,
                "DisplayName" TEXT NOT NULL,
                "Email" TEXT NOT NULL,
                "QueueId" TEXT NULL,
                "ArchivedAt" TEXT NULL
            )
            """);
        await db.Database.ExecuteSqlRawAsync("""
            CREATE TABLE IF NOT EXISTS "MailAccounts" (
                "Id" TEXT NOT NULL CONSTRAINT "PK_MailAccounts" PRIMARY KEY,
                "OrganizationId" TEXT NOT NULL,
                "Name" TEXT NOT NULL,
                "Direction" TEXT NOT NULL,
                "Host" TEXT NOT NULL,
                "Port" INTEGER NOT NULL,
                "Username" TEXT NOT NULL,
                "Secret" TEXT NOT NULL,
                "Auth" TEXT NOT NULL,
                "RefreshNonce" BLOB NOT NULL,
                "RefreshCipher" BLOB NOT NULL,
                "ArchivedAt" TEXT NULL
            )
            """);
        await db.Database.ExecuteSqlRawAsync("""
            CREATE TABLE IF NOT EXISTS "MicrosoftMailApps" (
                "OrganizationId" TEXT NOT NULL CONSTRAINT "PK_MicrosoftMailApps" PRIMARY KEY,
                "TenantId" TEXT NOT NULL,
                "ClientId" TEXT NOT NULL,
                "SecretNonce" BLOB NOT NULL,
                "SecretCipher" BLOB NOT NULL
            )
            """);
        await db.Database.ExecuteSqlRawAsync("""
            CREATE TABLE IF NOT EXISTS "MailOAuthStates" (
                "State" TEXT NOT NULL CONSTRAINT "PK_MailOAuthStates" PRIMARY KEY,
                "OrganizationId" TEXT NOT NULL,
                "Name" TEXT NOT NULL,
                "Direction" TEXT NOT NULL,
                "CodeVerifier" TEXT NOT NULL,
                "RedirectUri" TEXT NOT NULL,
                "ExpiresAt" TEXT NOT NULL
            )
            """);
        await db.Database.ExecuteSqlRawAsync("""
            CREATE TABLE IF NOT EXISTS "Notifications" (
                "Id" TEXT NOT NULL CONSTRAINT "PK_Notifications" PRIMARY KEY,
                "OrganizationId" TEXT NOT NULL,
                "Name" TEXT NOT NULL,
                "EventName" TEXT NOT NULL,
                "Audience" TEXT NOT NULL,
                "Subject" TEXT NOT NULL,
                "Body" TEXT NOT NULL,
                "ArchivedAt" TEXT NULL
            )
            """);
        await db.Database.ExecuteSqlRawAsync("""
            CREATE TABLE IF NOT EXISTS "TicketSettings" (
                "Id" TEXT NOT NULL CONSTRAINT "PK_TicketSettings" PRIMARY KEY,
                "OrganizationId" TEXT NOT NULL,
                "Kind" TEXT NOT NULL,
                "Name" TEXT NOT NULL,
                "ArchivedAt" TEXT NULL
            )
            """);
        await db.Database.ExecuteSqlRawAsync("""
            CREATE TABLE IF NOT EXISTS "AuthProviders" (
                "Id" TEXT NOT NULL CONSTRAINT "PK_AuthProviders" PRIMARY KEY,
                "OrganizationId" TEXT NOT NULL,
                "Name" TEXT NOT NULL,
                "Kind" TEXT NOT NULL,
                "Issuer" TEXT NOT NULL,
                "ClientId" TEXT NOT NULL,
                "Enabled" INTEGER NOT NULL,
                "BuiltIn" INTEGER NOT NULL,
                "ArchivedAt" TEXT NULL
            )
            """);
        await db.Database.ExecuteSqlRawAsync("""
            CREATE TABLE IF NOT EXISTS "PasswordPolicies" (
                "OrganizationId" TEXT NOT NULL CONSTRAINT "PK_PasswordPolicies" PRIMARY KEY,
                "MinLength" INTEGER NOT NULL,
                "Upper" INTEGER NOT NULL,
                "Lower" INTEGER NOT NULL,
                "Digit" INTEGER NOT NULL,
                "Symbol" INTEGER NOT NULL
            )
            """);
        await db.Database.ExecuteSqlRawAsync("""
            CREATE TABLE IF NOT EXISTS "BackupAccounts" (
                "OrganizationId" TEXT NOT NULL CONSTRAINT "PK_BackupAccounts" PRIMARY KEY,
                "Username" TEXT NOT NULL,
                "PasswordHash" TEXT NOT NULL
            )
            """);
        await db.Database.ExecuteSqlRawAsync("""
            CREATE TABLE IF NOT EXISTS "BackupRecords" (
                "Id" TEXT NOT NULL CONSTRAINT "PK_BackupRecords" PRIMARY KEY,
                "OrganizationId" TEXT NOT NULL,
                "Name" TEXT NOT NULL,
                "Note" TEXT NOT NULL,
                "CreatedAt" TEXT NOT NULL,
                "RestoreRequestedAt" TEXT NULL,
                "ArchivedAt" TEXT NULL
            )
            """);
        await db.Database.ExecuteSqlRawAsync("""
            CREATE TABLE IF NOT EXISTS "OperationSettings" (
                "OrganizationId" TEXT NOT NULL CONSTRAINT "PK_OperationSettings" PRIMARY KEY,
                "BackupIntervalSeconds" INTEGER NOT NULL,
                "RetentionDays" INTEGER NOT NULL
            )
            """);
    }

    private static async Task EnsurePostgres(OtaiDeskDb db)
    {
        await db.Database.ExecuteSqlRawAsync("""
            CREATE TABLE IF NOT EXISTS "Queues" (
                "Id" uuid NOT NULL PRIMARY KEY,
                "OrganizationId" uuid NOT NULL,
                "Name" text NOT NULL,
                "ArchivedAt" timestamp with time zone NULL
            )
            """);
        await db.Database.ExecuteSqlRawAsync("""
            CREATE TABLE IF NOT EXISTS "QueueGrants" (
                "Id" uuid NOT NULL PRIMARY KEY,
                "OrganizationId" uuid NOT NULL,
                "RoleId" uuid NOT NULL,
                "QueueId" uuid NOT NULL,
                "RightId" uuid NOT NULL,
                "ArchivedAt" timestamp with time zone NULL
            )
            """);
        await db.Database.ExecuteSqlRawAsync("""
            CREATE TABLE IF NOT EXISTS "MailAddresses" (
                "Id" uuid NOT NULL PRIMARY KEY,
                "OrganizationId" uuid NOT NULL,
                "DisplayName" text NOT NULL,
                "Email" text NOT NULL,
                "QueueId" uuid NULL,
                "ArchivedAt" timestamp with time zone NULL
            )
            """);
        await db.Database.ExecuteSqlRawAsync("""
            CREATE TABLE IF NOT EXISTS "MailAccounts" (
                "Id" uuid NOT NULL PRIMARY KEY,
                "OrganizationId" uuid NOT NULL,
                "Name" text NOT NULL,
                "Direction" text NOT NULL,
                "Host" text NOT NULL,
                "Port" integer NOT NULL,
                "Username" text NOT NULL,
                "Secret" text NOT NULL,
                "Auth" text NOT NULL,
                "RefreshNonce" bytea NOT NULL,
                "RefreshCipher" bytea NOT NULL,
                "ArchivedAt" timestamp with time zone NULL
            )
            """);
        await db.Database.ExecuteSqlRawAsync("""
            CREATE TABLE IF NOT EXISTS "MicrosoftMailApps" (
                "OrganizationId" uuid NOT NULL PRIMARY KEY,
                "TenantId" text NOT NULL,
                "ClientId" text NOT NULL,
                "SecretNonce" bytea NOT NULL,
                "SecretCipher" bytea NOT NULL
            )
            """);
        await db.Database.ExecuteSqlRawAsync("""
            CREATE TABLE IF NOT EXISTS "MailOAuthStates" (
                "State" text NOT NULL PRIMARY KEY,
                "OrganizationId" uuid NOT NULL,
                "Name" text NOT NULL,
                "Direction" text NOT NULL,
                "CodeVerifier" text NOT NULL,
                "RedirectUri" text NOT NULL,
                "ExpiresAt" timestamp with time zone NOT NULL
            )
            """);
        await db.Database.ExecuteSqlRawAsync("""
            CREATE TABLE IF NOT EXISTS "Notifications" (
                "Id" uuid NOT NULL PRIMARY KEY,
                "OrganizationId" uuid NOT NULL,
                "Name" text NOT NULL,
                "EventName" text NOT NULL,
                "Audience" text NOT NULL,
                "Subject" text NOT NULL,
                "Body" text NOT NULL,
                "ArchivedAt" timestamp with time zone NULL
            )
            """);
        await db.Database.ExecuteSqlRawAsync("""
            CREATE TABLE IF NOT EXISTS "TicketSettings" (
                "Id" uuid NOT NULL PRIMARY KEY,
                "OrganizationId" uuid NOT NULL,
                "Kind" text NOT NULL,
                "Name" text NOT NULL,
                "ArchivedAt" timestamp with time zone NULL
            )
            """);
        await db.Database.ExecuteSqlRawAsync("""
            CREATE TABLE IF NOT EXISTS "AuthProviders" (
                "Id" uuid NOT NULL PRIMARY KEY,
                "OrganizationId" uuid NOT NULL,
                "Name" text NOT NULL,
                "Kind" text NOT NULL,
                "Issuer" text NOT NULL,
                "ClientId" text NOT NULL,
                "Enabled" boolean NOT NULL,
                "BuiltIn" boolean NOT NULL,
                "ArchivedAt" timestamp with time zone NULL
            )
            """);
        await db.Database.ExecuteSqlRawAsync("""
            CREATE TABLE IF NOT EXISTS "PasswordPolicies" (
                "OrganizationId" uuid NOT NULL PRIMARY KEY,
                "MinLength" integer NOT NULL,
                "Upper" boolean NOT NULL,
                "Lower" boolean NOT NULL,
                "Digit" boolean NOT NULL,
                "Symbol" boolean NOT NULL
            )
            """);
        await db.Database.ExecuteSqlRawAsync("""
            CREATE TABLE IF NOT EXISTS "BackupAccounts" (
                "OrganizationId" uuid NOT NULL PRIMARY KEY,
                "Username" text NOT NULL,
                "PasswordHash" text NOT NULL
            )
            """);
        await db.Database.ExecuteSqlRawAsync("""
            CREATE TABLE IF NOT EXISTS "BackupRecords" (
                "Id" uuid NOT NULL PRIMARY KEY,
                "OrganizationId" uuid NOT NULL,
                "Name" text NOT NULL,
                "Note" text NOT NULL,
                "CreatedAt" timestamp with time zone NOT NULL,
                "RestoreRequestedAt" timestamp with time zone NULL,
                "ArchivedAt" timestamp with time zone NULL
            )
            """);
        await db.Database.ExecuteSqlRawAsync("""
            CREATE TABLE IF NOT EXISTS "OperationSettings" (
                "OrganizationId" uuid NOT NULL PRIMARY KEY,
                "BackupIntervalSeconds" integer NOT NULL,
                "RetentionDays" integer NOT NULL
            )
            """);
    }

    private static async Task AddColumn(OtaiDeskDb db, string column, bool sqlite)
    {
        if (await ColumnExists(db, column))
        {
            return;
        }
        var sql = (column, sqlite) switch
        {
            ("Auth", true) => """ALTER TABLE "MailAccounts" ADD COLUMN "Auth" TEXT NOT NULL DEFAULT 'password'""",
            ("Auth", false) => """ALTER TABLE "MailAccounts" ADD COLUMN "Auth" text NOT NULL DEFAULT 'password'""",
            ("RefreshNonce", true) => """ALTER TABLE "MailAccounts" ADD COLUMN "RefreshNonce" BLOB NOT NULL DEFAULT X''""",
            ("RefreshNonce", false) => """ALTER TABLE "MailAccounts" ADD COLUMN "RefreshNonce" bytea NOT NULL DEFAULT ''::bytea""",
            ("RefreshCipher", true) => """ALTER TABLE "MailAccounts" ADD COLUMN "RefreshCipher" BLOB NOT NULL DEFAULT X''""",
            ("RefreshCipher", false) => """ALTER TABLE "MailAccounts" ADD COLUMN "RefreshCipher" bytea NOT NULL DEFAULT ''::bytea""",
            _ => throw new InvalidOperationException($"Unknown mail column: {column}"),
        };
        await db.Database.ExecuteSqlRawAsync(sql);
    }

    private static async Task<bool> ColumnExists(OtaiDeskDb db, string column)
    {
        var connection = db.Database.GetDbConnection();
        if (connection.State != ConnectionState.Open)
        {
            await connection.OpenAsync();
        }
        await using var command = connection.CreateCommand();
        if ((db.Database.ProviderName ?? "").Contains("Sqlite", StringComparison.Ordinal))
        {
            command.CommandText = "SELECT COUNT(*) FROM pragma_table_info('MailAccounts') WHERE name = $name";
            var parameter = command.CreateParameter();
            parameter.ParameterName = "$name";
            parameter.Value = column;
            command.Parameters.Add(parameter);
        }
        else
        {
            command.CommandText = "SELECT COUNT(*) FROM information_schema.columns WHERE table_name = 'MailAccounts' AND column_name = @column";
            var columnParameter = command.CreateParameter();
            columnParameter.ParameterName = "column";
            columnParameter.Value = column;
            command.Parameters.Add(columnParameter);
        }
        var count = await command.ExecuteScalarAsync();
        return Convert.ToInt32(count, CultureInfo.InvariantCulture) > 0;
    }
}
