using Microsoft.AspNetCore.Identity;

namespace Auth.Domain.Entities;

public class Role : IdentityRole<Guid>
{
    public const string Customer = "Customer";
    public const string Admin = "Admin";
    
    public string? Description { get; set; }
    
}