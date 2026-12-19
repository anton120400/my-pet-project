using DirectoryService.Domain.ValueObjects;

namespace DirectoryService.Domain.Tests.ValueObjects;

public class LocationTimeZoneTests
{
    [Theory]
    [InlineData("Europe/Moscow", "Europe/Moscow")]
    [InlineData("  America/New_York  ", "America/New_York")]
    public void Create_Should_Store_Validated_Value(string input, string expected)
    {
        var value = LocationTimeZone.Create(input);

        Assert.Equal(expected, value.Value);
        Assert.Equal(LocationTimeZone.Create(expected), value);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData("Europe/Imaginary")]
    [InlineData("Russian Standard Time")]
    public void Create_Should_Reject_Invalid_Value(string? input)
    {
        Assert.Throws<ArgumentException>("value", () => LocationTimeZone.Create(input!));
    }
}
