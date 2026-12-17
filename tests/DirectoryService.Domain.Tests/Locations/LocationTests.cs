using DirectoryService.Domain.Location_context;
using DirectoryService.Domain.ValueObjects;

namespace DirectoryService.Domain.Tests.Locations;

public class LocationTests
{
    [Fact]
    public void CreateLocation_Should_Reject_Empty_Id()
    {
        var catalog = new DirectoryCatalog();

        Assert.Throws<ArgumentException>("id",
            () => catalog.CreateLocation(Guid.Empty, "Офис", "Первый адрес", "Europe/Moscow"));
    }

    [Fact]
    public void UpdateLocation_Should_Change_Details_And_Refresh_UpdatedAt()
    {
        var catalog = new DirectoryCatalog();
        var location = CreateLocation(catalog);
        var createdAt = location.CreatedAt;
        var previousUpdatedAt = location.UpdatedAt;
        var beforeUpdate = DateTime.UtcNow;

        catalog.UpdateLocation(location.Id, "Филиал", "Новый адрес", "America/New_York");

        Assert.Equal("Филиал", location.Name.Value);
        Assert.Equal("Новый адрес", location.Address.Value);
        Assert.Equal("America/New_York", location.TimeZone.Value);
        Assert.Equal(createdAt, location.CreatedAt);
        Assert.True(location.UpdatedAt >= previousUpdatedAt);
        Assert.InRange(location.UpdatedAt, beforeUpdate, DateTime.UtcNow);
        Assert.Equal(DateTimeKind.Utc, location.UpdatedAt.Kind);
    }

    [Fact]
    public void UpdateLocation_Should_Leave_State_Unchanged_When_TimeZone_Is_Invalid()
    {
        var catalog = new DirectoryCatalog();
        var location = CreateLocation(catalog);
        var updatedAt = location.UpdatedAt;

        Assert.Throws<ArgumentException>(
            () => catalog.UpdateLocation(location.Id, "Филиал", "Новый адрес", "Europe/Imaginary"));

        AssertOriginalDetails(location, updatedAt);
    }

    [Fact]
    public void UpdateLocation_Should_Reject_Archived_Location_Through_Catalog()
    {
        var catalog = new DirectoryCatalog();
        var location = CreateLocation(catalog);
        location.Archive();
        var archivedAt = location.UpdatedAt;

        Assert.Throws<InvalidOperationException>(
            () => catalog.UpdateLocation(location.Id, "Филиал", "Новый адрес", "America/New_York"));

        Assert.False(location.IsActive);
        AssertOriginalDetails(location, archivedAt);
    }

    [Fact]
    public void Update_Should_Reject_Archived_Location_When_Called_Directly()
    {
        var location = CreateLocation(new DirectoryCatalog());
        location.Archive();
        var archivedAt = location.UpdatedAt;

        Assert.Throws<InvalidOperationException>(() => location.Update(
            LocationName.Create("Филиал"),
            LocationAddress.Create("Новый адрес"),
            LocationTimeZone.Create("America/New_York")));

        AssertOriginalDetails(location, archivedAt);
    }

    private static Location CreateLocation(DirectoryCatalog catalog) =>
        catalog.CreateLocation(Guid.NewGuid(), "Офис", "Первый адрес", "Europe/Moscow");

    private static void AssertOriginalDetails(Location location, DateTime updatedAt)
    {
        Assert.Equal("Офис", location.Name.Value);
        Assert.Equal("Первый адрес", location.Address.Value);
        Assert.Equal("Europe/Moscow", location.TimeZone.Value);
        Assert.Equal(updatedAt, location.UpdatedAt);
    }
}
