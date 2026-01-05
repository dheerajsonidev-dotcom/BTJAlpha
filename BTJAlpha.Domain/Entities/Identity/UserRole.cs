using Microsoft.AspNetCore.Identity;

namespace Zenvy.Domain.Entities.Identity
{
    public class UserRole : IdentityUserRole<Guid>
    {
        public virtual ApplicationUser User { get; set; }
        public virtual Role Role { get; set; }
    }
}
