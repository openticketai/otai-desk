using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using OtaiDesk.Data;

namespace OtaiDesk.Modules.Events.Infrastructure;

public sealed class EventSchema(OtaiDeskDb db)
{
    public async Task Ensure()
    {
        if (db.Database.ProviderName?.Contains("Sqlite", StringComparison.Ordinal) == true)
        {
            await db.Database.ExecuteSqlRawAsync("""
                CREATE TABLE IF NOT EXISTS "EventSubscriptions" (
                    "Id" TEXT NOT NULL CONSTRAINT "PK_EventSubscriptions" PRIMARY KEY,
                    "OrganizationId" TEXT NOT NULL,
                    "Url" TEXT NOT NULL,
                    "EventsJson" TEXT NOT NULL,
                    "SecretNonce" BLOB NOT NULL,
                    "SecretCipher" BLOB NOT NULL,
                    "CreatedAt" TEXT NOT NULL,
                    "RevokedAt" TEXT NULL
                )
                """);
            await db.Database.ExecuteSqlRawAsync("""
                CREATE TABLE IF NOT EXISTS "OutboxMessages" (
                    "Id" TEXT NOT NULL CONSTRAINT "PK_OutboxMessages" PRIMARY KEY,
                    "OrganizationId" TEXT NOT NULL,
                    "Type" TEXT NOT NULL,
                    "SubjectKind" TEXT NOT NULL,
                    "SubjectId" TEXT NOT NULL,
                    "Payload" TEXT NOT NULL,
                    "OccurredAt" TEXT NOT NULL,
                    "Attempts" INTEGER NOT NULL,
                    "DispatchedAt" TEXT NULL
                )
                """);
        }
        else
        {
            await db.Database.ExecuteSqlRawAsync("""
                CREATE TABLE IF NOT EXISTS "EventSubscriptions" (
                    "Id" uuid NOT NULL PRIMARY KEY,
                    "OrganizationId" uuid NOT NULL,
                    "Url" text NOT NULL,
                    "EventsJson" text NOT NULL,
                    "SecretNonce" bytea NOT NULL,
                    "SecretCipher" bytea NOT NULL,
                    "CreatedAt" timestamp with time zone NOT NULL,
                    "RevokedAt" timestamp with time zone NULL
                )
                """);
            await db.Database.ExecuteSqlRawAsync("""
                CREATE TABLE IF NOT EXISTS "OutboxMessages" (
                    "Id" uuid NOT NULL PRIMARY KEY,
                    "OrganizationId" uuid NOT NULL,
                    "Type" text NOT NULL,
                    "SubjectKind" text NOT NULL,
                    "SubjectId" uuid NOT NULL,
                    "Payload" text NOT NULL,
                    "OccurredAt" timestamp with time zone NOT NULL,
                    "Attempts" integer NOT NULL,
                    "DispatchedAt" timestamp with time zone NULL
                )
                """);
        }
        await db.Database.ExecuteSqlRawAsync("""CREATE INDEX IF NOT EXISTS "IX_EventSubscriptions_OrganizationId" ON "EventSubscriptions" ("OrganizationId")""");
        await db.Database.ExecuteSqlRawAsync("""CREATE INDEX IF NOT EXISTS "IX_OutboxMessages_DispatchedAt" ON "OutboxMessages" ("DispatchedAt")""");
    }
}
