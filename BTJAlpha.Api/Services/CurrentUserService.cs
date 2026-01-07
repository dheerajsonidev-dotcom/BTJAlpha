using BTJAlpha.Application.Interfaces;
using System.Security.Claims;

namespace BTJAlpha.Api.Services;

public class CurrentUserService : ICurrentUserService
{
    public CurrentUserService(IHttpContextAccessor httpContextAccessor)
    {
        var claimsPrinicipal = httpContextAccessor.HttpContext?.User;
        Claims = claimsPrinicipal?.Claims.AsEnumerable().Select(item => new KeyValuePair<string, string>(item.Type, item.Value)).ToList();
        UserId = claimsPrinicipal?.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        UserRoles = claimsPrinicipal?.FindAll(ClaimTypes.Role)?.Select(x => x.Value)?.ToList();
        OriginUrl = httpContextAccessor.HttpContext?.Request.Headers["origin"];
        Color = "Blue";
    }

    public string Color { get; set; }
    public string UserId { get; }
    public List<KeyValuePair<string, string>> Claims { get; set; }
    public List<string> UserRoles { get; }
    public string OriginUrl { get; set; }
}
