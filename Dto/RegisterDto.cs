using System.ComponentModel.DataAnnotations;

namespace v2.Dto
{
    public class RegisterDto
    {
        [Required]
     
        public string PasswordConfirmation { get; set; }

        [Required]
        [StringLength(100, MinimumLength = 6)]
        public string Username { get; set; }

        [Required]
        [StringLength(100, MinimumLength = 6)]
        public string Password { get; set; }
    }
}
