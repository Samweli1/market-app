namespace Auth.Application.DTO;

public record RegisterRequest(string FullName, string Password, string Email);