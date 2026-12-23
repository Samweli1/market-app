using Auth.Domain.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.DependencyInjection;

namespace Auth.Infrastructure.Persistance;

public static class RoleSeeder
{
    public static async Task SeedRoleAsync(IServiceProvider serviceProvider)
    {
        using var scope = serviceProvider.CreateScope();
        var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<Role>>();

        var roles = new[]
        {
            (Role.Customer, "Standard marketplace customer"),
            (Role.Admin, "System administrator")
        };
        
        foreach (var (name, description) in roles)
        {
            if (!await roleManager.RoleExistsAsync(name))
            {
                await roleManager.CreateAsync(new Role { Id = Guid.CreateVersion7(), Name = name, Description = description });
            }
        }
    }
}