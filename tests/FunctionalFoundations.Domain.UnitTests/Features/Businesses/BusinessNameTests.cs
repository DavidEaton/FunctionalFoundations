using FunctionalFoundations.Domain.Features.Businesses;
using Shouldly;

namespace FunctionalFoundations.Domain.UnitTests.Features.Businesses;

public class BusinessNameTests
{
    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData("\t\n")]
    public void CreateRejectsBlankInput(string? input)
    {
        BusinessName.Create(input).IsFailure.ShouldBeTrue();
    }

    [Theory]
    [InlineData("A")]
    [InlineData("North Star")]
    [InlineData(" North Star ")]
    public void CreatePreservesValidInput(string input)
    {
        var result = BusinessName.Create(input);

        result.IsSuccess.ShouldBeTrue();
        result.Value.Value.ShouldBe(input);
    }

    [Fact]
    public void CreateAccepts255Characters()
    {
        var input = new string('a', 255);

        var result = BusinessName.Create(input);

        result.IsSuccess.ShouldBeTrue();
        result.Value.Value.ShouldBe(input);
    }

    [Fact]
    public void CreateRejects256Characters()
    {
        BusinessName.Create(new string('a', 256)).IsFailure.ShouldBeTrue();
    }

    [Fact]
    public void EqualityUsesTheStoredValue()
    {
        var first = BusinessName.Create("North Star").Value;
        var same = BusinessName.Create("North Star").Value;
        var different = BusinessName.Create("South Star").Value;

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
