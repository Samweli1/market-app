namespace Auth.Application.Common;

public record Result(bool IsSuccess, IReadOnlyList<string> Errors, ErrorType ErrorType = ErrorType.None)
{
    public static Result Success() =>
        new Result(true, Array.Empty<string>(), ErrorType.None);

    public static Result Failure(IReadOnlyList<string> errors, ErrorType errorType = ErrorType.Validation) =>
        new Result(false, errors, errorType);

    public static Result Validation(IReadOnlyList<string> errors) =>
        new Result(false, errors, ErrorType.Validation);

    public static Result Unauthorized(IReadOnlyList<string> errors) =>
        new Result(false, errors, ErrorType.Unauthorized);

    public static Result Forbidden(IReadOnlyList<string> errors) =>
        new Result(false, errors, ErrorType.Forbidden);

    public static Result NotFound(IReadOnlyList<string> errors) =>
        new Result(false, errors, ErrorType.NotFound);

    public static Result Conflict(IReadOnlyList<string> errors) =>
        new Result(false, errors, ErrorType.Conflict);
}