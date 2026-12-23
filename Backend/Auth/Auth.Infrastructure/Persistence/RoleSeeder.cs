using Auth.Domain.Entities;
using Auth.Domain.Enums;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.DependencyInjection;

namespace Auth.Infrastructure.Persistence;

public static class RoleSeeder
{
    public static async Task SeedRoleAsync(IServiceProvider serviceProvider)
    {
        using var scope = serviceProvider.CreateScope();
        var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<Role>>();

        var roles = new (UserRole Role, string Description)[]
        {
            (UserRole.Customer, "Standard marketplace customer"),
            (UserRole.Admin, "System administrator")
        };
        
        foreach (var (role, description) in roles)
        {
            var roleName = role.ToString();
            
            if (!await roleManager.RoleExistsAsync(roleName))
            {
                await roleManager.CreateAsync(new Role { Id = Guid.CreateVersion7(), Name = roleName, Description = description });
            }
        }
    }
}