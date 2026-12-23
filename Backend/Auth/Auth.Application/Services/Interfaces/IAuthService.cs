using Auth.Application.Common;
using Auth.Application.Services;

namespace Auth.Application.Interfaces;

public interface IAuthService
{
    Task<Result> RegisterAsync(RegisterRequest request);
}