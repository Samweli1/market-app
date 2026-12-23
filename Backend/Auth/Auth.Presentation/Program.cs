using Auth.Application.Interfaces;
using Auth.Application.Services;
using Auth.Infrastructure;
using Auth.Infrastructure.Persistance;
using Auth.Presentation.Endpoints;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddInfrastructure(builder.Configuration);
builder.Services.AddScoped<AuthService>();

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddScoped<IAuthService, AuthService>();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

await RoleSeeder.SeedRoleAsync(app.Services);

app.MapAuthEndpoints();
await app.RunAsync();