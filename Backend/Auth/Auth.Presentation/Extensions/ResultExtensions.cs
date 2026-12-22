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
        return Results.BadRequest(new { errors = result.Errors});
    }  
}
