using System.Net;
using Auth.Application.DTO;
using Auth.Application.Services;
using Microsoft.AspNetCore.Mvc;

namespace Auth.Presentation.Endpoints;


public static class AuthEndpoints
{
    public static void MapAuthEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/auth").WithTags("Auth");

        group.MapPost("/register", async (
            [FromBody] RegisterRequest request,
            [FromServices] AuthService authService,
            CancellationToken ct) =>
        {
            var result = await authService.RegisterAsync(request, ct);
            if (!result.IsSuccess)
            {
                return Results.BadRequest(new { errors = result.Errors });
            }

            return Results.Created();
        });
    }
}
