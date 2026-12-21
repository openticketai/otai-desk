using Microsoft.EntityFrameworkCore;
using OtaiDesk.Domain;
using OtaiDesk.Shared;

namespace OtaiDesk.Data;

public sealed class OrganizationRow
{
    public Guid Id { get; set; }
    public required string Name { get; set; }
    public required string Slug { get; set; }
    public List<UserRow> Users { get; set; } = [];
}

public sealed class RightRow
{
    public Guid Id { get; set; }
    public required string Name { get; set; }
    public string Description { get; set; } = "";
    public DateTimeOffset? ArchivedAt { get; set; }
    public List<RoleRow> Roles { get; set; } = [];
}

public sealed class RoleRow
{
    public Guid Id { get; set; }
    public required string Name { get; set; }
    public DateTimeOffset? ArchivedAt { get; set; }
    public List<RightRow> Rights { get; set; } = [];
    public List<UserRow> Users { get; set; } = [];
}

public sealed class DesignRow
{
    public required string Id { get; set; }
    public required string Name { get; set; }
    public bool IsBuiltIn { get; set; }
    public Guid? OwnerUserId { get; set; }
    public required string Bg { get; set; }
    public required string Surface { get; set; }
    public required string Border { get; set; }
    public required string Text { get; set; }
    public required string TextDim { get; set; }
    public required string Accent { get; set; }
    public required string Radius { get; set; }
    public required string Space { get; set; }
    public DateTimeOffset? ArchivedAt { get; set; }
    public UserRow? Owner { get; set; }
}

public sealed class UserRow
{
    public Guid Id { get; set; }
    public Guid OrganizationId { get; set; }
    public Guid? CustomerAccountId { get; set; }
    public required string Email { get; set; }
    public string? OidcSubject { get; set; }
    public required string DisplayName { get; set; }
    public required string FirstName { get; set; }
    public required string LastName { get; set; }
    public required string PasswordHash { get; set; }
    public bool IsActive { get; set; }
    public required string DesignId { get; set; }
    public OrganizationRow? Organization { get; set; }
    public DesignRow? Design { get; set; }
    public List<RoleRow> Roles { get; set; } = [];
}

public sealed class AttributeDefinitionRow
{
    public Guid Id { get; set; }
    public Guid OrganizationId { get; set; }
    public required string Name { get; set; }
    public required string Label { get; set; }
    public required string Description { get; set; }
    public required string ValueKind { get; set; }
    public required string InputKind { get; set; }
    public required string ViewKind { get; set; }
    public required string GroupName { get; set; }
    public bool Required { get; set; }
    public bool IsSystem { get; set; }
    public string? OptionsJson { get; set; }
    public DateTimeOffset? ArchivedAt { get; set; }
}

public sealed class CustomerAccountRow
{
    public Guid Id { get; set; }
    public Guid OrganizationId { get; set; }
    public required string Name { get; set; }
    public string? Domain { get; set; }
    public DateTimeOffset CreatedAt { get; set; }
    public DateTimeOffset? ArchivedAt { get; set; }
}

public sealed class PackageInstallRow
{
    public required string Id { get; set; }
    public DateTimeOffset InstalledAt { get; set; }
}

public sealed class TextOverrideRow
{
    public Guid Id { get; set; }
    public Guid OrganizationId { get; set; }
    public required string Culture { get; set; }
    public required string Name { get; set; }
    public required string Value { get; set; }
}

public sealed class FaqRow
{
    public Guid Id { get; set; }
    public Guid OrganizationId { get; set; }
    public required string Question { get; set; }
    public required string Answer { get; set; }
    public DateTimeOffset CreatedAt { get; set; }
    public DateTimeOffset UpdatedAt { get; set; }
    public DateTimeOffset? ArchivedAt { get; set; }
}

public sealed class OtaiDeskDb(DbContextOptions<OtaiDeskDb> options, IEnumerable<IDeskModule> modules) : DbContext(options)
{
    public DbSet<OrganizationRow> Organizations => Set<OrganizationRow>();
    public DbSet<RightRow> Rights => Set<RightRow>();
    public DbSet<RoleRow> Roles => Set<RoleRow>();
    public DbSet<DesignRow> Designs => Set<DesignRow>();
    public DbSet<UserRow> Users => Set<UserRow>();
    public DbSet<AttributeDefinitionRow> AttributeDefinitions => Set<AttributeDefinitionRow>();
    public DbSet<CustomerAccountRow> CustomerAccounts => Set<CustomerAccountRow>();
    public DbSet<FaqRow> Faqs => Set<FaqRow>();
    public DbSet<PackageInstallRow> PackageInstalls => Set<PackageInstallRow>();
    public DbSet<TextOverrideRow> TextOverrides => Set<TextOverrideRow>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<OrganizationRow>().HasIndex(row => row.Slug).IsUnique();
        modelBuilder.Entity<RightRow>().HasIndex(row => row.Name).IsUnique();
        modelBuilder.Entity<RoleRow>().HasIndex(row => row.Name).IsUnique();
        modelBuilder.Entity<RoleRow>().HasMany(row => row.Rights).WithMany(row => row.Roles);
        modelBuilder.Entity<UserRow>().HasIndex(row => row.Email).IsUnique();
        modelBuilder.Entity<UserRow>().HasIndex(row => row.OidcSubject).IsUnique();
        modelBuilder.Entity<UserRow>().HasOne(row => row.Design).WithMany().HasForeignKey(row => row.DesignId).OnDelete(DeleteBehavior.Restrict);
        modelBuilder.Entity<UserRow>().HasMany(row => row.Roles).WithMany(row => row.Users);
        modelBuilder.Entity<DesignRow>().HasOne(row => row.Owner).WithMany().HasForeignKey(row => row.OwnerUserId).OnDelete(DeleteBehavior.Restrict);
        modelBuilder.Entity<AttributeDefinitionRow>().HasIndex(row => new { row.OrganizationId, row.Name }).IsUnique();
        modelBuilder.Entity<PackageInstallRow>().HasKey(row => row.Id);
        modelBuilder.Entity<TextOverrideRow>().HasIndex(row => new { row.OrganizationId, row.Culture, row.Name }).IsUnique();
        foreach (var module in modules)
        {
            module.BuildModel(modelBuilder);
        }
    }
}
