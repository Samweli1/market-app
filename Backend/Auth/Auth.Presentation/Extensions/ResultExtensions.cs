using Auth.Application.Common;

namespace Auth.Presentation.Extensions;

public static class ResultExtensions
{
    public static IResult ToHttpResult(this Result result, int successStatusCode = StatusCodes.Status200OK)
    {
        if (result.IsSuccess) {
            return successStatusCode switch
            {
                StatusCodes.Status201Created => Results.Created(),
                StatusCodes.Status204NoContent => Results.NoContent(),
                _ => Results.Ok()
            };  
            
        }

        var response = new { errors = result.Errors };

        return result.ErrorType switch
        {
           ErrorType.Validation => Results.BadRequest(response),
           ErrorType.Unauthorized => Results.Json(response, statusCode: StatusCodes.Status401Unauthorized),
           ErrorType.Forbidden => Results.Json(response, statusCode: StatusCodes.Status403Forbidden),
           ErrorType.NotFound => Results.NotFound(response),
           ErrorType.Conflict => Results.Conflict(response),
           _ => Results.Json(response, statusCode: StatusCodes.Status500InternalServerError)
        };
    }  
}
