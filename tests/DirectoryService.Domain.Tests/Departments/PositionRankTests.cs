using DirectoryService.Domain.Department_context;

namespace DirectoryService.Domain.Tests.Departments;

public class PositionRankTests
{
    private readonly DirectoryCatalog _catalog = new();

    [Fact]
    public void AttachPosition_Should_Assign_Consecutive_Ranks_Per_Department()
    {
        var first = CreateDepartment("IT", "it");
        var second = CreateDepartment("Sales", "sales");
        var developer = _catalog.CreatePosition(Guid.NewGuid(), "Developer", "");
        var director = _catalog.CreatePosition(Guid.NewGuid(), "Director", "");

        Assert.Equal(1, _catalog.AttachPosition(first.Id, developer.Id).Rank);
        Assert.Equal(2, _catalog.AttachPosition(first.Id, director.Id).Rank);
        Assert.Equal(1, _catalog.AttachPosition(second.Id, director.Id).Rank);
    }

    [Theory]
    [InlineData(0, 3, 3, 1, 2, 4)]
    [InlineData(3, 2, 1, 3, 4, 2)]
    [InlineData(1, 2, 1, 2, 3, 4)]
    public void MovePosition_Should_Shift_Only_The_Affected_Ranks(
        int index, int targetRank, int first, int second, int third, int fourth)
    {
        var department = CreateDepartment("IT", "it");
        var links = AttachFourPositions(department);
        var otherDepartment = CreateDepartment("Sales", "sales");
        var sharedLink = _catalog.AttachPosition(otherDepartment.Id, links[index].PositionId);

        _catalog.MovePosition(department.Id, links[index].PositionId, targetRank);

        Assert.Equal(new[] { first, second, third, fourth }, links.Select(link => link.Rank));
        Assert.Equal(1, sharedLink.Rank);
    }

    [Theory]
    [InlineData(-1)]
    [InlineData(0)]
    [InlineData(5)]
    public void MovePosition_Should_Reject_Rank_Outside_Department_Order(int rank)
    {
        var department = CreateDepartment("IT", "it");
        var links = AttachFourPositions(department);
        var updatedAt = department.UpdatedAt;

        Assert.Throws<ArgumentOutOfRangeException>("rank",
            () => _catalog.MovePosition(department.Id, links[0].PositionId, rank));
        Assert.Equal(new[] { 1, 2, 3, 4 }, links.Select(link => link.Rank));
        Assert.Equal(updatedAt, department.UpdatedAt);
    }

    [Fact]
    public void MovePosition_Should_Reject_Position_Linked_Only_To_Another_Department()
    {
        var department = CreateDepartment("IT", "it");
        var other = CreateDepartment("Sales", "sales");
        var link = AttachFourPositions(other)[0];

        Assert.Throws<InvalidOperationException>(
            () => _catalog.MovePosition(department.Id, link.PositionId, 1));
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void MovePosition_Should_Reject_Archived_Department_Or_Position(bool archiveDepartment)
    {
        var department = CreateDepartment("IT", "it");
        var position = _catalog.CreatePosition(Guid.NewGuid(), "Developer", "");
        var link = _catalog.AttachPosition(department.Id, position.Id);
        if (archiveDepartment)
            department.Archive();
        else
            position.Archive();

        Assert.Throws<InvalidOperationException>(() => _catalog.MovePosition(department.Id, position.Id, 1));
        Assert.Equal(1, link.Rank);
    }

    private Department CreateDepartment(string name, string identifier) =>
        _catalog.CreateDepartment(Guid.NewGuid(), name, identifier);

    private DepartmentPosition[] AttachFourPositions(Department department) =>
        Enumerable.Range(1, 4)
            .Select(index => _catalog.CreatePosition(Guid.NewGuid(), $"Position {index}", ""))
            .Select(position => _catalog.AttachPosition(department.Id, position.Id))
            .ToArray();
}
