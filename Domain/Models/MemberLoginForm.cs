using System.ComponentModel.DataAnnotations;

namespace Domain.Models
{
    public class MemberLoginForm
    {
        [Required]
        [DataType(DataType.EmailAddress)]
        [Display(Name = "Email", Prompt = "Enter email address")]
        public string Email { get; set; } = string.Empty;

        [Required]
        [DataType(DataType.Password)]
        [Display(Name = "Password", Prompt = "Enter password")]
        public string Password { get; set; } = string.Empty;

        public bool IsPersistent { get; set; } = true;

    }
}
