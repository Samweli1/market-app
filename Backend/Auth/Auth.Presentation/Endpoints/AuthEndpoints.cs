using Auth.Application.Interfaces;
using Auth.Application.Services;
using Auth.Presentation.Extensions;
using Microsoft.AspNetCore.Mvc;

namespace Auth.Presentation.Endpoints;


public static class AuthEndpoints
{
    public static void MapAuthEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/auth").WithTags("Auth");

        group.MapPost("/register", async ([FromBody] RegisterRequest request, [FromServices] IAuthService authService) =>
        {
            var result = await authService.RegisterAsync(request);
            return result.ToHttpResult(StatusCodes.Status201Created);
        });
    }
}
