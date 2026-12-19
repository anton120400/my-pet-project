using DirectoryService.Domain.ValueObjects;

namespace DirectoryService.Domain.Tests.ValueObjects;

public class DepartmentNameTests
{
    [Theory]
    [InlineData("Разработка", "Разработка")]
    [InlineData("  Sales  ", "Sales")]
    public void Create_Should_Store_Validated_Value(string input, string expected)
    {
        var value = DepartmentName.Create(input);

        Assert.Equal(expected, value.Value);
        Assert.Equal(DepartmentName.Create(expected), value);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void Create_Should_Reject_Invalid_Value(string? input)
    {
        Assert.Throws<ArgumentException>("value", () => DepartmentName.Create(input!));
    }
}
