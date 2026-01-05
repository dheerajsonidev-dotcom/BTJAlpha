using Microsoft.AspNetCore.Identity;

namespace Zenvy.Domain.Entities.Identity;

public class RolePermission : IdentityRoleClaim<Guid>
{
    public virtual Role Role { get; set; }

}