using BTJAlpha.Domain.Entities.BaseEntity;
using Microsoft.AspNetCore.Identity;

namespace BTJAlpha.Domain.Entities.Identity
{
    public class Role : IdentityRole<Guid>, IAuditableEntity<Guid>
    {
        public string Description { get; set; }
        public string CreatedBy { get; set; }
        public DateTime CreatedOn { get; set; }
        public string? LastModifiedBy { get; set; }
        public DateTime? LastModifiedOn { get; set; }
        public virtual ICollection<UserRole> UserRoles { get; set; }
        public virtual ICollection<RolePermission> RolePermissions { get; set; }
    }
}
