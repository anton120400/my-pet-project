using DirectoryService.Domain.Department_context;
using DirectoryService.Domain.Location_context;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DirectoryService.Infrastructure.Postgres.Configurations;

internal sealed class DepartmentLocationConfiguration : IEntityTypeConfiguration<DepartmentLocation>
{
    public void Configure(EntityTypeBuilder<DepartmentLocation> builder)
    {
        builder.ToTable("department_locations");
        builder.HasKey(link => new { link.DepartmentId, link.LocationId });
        builder.Property(link => link.DepartmentId).HasColumnName("department_id");
        builder.Property(link => link.LocationId).HasColumnName("location_id");
        builder.HasOne<Department>().WithMany().HasForeignKey(link => link.DepartmentId)
            .OnDelete(DeleteBehavior.Restrict);
        builder.HasOne<Location>().WithMany().HasForeignKey(link => link.LocationId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
