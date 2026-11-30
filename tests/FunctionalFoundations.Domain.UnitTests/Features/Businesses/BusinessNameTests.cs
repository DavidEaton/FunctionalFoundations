using FunctionalFoundations.Domain.Features.Businesses;
using FunctionalFoundations.Domain.Features.Strings;
using Shouldly;

namespace FunctionalFoundations.Domain.UnitTests.Features.Businesses;

public class BusinessNameTests
{
    [Fact]
    public void CreateRejectsNullAtRuntime()
    {
        BusinessName.Create(null!).IsFailure.ShouldBeTrue();
    }

    [Theory]
    [InlineData("A")]
    [InlineData("North Star")]
    [InlineData(" North Star ")]
    public void CreatePreservesValidInput(string input)
    {
        var name = NonEmptyString.Create(input).Value;
        var result = BusinessName.Create(name);

        result.IsSuccess.ShouldBeTrue();
        result.Value.Value.ShouldBe(input);
    }

    [Fact]
    public void CreateAccepts255Characters()
    {
        var input = new string('a', 255);

        var name = NonEmptyString.Create(input).Value;
        var result = BusinessName.Create(name);

        result.IsSuccess.ShouldBeTrue();
        result.Value.Value.ShouldBe(input);
    }

    [Fact]
    public void CreateRejects256Characters()
    {
        var name = NonEmptyString.Create(new string('a', 256)).Value;

        BusinessName.Create(name).IsFailure.ShouldBeTrue();
    }

    [Fact]
    public void EqualityUsesTheStoredValue()
    {
        var north = NonEmptyString.Create("North Star").Value;
        var south = NonEmptyString.Create("South Star").Value;

        var first = BusinessName.Create(north).Value;
        var same = BusinessName.Create(north).Value;
        var different = BusinessName.Create(south).Value;

        first.ShouldBe(same);
        first.GetHashCode().ShouldBe(same.GetHashCode());
        first.ShouldNotBe(different);
    }

    [Fact]
    public void ConstructionIsPrivateAndValueIsGetOnly()
    {
        var type = typeof(BusinessName);

        type.GetConstructors().ShouldBeEmpty();
        type.GetProperty(nameof(BusinessName.Value))!.CanWrite.ShouldBeFalse();
    }
}
