using BTJAlpha.Application.Interfaces.Identity;
using BTJAlpha.Application.Requests.Identity;
using Microsoft.AspNetCore.Mvc;

namespace BTJAlpha.Api.Controllers.Identity
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : BaseApiController<AuthController>
    {
        private readonly IAuthService _authService;
        public AuthController(IAuthService authService)
        {
            _authService = authService;
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginRequest request)
        {
            var response = await _authService.LoginAsync(request);
            return Ok(response);
        }

        [HttpPost("register")]
        public async Task<IActionResult> Register([FromBody] RegisterRequest request)
        {
            var response = await _authService.RegisterAsync(request);
            return Ok(response);

        }
    }
}
