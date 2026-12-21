using Microsoft.EntityFrameworkCore;
using OtaiDesk.Modules.Workflows.Domain;

namespace OtaiDesk.Modules.Workflows.Infrastructure;

public static class WorkflowModel
{
    public static void Build(ModelBuilder model)
    {
        model.Entity<WorkflowPublication>(publication =>
        {
            publication.ToTable("WorkflowPublications");
            publication.Property(row => row.Id).ValueGeneratedNever();
            publication.Property(row => row.Definition).HasColumnType("jsonb");
            publication.HasIndex(row => new { row.OrganizationId, row.Name, row.Version }).IsUnique();
        });
    }
}
