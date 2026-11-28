using System.Diagnostics.CodeAnalysis;
using SoulOfSeoul.Application.Common.Errors;

namespace SoulOfSeoul.Application.Common.Results;

public sealed class Result<T> : Result
{
    public T? Value { get; }

    [MemberNotNullWhen(true, nameof(Value))]
    public new bool Succeeded => base.Succeeded;

    private Result(bool succeeded, T? value, IEnumerable<string>? errors, ErrorType? errorType, string? errorCode)
        : base(succeeded, errors, errorType, errorCode)
    {
        Value = value;
    }

    public static Result<T> Success(T value) => new(true, value, null, null, null);

    public static new Result<T> Failure(string error, ErrorType type, string? code = null) =>
        new(false, default, [error], type, code);

    public static new Result<T> Failure(IEnumerable<string> errors, ErrorType type, string? code = null) =>
        new(false, default, errors, type, code);
}
