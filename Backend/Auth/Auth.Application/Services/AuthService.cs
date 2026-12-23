using Auth.Application.Common;
using Auth.Application.Interfaces;
using Auth.Domain.Entities;
using Auth.Domain.Enums;
using Microsoft.AspNetCore.Identity;

namespace Auth.Application.Services;

public record RegisterRequest(string FullName, string Password, string Email);

public class AuthService(UserManager<ApplicationUser> userManager) : IAuthService
{
    public async Task<Result> RegisterAsync(RegisterRequest request)
    {   
        var existingUser = await userManager.FindByEmailAsync(request.Email);
        if (existingUser is not null)
        {
            return Result.Conflict(new[] { "User with this email address already exists"});
        }

        var user = new ApplicationUser
        {
            Id = Guid.CreateVersion7(),
            UserName = request.Email,
            Email = request.Email,
            FullName = request.FullName,
            CreatedAt = DateTimeOffset.UtcNow
        };

        var createResult = await userManager.CreateAsync(user, request.Password);
        if (!createResult.Succeeded)
        {
            var errors = createResult.Errors
                .Select(e => e.Description)
                .ToList();
            
            return Result.Failure(errors);
        }

        var roleResult = await userManager.AddToRoleAsync(user, nameof(UserRole.Customer));
        if (!roleResult.Succeeded)
        {
            var errors = roleResult.Errors
                .Select(e => e.Description)
                .ToList();

            return Result.Failure(errors);
        }
        
        return Result.Success();
    }
}