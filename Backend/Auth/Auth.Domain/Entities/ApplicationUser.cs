using Microsoft.AspNetCore.Identity;

namespace Auth.Domain.Entities;

public class ApplicationUser : IdentityUser<Guid>
{
    public string FullName { get; set; } = null!;
    public DateTimeOffset CreatedAt { get; set; } =  DateTimeOffset.UtcNow;
}
	