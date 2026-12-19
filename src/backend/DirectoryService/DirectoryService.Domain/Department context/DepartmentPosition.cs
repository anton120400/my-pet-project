using DirectoryService.Domain.Position_context;

namespace DirectoryService.Domain.Department_context;

public sealed class DepartmentPosition
{
    public Guid DepartmentId { get; }
    public Guid PositionId { get; }
    public int Rank { get; private set; }

    private DepartmentPosition(Guid departmentId, Guid positionId, int rank)
    {
        DepartmentId = departmentId;
        PositionId = positionId;
        Rank = rank;
    }

    public static DepartmentPosition Create(Department department, Position position) =>
        Create(department, position, 1);

    internal static DepartmentPosition Create(Department department, Position position, int rank)
    {
        ArgumentNullException.ThrowIfNull(department);
        ArgumentNullException.ThrowIfNull(position);
        return new DepartmentPosition(department.Id, position.Id, rank);
    }

    internal void SetRank(int rank) => Rank = rank;
}
