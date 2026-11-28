using SoulOfSeoul.Application.Common.Errors;

namespace SoulOfSeoul.Application.Common.Results;

public class Result
{
    public bool Succeeded { get; }
    public IReadOnlyList<string> Errors { get; }
    public ErrorType? ErrorType { get; }
    public string? ErrorCode { get; }

    protected Result(bool succeeded, IEnumerable<string>? errors, ErrorType? errorType, string? errorCode)
    {
        Succeeded = succeeded;
        Errors = errors is null ? [] : [.. errors];
        ErrorType = errorType;
        ErrorCode = errorCode;
    }

    public static Result Success() => new(true, null, null, null);

    public static Result Failure(string error, ErrorType type, string? code = null) =>
        new(false, [error], type, code);

    public static Result Failure(IEnumerable<string> errors, ErrorType type, string? code = null) =>
        new(false, errors, type, code);
}
