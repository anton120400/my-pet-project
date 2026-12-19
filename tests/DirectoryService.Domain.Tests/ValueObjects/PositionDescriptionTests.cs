using DirectoryService.Domain.ValueObjects;

namespace DirectoryService.Domain.Tests.ValueObjects;

public class PositionDescriptionTests
{
    [Theory]
    [InlineData("", "")]
    [InlineData("  Поддержка приложения  ", "Поддержка приложения")]
    public void Create_Should_Store_Validated_Value(string input, string expected)
    {
        var value = PositionDescription.Create(input);

        Assert.Equal(expected, value.Value);
        Assert.Equal(PositionDescription.Create(expected), value);
    }

    [Fact]
    public void Create_Should_Reject_Null()
    {
        Assert.Throws<ArgumentNullException>("value", () => PositionDescription.Create(null!));
    }
}
