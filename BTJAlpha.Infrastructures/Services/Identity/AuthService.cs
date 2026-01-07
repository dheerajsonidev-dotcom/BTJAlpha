using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Localization;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using BTJAlpha.Application.Configurations;
using BTJAlpha.Application.Interfaces.Identity;
using BTJAlpha.Application.Requests.Identity;
using BTJAlpha.Application.Responses.Identity;
using BTJAlpha.Domain.Entities.Identity;
using BTJAlpha.Shared.Constants.Common;
using BTJAlpha.Shared.Wrapper;
using static BTJAlpha.Shared.Constants.Common.ApplicationConstants;

namespace BTJAlpha.Infrastructure.Services.Identity
{
    public class AuthService : IAuthService
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly SignInManager<ApplicationUser> _signInManager;
        private readonly IStringLocalizer<AuthService> _localizer;
        private readonly AppConfiguration _appConfig;
        public AuthService(UserManager<ApplicationUser> userManager,
                           SignInManager<ApplicationUser> signInManager,
                           IStringLocalizer<AuthService> localizer,
                                   IOptions<AppConfiguration> appConfig)
        {
            _userManager = userManager;
            _signInManager = signInManager;
            _localizer = localizer;
            _appConfig=appConfig.Value;
        }

        public async Task<Result<AuthResponse>> RegisterAsync(RegisterRequest request)
        {
            var user = new ApplicationUser
            {
                Id = request.Id ?? Guid.NewGuid(),
                UserName = request.Email,
                Email = request.Email,
                FullName = request.FullName,
                PhoneNumber = request.PhoneNumber,
                IsActive = request.IsActive,
                EmailConfirmed = request.EmailConfirmed
            };

            var userWithSameEmail = await _userManager.Users.AnyAsync(x => request.Email != null && x.Email == request.Email && !x.IsDeleted);

            if (!userWithSameEmail)
            {
                var result = await _userManager.CreateAsync(user, request.Password);

                if (result.Succeeded)
                {
                    await _userManager.AddToRolesAsync(user, [RoleConstant.User]);
                    //await SendVerificationEmail(request.Email, password, request.Origin);

                    return await Result<AuthResponse>.SuccessAsync(new AuthResponse { Id = user.Id, UserName = user.UserName }, string.Format(_localizer["User {0} Registered."], user.UserName));
                }
                else
                {
                    return await Result<AuthResponse>.FailAsync(result.Errors.Select(a => _localizer[a.Description].ToString()).ToList());
                }
            }
            else
            {
                return await Result<AuthResponse>.FailAsync(string.Format(_localizer["Email {0} is already registered."], request.Email));
            }
        }

        public async Task<Result<LoginResponse>> LoginAsync(LoginRequest model)
        {
            var user = _userManager.Users.Where(w => w.UserName == model.UserName).FirstOrDefault();
            var retMsg = "";

            if (user == null)
            {
                retMsg = _localizer[MessageConstants.UsernameOrPasswordIncorrect];
            }
            else
            {
                var passwordValid = await _userManager.CheckPasswordAsync(user, model.Password);

                if (user.IsDeleted)
                    retMsg = _localizer[MessageConstants.AccountDeleted];
                else if (!user.IsActive)
                    retMsg = _localizer[MessageConstants.AccountDeactivated];
                else if (!passwordValid)
                {
                    await _userManager.AccessFailedAsync(user);
                    retMsg = _localizer[MessageConstants.UsernameOrPasswordIncorrect];
                }
                else if (await _userManager.GetLockoutEndDateAsync(user) >= DateTime.UtcNow)
                {
                    retMsg = _localizer[MessageConstants.AccountBlocked];
                }
            }

            if (!string.IsNullOrEmpty(retMsg))
            {
                return await Result<LoginResponse>.FailAsync(retMsg);
            }

            user.RefreshToken = GenerateRefreshToken();
            user.RefreshTokenExpiryTime = DateTime.UtcNow.AddDays(7);
            await _userManager.ResetAccessFailedCountAsync(user);
            await _userManager.UpdateAsync(user);

            var token = await GenerateJwtAsync(user);

            var response = new LoginResponse
            {
                Token = token,
                RefreshToken = user.RefreshToken,
                RefreshTokenExpiryTime = user.RefreshTokenExpiryTime,
                Id = user.Id.ToString(),
                UserImageURL = user.ProfilePictureDataUrl,
            };

            return await Result<LoginResponse>.SuccessAsync(response);
        }

        public async Task LogoutAsync() => await _signInManager.SignOutAsync();

        public Task<AuthResponse> RefreshTokenAsync(string token)
        {
            throw new NotImplementedException();
        }

        private async Task<string> GenerateJwtAsync(ApplicationUser user)
        {
            return GenerateEncryptedToken(GetSigningCredentials(), await GetClaimsAsync(user));
        }

        private async Task<IEnumerable<Claim>> GetClaimsAsync(ApplicationUser user)
        {
            var userClaims = await _userManager.GetClaimsAsync(user);
            var roles = await _userManager.GetRolesAsync(user);
            var rolePermissions = new List<Claim>();

            foreach (var role in roles)
            {
                rolePermissions.Add(new Claim(ClaimTypes.Role, role));
            }

            var claims = new List<Claim>
        {
            new(ClaimTypes.NameIdentifier, user.Id.ToString()),
            new(ClaimTypes.Email, user.Email ?? string.Empty),
            new(ClaimTypes.Name, user.FullName ?? string.Empty),
            new(ClaimTypes.MobilePhone, user.PhoneNumber ?? string.Empty),
        }
            .Union(userClaims)
            .Union(rolePermissions);

            return claims;
        }

        private static string GenerateRefreshToken()
        {
            var randomNumber = new byte[32];
            using var rng = RandomNumberGenerator.Create();
            rng.GetBytes(randomNumber);
            return Convert.ToBase64String(randomNumber);
        }

        private static string GenerateEncryptedToken(SigningCredentials signingCredentials, IEnumerable<Claim> claims)
        {
            var token = new JwtSecurityToken(
               claims: claims,
               expires: DateTime.UtcNow.AddDays(2),
               signingCredentials: signingCredentials);

            var tokenHandler = new JwtSecurityTokenHandler();
            var encryptedToken = tokenHandler.WriteToken(token);

            return encryptedToken;
        }

        //private ClaimsPrincipal GetPrincipalFromExpiredToken(string token)
        //{
        //    var tokenValidationParameters = new TokenValidationParameters
        //    {
        //        ValidateIssuerSigningKey = true,
        //        IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_appConfig.Secret)),
        //        ValidateIssuer = false,
        //        ValidateAudience = false,
        //        RoleClaimType = ClaimTypes.Role,
        //        ClockSkew = TimeSpan.Zero,
        //        ValidateLifetime = false
        //    };
        //    var tokenHandler = new JwtSecurityTokenHandler();
        //    var principal = tokenHandler.ValidateToken(token, tokenValidationParameters, out var securityToken);

        //    if (securityToken is not JwtSecurityToken jwtSecurityToken || !jwtSecurityToken.Header.Alg.Equals(SecurityAlgorithms.HmacSha256,
        //        StringComparison.InvariantCultureIgnoreCase))
        //    {
        //        throw new SecurityTokenException(_localizer[MessageConstants.InvalidToken]);
        //    }

        //    return principal;
        //}
        private SigningCredentials GetSigningCredentials()
        {
            var secret = Encoding.UTF8.GetBytes(_appConfig.Secret);
            return new SigningCredentials(new SymmetricSecurityKey(secret), SecurityAlgorithms.HmacSha256);
        }
    }

}
