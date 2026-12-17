using DirectoryService.Domain.Department_context;
using DirectoryService.Domain.Location_context;

namespace DirectoryService.Domain.Tests.Departments;

public class DepartmentLinkTests
{
    private readonly DirectoryCatalog _catalog = new();

    [Fact]
    public void AttachLocation_Should_Support_Many_To_Many()
    {
        var first = CreateDepartment("IT", "it");
        var second = CreateDepartment("Sales", "sales");
        var office = CreateLocation("Address 1");
        var annex = CreateLocation("Address 2");

        var link = _catalog.AttachLocation(first.Id, office.Id);
        _catalog.AttachLocation(first.Id, annex.Id);
        _catalog.AttachLocation(second.Id, office.Id);

        Assert.Equal(first.Id, link.DepartmentId);
        Assert.Equal(office.Id, link.LocationId);
        Assert.Equal(3, _catalog.DepartmentLocations.Count);
    }

    [Fact]
    public void AttachPosition_Should_Support_Many_To_Many()
    {
        var first = CreateDepartment("IT", "it");
        var second = CreateDepartment("Sales", "sales");
        var developer = _catalog.CreatePosition(Guid.NewGuid(), "Developer", "");
        var lead = _catalog.CreatePosition(Guid.NewGuid(), "Lead", "");

        var link = _catalog.AttachPosition(first.Id, developer.Id);
        _catalog.AttachPosition(first.Id, lead.Id);
        _catalog.AttachPosition(second.Id, developer.Id);

        Assert.Equal(first.Id, link.DepartmentId);
        Assert.Equal(developer.Id, link.PositionId);
        Assert.Equal(3, _catalog.DepartmentPositions.Count);
    }

    [Fact]
    public void AttachPosition_Should_Reject_Same_Position_Twice()
    {
        var department = CreateDepartment("IT", "it");
        var position = _catalog.CreatePosition(Guid.NewGuid(), "Developer", "");
        _catalog.AttachPosition(department.Id, position.Id);

        Assert.Throws<InvalidOperationException>(() => _catalog.AttachPosition(department.Id, position.Id));
        Assert.Single(_catalog.DepartmentPositions);
    }

    [Fact]
    public void AttachLocation_Should_Reject_Same_Location_Twice()
    {
        var department = CreateDepartment("IT", "it");
        var location = CreateLocation("Address 1");
        _catalog.AttachLocation(department.Id, location.Id);

        Assert.Throws<InvalidOperationException>(() => _catalog.AttachLocation(department.Id, location.Id));
        Assert.Single(_catalog.DepartmentLocations);
    }

    [Fact]
    public void AttachLocation_Should_Reject_Duplicate_Address_Only_Within_The_Department()
    {
        var first = CreateDepartment("IT", "it");
        var second = CreateDepartment("Sales", "sales");
        var office = CreateLocation("Address 1");
        var other = CreateLocation(" address 1 ");
        _catalog.AttachLocation(first.Id, office.Id);

        Assert.Throws<InvalidOperationException>(() => _catalog.AttachLocation(first.Id, other.Id));

        _catalog.AttachLocation(second.Id, other.Id);
        Assert.Equal(2, _catalog.DepartmentLocations.Count);
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void UpdateLocation_Should_Check_Address_In_Every_Linked_Department(bool conflictingAddress)
    {
        var first = CreateDepartment("IT", "it");
        var second = CreateDepartment("Sales", "sales");
        var office = CreateLocation("Address 1");
        var other = CreateLocation("Address 2");
        _catalog.AttachLocation(first.Id, office.Id);
        _catalog.AttachLocation(second.Id, office.Id);
        _catalog.AttachLocation(second.Id, other.Id);

        if (conflictingAddress)
        {
            Assert.Throws<InvalidOperationException>(() =>
                _catalog.UpdateLocation(office.Id, "New name", " address 2 ", "Europe/Moscow"));
            Assert.Equal("Address 1", office.Address.Value);
            Assert.Equal("Office", office.Name.Value);
        }
        else
        {
            _catalog.UpdateLocation(office.Id, "New name", "Address 3", "Europe/Moscow");
            Assert.Equal("Address 3", office.Address.Value);
        }
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void AttachLocation_Should_Reject_Empty_Or_Unknown_Id(bool empty)
    {
        var department = CreateDepartment("IT", "it");
        var id = empty ? Guid.Empty : Guid.NewGuid();
        var exception = empty ? typeof(ArgumentException) : typeof(InvalidOperationException);

        Assert.Throws(exception, () => _catalog.AttachLocation(department.Id, id));
        Assert.Empty(_catalog.DepartmentLocations);
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void AttachLocation_Should_Reject_Archived_End_Of_Relationship(bool archiveDepartment)
    {
        var department = CreateDepartment("IT", "it");
        var location = CreateLocation("Address 1");
        if (archiveDepartment)
            department.Archive();
        else
            location.Archive();

        Assert.Throws<InvalidOperationException>(() => _catalog.AttachLocation(department.Id, location.Id));
        Assert.Empty(_catalog.DepartmentLocations);
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void AttachPosition_Should_Reject_Archived_End_Of_Relationship(bool archiveDepartment)
    {
        var department = CreateDepartment("IT", "it");
        var position = _catalog.CreatePosition(Guid.NewGuid(), "Developer", "");
        if (archiveDepartment)
            department.Archive();
        else
            position.Archive();

        Assert.Throws<InvalidOperationException>(() => _catalog.AttachPosition(department.Id, position.Id));
        Assert.Empty(_catalog.DepartmentPositions);
    }

    [Fact]
    public void CreateLink_Should_Require_Both_Entities()
    {
        var department = CreateDepartment("IT", "it");
        var location = CreateLocation("Address 1");
        var position = _catalog.CreatePosition(Guid.NewGuid(), "Developer", "");

        Assert.Throws<ArgumentNullException>("department", () => DepartmentLocation.Create(null!, location));
        Assert.Throws<ArgumentNullException>("location", () => DepartmentLocation.Create(department, null!));
        Assert.Throws<ArgumentNullException>("department", () => DepartmentPosition.Create(null!, position));
        Assert.Throws<ArgumentNullException>("position", () => DepartmentPosition.Create(department, null!));
        Assert.Equal(1, DepartmentPosition.Create(department, position).Rank);
    }

    private Department CreateDepartment(string name, string identifier) =>
        _catalog.CreateDepartment(Guid.NewGuid(), name, identifier);

    private Location CreateLocation(string address) =>
        _catalog.CreateLocation(Guid.NewGuid(), "Office", address, "Europe/Moscow");
}
