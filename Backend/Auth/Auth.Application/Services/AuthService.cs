using Auth.Application.Common;
using Auth.Application.DTO;
using Auth.Domain.Entities;
using Microsoft.AspNetCore.Identity;

namespace Auth.Application.Services;


public class AuthService(UserManager<User> userManager)
{
    public async Task<Result> RegisterAsync(RegisterRequest request, CancellationToken ct =  default)
    {
        var existingUser = await userManager.FindByEmailAsync(request.Email);
        if (existingUser is not null)
            return Result.Failure(["User with this email address already exists"]);

        var user = User.Create(request.Email, request.FullName);

        var createResult = await userManager.CreateAsync(user, request.Password);
        if (!createResult.Succeeded)
        {
            IReadOnlyList<string> errors = createResult.Errors
                .Select(e => e.Description)
                .ToList();
            
            return Result.Failure(errors);
        }

        return Result.Success();
    }
    
}