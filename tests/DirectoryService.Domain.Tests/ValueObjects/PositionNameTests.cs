using DirectoryService.Domain.ValueObjects;

namespace DirectoryService.Domain.Tests.ValueObjects;

public class PositionNameTests
{
    [Theory]
    [InlineData("Разработчик", "Разработчик")]
    [InlineData("  Team Lead  ", "Team Lead")]
    public void Create_Should_Store_Validated_Value(string input, string expected)
    {
        var value = PositionName.Create(input);

        Assert.Equal(expected, value.Value);
        Assert.Equal(PositionName.Create(expected), value);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void Create_Should_Reject_Invalid_Value(string? input)
    {
        Assert.Throws<ArgumentException>("value", () => PositionName.Create(input!));
    }
}
