using FunctionalFoundations.Domain.Features.Units;
using Shouldly;

namespace FunctionalFoundations.Domain.UnitTests.Features.Units;

public class UnitTests
{
    [Fact]
    public void DefaultValueEqualsUnitValue()
    {
        default(Unit).ShouldBe(Unit.Value);
    }
}
