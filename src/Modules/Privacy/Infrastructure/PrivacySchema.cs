using Microsoft.EntityFrameworkCore;
using OtaiDesk.Data;

namespace OtaiDesk.Modules.Privacy.Infrastructure;

public static class PrivacySchema
{
    public static void Build(ModelBuilder model)
    {
        model.Entity<AiChatRow>(row =>
        {
            row.ToTable("AiChats");
            row.HasKey(item => item.Id);
            row.Property(item => item.Id).ValueGeneratedNever();
        });
        model.Entity<RetentionRuleRow>(row =>
        {
            row.ToTable("RetentionRules");
            row.HasKey(item => new { item.OrganizationId, item.Kind });
        });
    }

    public static async Task Ensure(OtaiDeskDb db)
    {
        var sqlite = (db.Database.ProviderName ?? "").Contains("Sqlite", StringComparison.Ordinal);
        if (sqlite)
        {
            await db.Database.ExecuteSqlRawAsync("""
                CREATE TABLE IF NOT EXISTS "AiChats" (
                    "Id" TEXT NOT NULL CONSTRAINT "PK_AiChats" PRIMARY KEY,
                    "OrganizationId" TEXT NOT NULL,
                    "UserId" TEXT NOT NULL,
                    "Body" TEXT NOT NULL,
                    "CreatedAt" TEXT NOT NULL
                )
                """);
            await db.Database.ExecuteSqlRawAsync("""
                CREATE TABLE IF NOT EXISTS "RetentionRules" (
                    "OrganizationId" TEXT NOT NULL,
                    "Kind" TEXT NOT NULL,
                    "DurationHours" INTEGER NOT NULL,
                    CONSTRAINT "PK_RetentionRules" PRIMARY KEY ("OrganizationId", "Kind")
                )
                """);
            return;
        }
        await db.Database.ExecuteSqlRawAsync("""
            CREATE TABLE IF NOT EXISTS "AiChats" (
                "Id" uuid NOT NULL PRIMARY KEY,
                "OrganizationId" uuid NOT NULL,
                "UserId" uuid NOT NULL,
                "Body" text NOT NULL,
                "CreatedAt" timestamp with time zone NOT NULL
            )
            """);
        await db.Database.ExecuteSqlRawAsync("""
            CREATE TABLE IF NOT EXISTS "RetentionRules" (
                "OrganizationId" uuid NOT NULL,
                "Kind" text NOT NULL,
                "DurationHours" integer NOT NULL,
                PRIMARY KEY ("OrganizationId", "Kind")
            )
            """);
    }
}
