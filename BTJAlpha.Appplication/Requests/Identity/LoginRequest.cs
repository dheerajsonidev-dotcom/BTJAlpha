using System.ComponentModel.DataAnnotations;

namespace BTJAlpha.Application.Requests.Identity
{
    public class LoginRequest
    {
        [Required]
        public string UserName { get; set; }

        [Required]
        public string Password { get; set; }
    }
}
