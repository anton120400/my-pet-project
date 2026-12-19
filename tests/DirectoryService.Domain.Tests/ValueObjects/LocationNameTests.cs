using DirectoryService.Domain.ValueObjects;

namespace DirectoryService.Domain.Tests.ValueObjects;

public class LocationNameTests
{
    [Theory]
    [InlineData("Офис", "Офис")]
    [InlineData("  New York  ", "New York")]
    public void Create_Should_Store_Validated_Value(string input, string expected)
    {
        var value = LocationName.Create(input);

        Assert.Equal(expected, value.Value);
        Assert.Equal(LocationName.Create(expected), value);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void Create_Should_Reject_Invalid_Value(string? input)
    {
        Assert.Throws<ArgumentException>("value", () => LocationName.Create(input!));
    }
}
