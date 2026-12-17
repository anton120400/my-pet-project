using DirectoryService.Domain.ValueObjects;

namespace DirectoryService.Domain.Tests.ValueObjects;

public class LocationAddressTests
{
    [Theory]
    [InlineData("Москва, ул. Мира, 1", "Москва, ул. Мира, 1")]
    [InlineData("  10 Downing St  ", "10 Downing St")]
    public void Create_Should_Store_Validated_Value(string input, string expected)
    {
        var value = LocationAddress.Create(input);

        Assert.Equal(expected, value.Value);
        Assert.Equal(LocationAddress.Create(expected), value);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void Create_Should_Reject_Invalid_Value(string? input)
    {
        Assert.Throws<ArgumentException>("value", () => LocationAddress.Create(input!));
    }
}
