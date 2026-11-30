namespace FunctionalFoundations.Domain.Features.Units;

/// <summary>Represents the single possible outcome of an operation with no return value.</summary>
public readonly record struct Unit
{
    public static Unit Value => default;
}
