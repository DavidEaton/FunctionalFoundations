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
    [InlineData("A", "A")]
    [InlineData("North Star", "North Star")]
    [InlineData(" North Star ", "North Star")]
    [InlineData("\tNorth  STAR\u00a0", "North  STAR")]
    public void CreateStoresTheNormalizedName(string input, string expected)
    {
        var name = NonEmptyString.Create(input).Value;
        var result = BusinessName.Create(name);

        result.IsSuccess.ShouldBeTrue();
        result.Value.Value.ShouldBe(expected);
    }

    [Fact]
    public void CreateAccepts255CharactersAfterTrimming()
    {
        var input = new string('a', 255);

        var name = NonEmptyString.Create($" {input} ").Value;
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

    [Theory]
    [InlineData("North Star")]
    [InlineData(" North Star ")]
    [InlineData("\tNorth Star\n")]
    public void EqualityAndHashCodeUseTheNormalizedName(string equivalent)
    {
        var north = NonEmptyString.Create("North Star").Value;
        var equivalentName = NonEmptyString.Create(equivalent).Value;

        var first = BusinessName.Create(north).Value;
        var same = BusinessName.Create(equivalentName).Value;

        first.ShouldBe(same);
        first.GetHashCode().ShouldBe(same.GetHashCode());
    }

    [Theory]
    [InlineData("North star")]
    [InlineData("North  Star")]
    [InlineData("South Star")]
    public void DistinctNormalizedNamesAreUnequal(string other)
    {
        var first = BusinessName.Create(NonEmptyString.Create("North Star").Value).Value;
        var different = BusinessName.Create(NonEmptyString.Create(other).Value).Value;

        first.ShouldNotBe(different);
    }

    [Fact]
    public void ConstructionIsPrivateAndValueIsGetOnly()
    {
        var type = typeof(BusinessName);

        type.IsSealed.ShouldBeTrue();
        type.GetConstructors().ShouldBeEmpty();
        type.GetProperty(nameof(BusinessName.Value))!.CanWrite.ShouldBeFalse();
    }
}
