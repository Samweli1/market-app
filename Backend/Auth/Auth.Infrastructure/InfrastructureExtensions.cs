using Auth.Domain.Entities;
using Auth.Infrastructure.Options;
using Auth.Infrastructure.Persistence;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;

namespace Auth.Infrastructure;

public static class InfrastructureExtensions
{
    public static IServiceCollection AddInfrastructure(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        services.AddOptions<DbOptions>()
        .Bind(configuration.GetSection(DbOptions.SectionName))
        .ValidateDataAnnotations()
        .ValidateOnStart();

        services.AddDbContext<AuthDbContext>((sp, options) =>
    {
        var dbOptions = sp.GetRequiredService<IOptions<DbOptions>>().Value;
        options.UseNpgsql(dbOptions.AuthDb);
    });

        services.AddIdentityCore<ApplicationUser>(options =>
            {
                options.User.RequireUniqueEmail = true;
                options.Password.RequiredLength = 6;
                options.Password.RequireDigit = true;
                options.Password.RequireNonAlphanumeric = false;
                options.Password.RequireUppercase = false;
            })
            .AddRoles<Role>()
            .AddEntityFrameworkStores<AuthDbContext>()
            .AddDefaultTokenProviders();
        
        return services;
    }
}