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

    public static Result<BusinessName> Create(NonEmptyString value)
    {
        if (value is null)
        {
            return Result.Failure<BusinessName>("A value is required.");
        }

        return value.Value.Length > MaxLength
            ? Result.Failure<BusinessName>($"Business names must be at most {MaxLength} characters long.")
            : Result.Success(new BusinessName(value.Value));
    }
}
