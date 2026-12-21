using Microsoft.EntityFrameworkCore;

namespace OtaiDesk.Modules.Events.Infrastructure;

public static class EventModel
{
    public static void Build(ModelBuilder model)
    {
        model.Entity<EventSubscriptionRow>(row =>
        {
            row.ToTable("EventSubscriptions");
            row.Property(item => item.Id).ValueGeneratedNever();
            row.HasIndex(item => item.OrganizationId);
        });
        model.Entity<OutboxMessageRow>(row =>
        {
            row.ToTable("OutboxMessages");
            row.Property(item => item.Id).ValueGeneratedNever();
            row.HasIndex(item => item.DispatchedAt);
        });
    }
}
