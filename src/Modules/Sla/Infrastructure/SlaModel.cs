using Microsoft.EntityFrameworkCore;
using OtaiDesk.Modules.Sla.Domain;

namespace OtaiDesk.Modules.Sla.Infrastructure;

public static class SlaModel
{
    public static void Build(ModelBuilder model)
    {
        model.Entity<AppliedSla>(sla =>
        {
            sla.ToTable("AppliedSlas");
            sla.Property(row => row.Id).ValueGeneratedNever();
            sla.HasIndex(row => row.OrganizationId).IsUnique();
        });
        model.Entity<SlaClock>(clock =>
        {
            clock.ToTable("SlaClocks");
            clock.HasKey(row => row.TicketId);
            clock.Property(row => row.TicketId).ValueGeneratedNever();
            clock.HasIndex(row => row.OrganizationId);
        });
    }
}
