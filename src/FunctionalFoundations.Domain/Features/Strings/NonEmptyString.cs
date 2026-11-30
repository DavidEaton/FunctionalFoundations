using CSharpFunctionalExtensions;

namespace FunctionalFoundations.Domain.Features.Strings;

public sealed record NonEmptyString
{
    private NonEmptyString(string value)
    {
        Value = value;
    }

    public string Value { get; }

    public static Result<NonEmptyString> Create(string? value)
    {
        return string.IsNullOrWhiteSpace(value)
            ? Result.Failure<NonEmptyString>("A value is required.")
            : Result.Success(new NonEmptyString(value));
    }
}
