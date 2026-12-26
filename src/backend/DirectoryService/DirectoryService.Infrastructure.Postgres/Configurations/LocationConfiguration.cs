using DirectoryService.Domain.Location_context;
using DirectoryService.Domain.ValueObjects;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System.Text.Json;

namespace DirectoryService.Infrastructure.Postgres.Configurations;

internal sealed class LocationConfiguration : IEntityTypeConfiguration<Location>
{
    public void Configure(EntityTypeBuilder<Location> builder)
    {
        builder.ToTable("locations");
        builder.HasKey(entity => entity.Id);
        builder.Property(entity => entity.Id).HasColumnName("id").ValueGeneratedNever();
        builder.Property(entity => entity.Name).HasColumnName("location_name").HasMaxLength(255)
            .HasConversion(value => value.Value, value => LocationName.Create(value)).IsRequired();
        builder.Property(entity => entity.CreatedAt).HasColumnName("created_at");
        builder.Ignore(entity => entity.UpdatedAt);
        builder.Property<DateTime?>("_updatedAt").HasColumnName("updated_at");
        builder.Property(entity => entity.DeletedAt).HasColumnName("deleted_at");
        builder.Ignore(entity => entity.IsActive);

        builder.Property(entity => entity.Address).HasColumnName("location_address").HasColumnType("jsonb")
            .HasConversion(
                address => JsonSerializer.Serialize(address.Value, (JsonSerializerOptions?)null),
                json => LocationAddress.Create(JsonSerializer.Deserialize<string>(json, (JsonSerializerOptions?)null)!))
            .IsRequired();
        builder.Property(entity => entity.TimeZone).HasColumnName("iana_time_zone").HasMaxLength(255)
            .HasConversion(value => value.Value, value => LocationTimeZone.Create(value)).IsRequired();
    }
}
