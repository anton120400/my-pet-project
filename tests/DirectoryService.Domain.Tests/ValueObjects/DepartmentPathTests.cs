using System.Reflection;
using DirectoryService.Domain.ValueObjects;

namespace DirectoryService.Domain.Tests.ValueObjects;

public class DepartmentPathTests
{
    [Fact]
    public void Parse_Should_Reconstruct_Stored_Path_And_Depth()
    {
        var path = DepartmentPath.Parse("it.marketing.analytics");

        Assert.Equal("it.marketing.analytics", path.Value);
        Assert.Equal(2, path.Depth);
    }

    [Theory]
    [InlineData("")]
    [InlineData("it..marketing")]
    [InlineData("it.marketing.it")]
    [InlineData("it. marketing")]
    public void Parse_Should_Reject_Invalid_Stored_Path(string value)
    {
        Assert.Throws<ArgumentException>(() => DepartmentPath.Parse(value));
    }

    [Fact]
    public void CreateRoot_Should_Use_Identifier_And_Zero_Depth()
    {
        var root = DepartmentPath.CreateRoot(DepartmentIdentifier.Create("it"));

        Assert.Equal("it", root.Value);
        Assert.Equal(0, root.Depth);
    }

    [Theory]
    [InlineData("it", "marketing", "it.marketing")]
    [InlineData("it-support", "it", "it-support.it")]
    public void Append_Should_Add_A_Segment_Without_Changing_Parent(
        string rootIdentifier, string childIdentifier, string expectedPath)
    {
        var root = DepartmentPath.CreateRoot(DepartmentIdentifier.Create(rootIdentifier));

        var child = root.Append(DepartmentIdentifier.Create(childIdentifier));

        Assert.Equal(expectedPath, child.Value);
        Assert.Equal(1, child.Depth);
        Assert.Equal(rootIdentifier, root.Value);
        Assert.Equal(0, root.Depth);
    }

    [Fact]
    public void Append_Should_Allow_Maximum_Depth_And_Reject_The_Next_Level()
    {
        // Подготавливаем корректный глубокий путь без многократного копирования растущей строки.
        string value = string.Join('.', Enumerable.Range(0, short.MaxValue).Select(index => $"d{index}"));
        var constructor = typeof(DepartmentPath).GetConstructor(
            BindingFlags.Instance | BindingFlags.NonPublic, null, [typeof(string), typeof(short)], null)!;
        var beforeLimit = (DepartmentPath)constructor.Invoke([value, (short)(short.MaxValue - 1)]);

        var atLimit = beforeLimit.Append(DepartmentIdentifier.Create("last"));

        Assert.Equal(short.MaxValue, atLimit.Depth);
        Assert.Throws<InvalidOperationException>(() => atLimit.Append(DepartmentIdentifier.Create("overflow")));
    }

    [Theory]
    [InlineData("it")]
    [InlineData("marketing")]
    [InlineData("analytics")]
    public void Append_Should_Reject_Identifier_Already_In_Path(string identifier)
    {
        var path = DepartmentPath.CreateRoot(DepartmentIdentifier.Create("it"))
            .Append(DepartmentIdentifier.Create("marketing"))
            .Append(DepartmentIdentifier.Create("analytics"));

        Assert.Throws<ArgumentException>("identifier",
            () => path.Append(DepartmentIdentifier.Create(identifier)));
    }
}
