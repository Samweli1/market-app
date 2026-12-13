namespace Auth.Application.Common;

public record Result(bool IsSuccess, IReadOnlyList<string> Errors)
{
    public static Result Success() => new(true, []);
    public static Result Failure(IReadOnlyList<string> errors) => new(false, errors);
    
}