using CleanTemplate.Domain.Projects;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CleanTemplate.Infrastructure.Persistence;

internal class ProjectConfiguration : IEntityTypeConfiguration<Project>
{
    public void Configure(EntityTypeBuilder<Project> project)
    {
        project.Property(p => p.Id).ValueGeneratedNever();
        // NOCASE: "Website" and "website" count as the same name.
        project.Property(p => p.Name).HasMaxLength(Project.MaxNameLength).UseCollation("NOCASE");
        project.HasIndex(p => p.Name).IsUnique();
        project.Property(p => p.Version).IsConcurrencyToken();
        project.HasMany(p => p.WorkItems).WithOne().HasForeignKey("ProjectId").IsRequired().OnDelete(DeleteBehavior.Cascade);
        project.Navigation(p => p.WorkItems).UsePropertyAccessMode(PropertyAccessMode.Field);
    }
}

internal class WorkItemConfiguration : IEntityTypeConfiguration<WorkItem>
{
    public void Configure(EntityTypeBuilder<WorkItem> item)
    {
        item.ToTable("WorkItems");
        item.Property(i => i.Id).ValueGeneratedNever();
        item.Property(i => i.Title).HasMaxLength(WorkItem.MaxTitleLength);
        item.Property(i => i.Status).HasConversion<string>().HasMaxLength(20);
    }
}
