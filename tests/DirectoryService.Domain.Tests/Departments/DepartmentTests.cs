using DirectoryService.Domain.Department_context;
using DirectoryService.Domain.ValueObjects;

namespace DirectoryService.Domain.Tests.Departments;

public class DepartmentTests
{
    private readonly DirectoryCatalog _catalog = new();

    [Fact]
    public void CreateDepartment_Should_Reject_Duplicate_Name_Regardless_Of_Case()
    {
        var parent = Create("IT", "it");

        Assert.Throws<InvalidOperationException>(() => Create(" it ", "other", parent.Id));
    }

    [Fact]
    public void CreateDepartment_Should_Reject_Empty_Id()
    {
        Assert.Throws<ArgumentException>("id", () => _catalog.CreateDepartment(Guid.Empty, "IT", "it"));
    }

    [Fact]
    public void CreateDepartment_Should_Reject_Archived_Parent()
    {
        var parent = Create("IT", "it");
        parent.Archive();

        Assert.Throws<InvalidOperationException>(() => Create("Support", "support", parent.Id));
    }

    [Fact]
    public void UpdateDepartment_Should_Update_Name_And_Keep_Path_When_Identifier_Is_Unchanged()
    {
        var department = Create("IT", "it");
        var path = department.Path;
        var createdAt = department.CreatedAt;
        var before = DateTime.UtcNow;

        _catalog.UpdateDepartment(department.Id, "Engineering", "it");

        Assert.Equal("Engineering", department.Name.Value);
        Assert.Equal(path, department.Path);
        Assert.Equal(createdAt, department.CreatedAt);
        Assert.InRange(department.UpdatedAt, before, DateTime.UtcNow);
    }

    [Fact]
    public void UpdateDepartment_Should_Reject_Duplicate_Name()
    {
        var department = Create("IT", "it");
        Create("Sales", "sales");
        var updatedAt = department.UpdatedAt;

        Assert.Throws<InvalidOperationException>(() => _catalog.UpdateDepartment(department.Id, " SALES ", "new-it"));
        Assert.Equal("IT", department.Name.Value);
        Assert.Equal("it", department.Path.Value);
        Assert.Equal(updatedAt, department.UpdatedAt);
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void UpdateDepartment_Should_Reject_Archived_Department(bool throughCatalog)
    {
        var department = Create("IT", "it");
        department.Archive();
        var updatedAt = department.UpdatedAt;

        if (throughCatalog)
            Assert.Throws<InvalidOperationException>(() => _catalog.UpdateDepartment(department.Id, "Engineering", "it"));
        else
            Assert.Throws<InvalidOperationException>(() =>
                department.Update(DepartmentName.Create("Engineering"), DepartmentIdentifier.Create("it")));

        Assert.False(department.IsActive);
        Assert.Equal("IT", department.Name.Value);
        Assert.Equal(updatedAt, department.UpdatedAt);
    }

    [Theory]
    [InlineData(true, "company", "company.analytics")]
    [InlineData(false, "it.company", "it.company.analytics")]
    public void UpdateDepartment_Should_Rebuild_Descendant_Paths_When_Identifier_Changes(
        bool renameRoot, string expectedPath, string expectedChildPath)
    {
        var root = Create("IT", "it");
        var target = renameRoot ? root : Create("Support", "support", root.Id);
        var child = Create("Analytics", "analytics", target.Id);

        _catalog.UpdateDepartment(target.Id, "Operations", "company");

        Assert.Equal(expectedPath, target.Path.Value);
        Assert.Equal(expectedChildPath, child.Path.Value);
        Assert.Equal(target.Id, child.ParentId);
    }

    [Fact]
    public void UpdateDepartment_Should_Leave_Entire_Branch_Unchanged_When_Identifier_Would_Repeat()
    {
        var root = Create("IT", "it");
        var child = Create("Support", "support", root.Id);
        var updatedAt = root.UpdatedAt;

        Assert.Throws<ArgumentException>(() => _catalog.UpdateDepartment(root.Id, "Engineering", "support"));

        Assert.Equal("IT", root.Name.Value);
        Assert.Equal("it", root.Identifier.Value);
        Assert.Equal("it", root.Path.Value);
        Assert.Equal("it.support", child.Path.Value);
        Assert.Equal(updatedAt, root.UpdatedAt);
    }

    [Fact]
    public void AttachDepartment_Should_Rebuild_Paths_And_Depths_Of_Descendants()
    {
        var root = Create("IT", "it");
        var target = Create("Platform", "platform", root.Id);
        var moving = Create("Support", "support");
        var child = Create("Analytics", "analytics", moving.Id);

        _catalog.AttachDepartment(moving.Id, target.Id);

        Assert.Equal(target.Id, moving.ParentId);
        Assert.Equal(2, moving.Depth);
        Assert.Equal("it.platform.support", moving.Path.Value);
        Assert.Equal(moving.Id, child.ParentId);
        Assert.Equal(3, child.Depth);
        Assert.Equal("it.platform.support.analytics", child.Path.Value);
    }

    [Fact]
    public void AttachDepartment_Should_Reject_Attaching_To_Itself()
    {
        var department = Create("IT", "it");

        Assert.Throws<InvalidOperationException>(() => _catalog.AttachDepartment(department.Id, department.Id));
        Assert.Null(department.ParentId);
    }

    [Fact]
    public void AttachDepartment_Should_Reject_Attaching_To_Descendant()
    {
        var root = Create("IT", "it");
        var child = Create("Support", "support", root.Id);

        Assert.Throws<InvalidOperationException>(() => _catalog.AttachDepartment(root.Id, child.Id));
        Assert.Null(root.ParentId);
    }

    [Fact]
    public void AttachDepartment_Should_Reject_Attaching_To_Same_Parent_Twice()
    {
        var root = Create("IT", "it");
        var child = Create("Support", "support", root.Id);

        Assert.Throws<InvalidOperationException>(() => _catalog.AttachDepartment(child.Id, root.Id));
        Assert.Equal(root.Id, child.ParentId);
    }

    [Fact]
    public void AttachDepartment_Should_Leave_Branch_Unchanged_When_Descendant_Is_Archived()
    {
        var root = Create("IT", "it");
        var child = Create("Support", "support", root.Id);
        var target = Create("Sales", "sales");
        child.Archive();

        Assert.Throws<InvalidOperationException>(() => _catalog.AttachDepartment(root.Id, target.Id));

        Assert.Null(root.ParentId);
        Assert.Equal("it", root.Path.Value);
        Assert.Equal("it.support", child.Path.Value);
    }

    private Department Create(string name, string identifier, Guid? parentId = null) =>
        _catalog.CreateDepartment(Guid.NewGuid(), name, identifier, parentId);
}
