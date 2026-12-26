using DirectoryService.Domain.Department_context;
using DirectoryService.Domain.Position_context;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DirectoryService.Infrastructure.Postgres.Configurations;

internal sealed class DepartmentPositionConfiguration : IEntityTypeConfiguration<DepartmentPosition>
{
    public void Configure(EntityTypeBuilder<DepartmentPosition> builder)
    {
        builder.ToTable("department_positions", table => table.HasCheckConstraint("ck_department_positions_rank", "rank > 0"));
        builder.HasKey(link => new { link.DepartmentId, link.PositionId });
        builder.Property(link => link.DepartmentId).HasColumnName("department_id");
        builder.Property(link => link.PositionId).HasColumnName("position_id");
        builder.Property(link => link.Rank).HasColumnName("rank");
        // Уникальность пары (department_id, rank) проверяется в конце транзакции.
        // Ограничение задано в InitialCreate, чтобы EF мог сохранять перестановку рангов.
        builder.HasOne<Department>().WithMany().HasForeignKey(link => link.DepartmentId)
            .OnDelete(DeleteBehavior.Restrict);
        builder.HasOne<Position>().WithMany().HasForeignKey(link => link.PositionId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
