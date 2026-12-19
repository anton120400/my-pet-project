namespace DirectoryService.Domain.Tests.Positions;

public class PositionTests
{
    private readonly DirectoryCatalog _catalog = new();

    [Fact]
    public void CreatePosition_Should_Reject_Duplicate_Name_Regardless_Of_Case()
    {
        _catalog.CreatePosition(Guid.NewGuid(), "Developer", "");

        Assert.Throws<InvalidOperationException>(
            () => _catalog.CreatePosition(Guid.NewGuid(), " developer ", ""));
    }

    [Fact]
    public void CreatePosition_Should_Reject_Empty_Id()
    {
        Assert.Throws<ArgumentException>("id", () => _catalog.CreatePosition(Guid.Empty, "Developer", ""));
    }

    [Fact]
    public void RenamePosition_Should_Update_Name_And_Time()
    {
        var position = _catalog.CreatePosition(Guid.NewGuid(), "Developer", "Builds software");
        var createdAt = position.CreatedAt;
        var before = DateTime.UtcNow;

        _catalog.RenamePosition(position.Id, "  Lead developer  ");

        Assert.Equal("Lead developer", position.Name.Value);
        Assert.Equal("Builds software", position.Description.Value);
        Assert.Equal(createdAt, position.CreatedAt);
        Assert.InRange(position.UpdatedAt, before, DateTime.UtcNow);
        Assert.Equal(DateTimeKind.Utc, position.UpdatedAt.Kind);
    }

    [Theory]
    [InlineData("Lead", typeof(InvalidOperationException))]
    [InlineData(" ", typeof(ArgumentException))]
    public void RenamePosition_Should_Reject_Invalid_Or_Duplicate_Name(string name, Type exceptionType)
    {
        var position = _catalog.CreatePosition(Guid.NewGuid(), "Developer", "");
        _catalog.CreatePosition(Guid.NewGuid(), "Lead", "");
        var updatedAt = position.UpdatedAt;

        Assert.Throws(exceptionType, () => _catalog.RenamePosition(position.Id, name));
        Assert.Equal("Developer", position.Name.Value);
        Assert.Equal(updatedAt, position.UpdatedAt);
    }

    [Fact]
    public void RenamePosition_Should_Reject_Archived_Position()
    {
        var position = _catalog.CreatePosition(Guid.NewGuid(), "Developer", "");
        position.Archive();
        var updatedAt = position.UpdatedAt;

        Assert.Throws<InvalidOperationException>(() => _catalog.RenamePosition(position.Id, "Lead"));
        Assert.False(position.IsActive);
        Assert.Equal("Developer", position.Name.Value);
        Assert.Equal(updatedAt, position.UpdatedAt);
    }
}
