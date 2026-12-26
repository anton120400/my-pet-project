using DirectoryService.Domain.Position_context;
using DirectoryService.Domain.ValueObjects;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DirectoryService.Infrastructure.Postgres.Configurations;

internal sealed class PositionConfiguration : IEntityTypeConfiguration<Position>
{
    public void Configure(EntityTypeBuilder<Position> builder)
    {
        builder.ToTable("positions");
        builder.HasKey(entity => entity.Id);
        builder.Property(entity => entity.Id).HasColumnName("id").ValueGeneratedNever();
        builder.Property(entity => entity.Name).HasColumnName("position_name").HasMaxLength(255)
            .HasConversion(value => value.Value, value => PositionName.Create(value)).IsRequired();
        builder.Property(entity => entity.CreatedAt).HasColumnName("created_at");
        builder.Ignore(entity => entity.UpdatedAt);
        builder.Property<DateTime?>("_updatedAt").HasColumnName("updated_at");
        builder.Property(entity => entity.DeletedAt).HasColumnName("deleted_at");
        builder.Ignore(entity => entity.IsActive);

        builder.Property(entity => entity.Description).HasColumnName("description")
            .HasConversion(value => value.Value, value => PositionDescription.Create(value)).IsRequired();
        builder.Property<string>("NormalizedName").HasColumnName("normalized_name")
            .HasComputedColumnSql("lower(position_name)", stored: true);
        builder.HasIndex("NormalizedName").IsUnique();
    }
}
