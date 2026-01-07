using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BTJAlpha.Application.Requests.Identity
{
    public class RegisterRequest
    {
        public Guid? Id { get; set; }
        [Required] public string FullName { get; set; }

        [EmailAddress]
        public string? Email { get; set; }
        public virtual bool EmailConfirmed { get; set; } = false;
        public bool IsActive { get; set; } = false;
        public string Password { get; set; }
        public string PhoneNumber { get; set; }

    }
}
