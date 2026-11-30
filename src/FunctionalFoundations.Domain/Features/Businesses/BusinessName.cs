using CSharpFunctionalExtensions;
using FunctionalFoundations.Domain.Features.Strings;

namespace FunctionalFoundations.Domain.Features.Businesses;

public sealed record BusinessName
{
    private const int MaxLength = 255;

    private BusinessName(string value)
    {
        Value = value;
    }

    public string Value { get; }

    public static Result<BusinessName> Create(string? value)
    {
        return NonEmptyString.Create(value)
            .Ensure(name => name.Value.Length <= MaxLength,
                $"Business names must be at most {MaxLength} characters long.")
            .Map(name => new BusinessName(name.Value));
    }
}
