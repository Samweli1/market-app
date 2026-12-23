using Microsoft.AspNetCore.Identity;

namespace Auth.Domain.Entities;

public class Role : IdentityRole<Guid>
{
    public string? Description { get; set; }
}