using DirectoryService.Domain.ValueObjects;

namespace DirectoryService.Domain.Tests.ValueObjects;

public class DepartmentIdentifierTests
{
    [Theory]
    [InlineData("it", "it")]
    [InlineData("  support-team2  ", "support-team2")]
    public void Create_Should_Store_Validated_Value(string input, string expected)
    {
        var value = DepartmentIdentifier.Create(input);

        Assert.Equal(expected, value.Value);
        Assert.Equal(DepartmentIdentifier.Create(expected), value);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData("разработка")]
    [InlineData("IT")]
    [InlineData("it--support")]
    [InlineData("2team")]
    [InlineData("it.support")]
    public void Create_Should_Reject_Invalid_Value(string? input)
    {
        Assert.Throws<ArgumentException>("value", () => DepartmentIdentifier.Create(input!));
    }
}
