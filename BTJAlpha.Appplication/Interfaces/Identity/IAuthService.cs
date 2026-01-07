using BTJAlpha.Application.Requests.Identity;
using BTJAlpha.Application.Responses.Identity;
using BTJAlpha.Shared.Wrapper;

namespace BTJAlpha.Application.Interfaces.Identity
{
    public interface IAuthService
    {
        Task<Result<AuthResponse>> RegisterAsync(RegisterRequest request);
        Task<Result<LoginResponse>> LoginAsync(LoginRequest request);
        Task LogoutAsync();
        Task<AuthResponse> RefreshTokenAsync(string token);
    }
}
