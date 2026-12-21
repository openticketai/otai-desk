using System.Data;
using System.Data.Common;
using Microsoft.EntityFrameworkCore;
using OtaiDesk.Data;

namespace OtaiDesk.Modules.Views.Infrastructure;

public static class ViewSchema
{
    public static void Build(ModelBuilder model)
    {
        model.Entity<SavedViewRow>(view =>
        {
            view.ToTable("SavedViews");
            view.Property(row => row.Id).ValueGeneratedNever();
            view.HasIndex(row => new { row.OrganizationId, row.ObjectKind });
        });
        model.Entity<DashboardRow>(dashboard =>
        {
            dashboard.ToTable("Dashboards");
            dashboard.Property(row => row.Id).ValueGeneratedNever();
            dashboard.Property(row => row.Layout).IsRequired();
            dashboard.HasIndex(row => row.UserId).IsUnique();
            dashboard.HasMany(row => row.Widgets).WithOne().HasForeignKey(row => row.DashboardId);
        });
        model.Entity<DashboardWidgetRow>(widget =>
        {
            widget.ToTable("DashboardWidgets");
            widget.Property(row => row.Id).ValueGeneratedNever();
            widget.HasIndex(row => row.ViewId);
        });
    }

    public static async Task Align(OtaiDeskDb db)
    {
        var connection = db.Database.GetDbConnection();
        var openedHere = connection.State != ConnectionState.Open;
        if (openedHere)
        {
            await connection.OpenAsync();
        }
        try
        {
            var sqlite = (db.Database.ProviderName ?? "").Contains("Sqlite", StringComparison.Ordinal);
            if (!await Exists(connection, sqlite
                ? "SELECT 1 FROM sqlite_master WHERE type = 'table' AND name = @name LIMIT 1"
                : "SELECT 1 FROM information_schema.tables WHERE table_name = @name LIMIT 1", "Dashboards"))
            {
                return;
            }
            await AddColumn(connection, sqlite, "Layout", sqlite ? "TEXT NOT NULL DEFAULT 'auto'" : "text NOT NULL DEFAULT 'auto'");
            await AddColumn(connection, sqlite, "Columns", sqlite ? "INTEGER NOT NULL DEFAULT 2" : "integer NOT NULL DEFAULT 2");
        }
        finally
        {
            if (openedHere)
            {
                await connection.CloseAsync();
            }
        }
    }

    private static async Task AddColumn(DbConnection connection, bool sqlite, string name, string definition)
    {
        var present = await Exists(connection, sqlite
            ? "SELECT 1 FROM pragma_table_info('Dashboards') WHERE name = @name LIMIT 1"
            : "SELECT 1 FROM information_schema.columns WHERE table_name = 'Dashboards' AND column_name = @name LIMIT 1", name);
        if (present)
        {
            return;
        }
        await using var command = connection.CreateCommand();
        command.CommandText = sqlite
            ? $"ALTER TABLE Dashboards ADD COLUMN {name} {definition}"
            : $"ALTER TABLE \"Dashboards\" ADD COLUMN \"{name}\" {definition}";
        await command.ExecuteNonQueryAsync();
    }

    private static async Task<bool> Exists(DbConnection connection, string sql, string name)
    {
        await using var command = connection.CreateCommand();
        command.CommandText = sql;
        var parameter = command.CreateParameter();
        parameter.ParameterName = "@name";
        parameter.Value = name;
        command.Parameters.Add(parameter);
        var result = await command.ExecuteScalarAsync();
        return result is not null and not DBNull;
    }
}
