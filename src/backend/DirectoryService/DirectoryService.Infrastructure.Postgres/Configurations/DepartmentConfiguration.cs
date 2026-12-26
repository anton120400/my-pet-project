using DirectoryService.Domain.Department_context;
using DirectoryService.Domain.ValueObjects;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DirectoryService.Infrastructure.Postgres.Configurations;

internal sealed class DepartmentConfiguration : IEntityTypeConfiguration<Department>
{
    public void Configure(EntityTypeBuilder<Department> builder)
    {
        builder.ToTable("departments");
        builder.HasKey(entity => entity.Id);
        builder.Property(entity => entity.Id).HasColumnName("id").ValueGeneratedNever();
        builder.Property(entity => entity.Name).HasColumnName("department_name").HasMaxLength(255)
            .HasConversion(value => value.Value, value => DepartmentName.Create(value)).IsRequired();
        builder.Property(entity => entity.CreatedAt).HasColumnName("created_at");
        builder.Ignore(entity => entity.UpdatedAt);
        builder.Property<DateTime?>("_updatedAt").HasColumnName("updated_at");
        builder.Property(entity => entity.DeletedAt).HasColumnName("deleted_at");
        builder.Ignore(entity => entity.IsActive);

        builder.Property(entity => entity.Identifier).HasColumnName("department_identifier").HasMaxLength(255)
            .HasConversion(value => value.Value, value => DepartmentIdentifier.Create(value)).IsRequired();
        builder.Property(entity => entity.ParentId).HasColumnName("parent_id");
        builder.HasOne<Department>().WithMany().HasForeignKey(entity => entity.ParentId)
            .OnDelete(DeleteBehavior.Restrict);
        builder.Property(entity => entity.Path).HasColumnName("department_path")
            .HasConversion(value => value.Value, value => DepartmentPath.Parse(value)).IsRequired();
        builder.Ignore(entity => entity.Depth);
        builder.Property<int>("StoredDepth").HasColumnName("department_depth")
            .HasComputedColumnSql("length(department_path) - length(replace(department_path, '.', ''))", stored: true);
        builder.HasIndex(entity => entity.Name).IsUnique();
        builder.Property<string>("NormalizedName").HasColumnName("normalized_name")
            .HasComputedColumnSql("lower(department_name)", stored: true);
        builder.HasIndex("NormalizedName").IsUnique();
    }
}
