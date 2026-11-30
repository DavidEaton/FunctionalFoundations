using FunctionalFoundations.Domain.Features.Strings;
using Shouldly;

namespace FunctionalFoundations.Domain.UnitTests.Features.Strings;

public class NonEmptyStringTests
{
    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData("\t\n")]
    public void CreateRejectsBlankInput(string? input)
    {
        NonEmptyString.Create(input!).IsFailure.ShouldBeTrue();
    }

    [Theory]
    [InlineData("A")]
    [InlineData("North Star")]
    [InlineData(" North Star ")]
    public void CreatePreservesValidInput(string input)
    {
        var result = NonEmptyString.Create(input);

        result.IsSuccess.ShouldBeTrue();
        result.Value.Value.ShouldBe(input);
    }

    [Fact]
    public void EqualityUsesTheStoredValue()
    {
        var first = NonEmptyString.Create("North Star").Value;
        var same = NonEmptyString.Create("North Star").Value;
        var different = NonEmptyString.Create("South Star").Value;

        first.ShouldBe(same);
        first.GetHashCode().ShouldBe(same.GetHashCode());
        first.ShouldNotBe(different);
    }

    [Fact]
    public void ConstructionIsPrivateAndValueIsGetOnly()
    {
        var type = typeof(NonEmptyString);

        type.GetConstructors().ShouldBeEmpty();
        type.GetProperty(nameof(NonEmptyString.Value))!.CanWrite.ShouldBeFalse();
    }
}
