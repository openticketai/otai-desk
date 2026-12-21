using Microsoft.EntityFrameworkCore;

namespace OtaiDesk.Modules.Cmdb.Infrastructure;

public static class CmdbModel
{
    public static void Build(ModelBuilder model)
    {
        model.Entity<CiClassRow>(row =>
        {
            row.ToTable("ConfigItemClasses");
            row.Property(item => item.Id).ValueGeneratedNever();
            row.HasIndex(item => new { item.OrganizationId, item.Name }).IsUnique();
        });
        model.Entity<CiFactRow>(row =>
        {
            row.ToTable("ConfigItemAttributes");
            row.Property(item => item.Id).ValueGeneratedNever();
            row.HasIndex(item => new { item.ClassId, item.Name }).IsUnique();
        });
        model.Entity<CiCardRow>(row =>
        {
            row.ToTable("ConfigItemScreens");
            row.Property(item => item.Id).ValueGeneratedNever();
            row.HasIndex(item => item.ClassId);
        });
        model.Entity<CiItemRow>(row =>
        {
            row.ToTable("ConfigItems");
            row.Property(item => item.Id).ValueGeneratedNever();
            row.HasIndex(item => new { item.OrganizationId, item.Number });
        });
        model.Entity<CiValueRow>(row =>
        {
            row.ToTable("ConfigItemValues");
            row.Property(item => item.Id).ValueGeneratedNever();
            row.HasIndex(item => item.ItemId);
        });
        model.Entity<CiTicketRow>(row =>
        {
            row.ToTable("ConfigItemTickets");
            row.HasKey(item => new { item.ItemId, item.TicketId });
        });
    }
}
