using Microsoft.AspNetCore.Identity;

namespace Auth.Domain.Entities;

public class User : IdentityUser<Guid>
{
    public string FullName { get; private set; } = string.Empty;
    public DateTime CreatedAt { get; private set; }


    public User()
    {
        
    }


    public static User Create(string email, string fullName)
    {
        return new User
        {
            Id = Guid.NewGuid(),
            UserName = email,
            Email = email,
            FullName = fullName,
            CreatedAt = DateTime.UtcNow
        };
    }
}
