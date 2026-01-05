using BTJAlpha.Domain.Entities.BaseEntity;
using Microsoft.AspNetCore.Identity;

namespace BTJAlpha.Domain.Entities.Identity
{
    public class ApplicationUser : IdentityUser<Guid>, IEntity<Guid>
    {
        public string FullName { get; set; }
        public string? ProfilePictureDataUrl { get; set; }
        public string? TimeZone { get; set; }
        public string? Description { get; set; }
        public bool IsDeleted { get; set; }
        public bool IsActive { get; set; }
        public string? RefreshToken { get; set; }
        public DateTime RefreshTokenExpiryTime { get; set; }

        public ICollection<UserRole> UserRoles { get; set; }    

    }
}
