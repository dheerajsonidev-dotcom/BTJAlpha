using Zenvy.Application.Requests.Identity;
using Zenvy.Application.Responses.Identity;
using Zenvy.Shared.Wrapper;

namespace Zenvy.Application.Interfaces.Identity
{
    public interface IAuthService
    {
        Task<Result<AuthResponse>> RegisterAsync(RegisterRequest request);
        Task<Result<LoginResponse>> LoginAsync(LoginRequest request);
        Task LogoutAsync();
        Task<AuthResponse> RefreshTokenAsync(string token);
    }
}
