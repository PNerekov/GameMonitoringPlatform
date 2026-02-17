using System.ComponentModel.DataAnnotations;

namespace WebApp.Models
{
    public class RegisterVm
    {
        [Required, StringLength(50, MinimumLength = 3)]
        public string Username { get; set; } = "";

        [Required, EmailAddress, StringLength(256)]
        public string Email { get; set; } = "";

        [Required, StringLength(100, MinimumLength = 6)]
        [DataType(DataType.Password)]
        public string Password { get; set; } = "";

        [Required, DataType(DataType.Password)]
        [Display(Name = "Repeat password")]
        [Compare("Password", ErrorMessage = "Passwords do not match.")]
        public string RepeatPassword { get; set; } = "";

        [Required, StringLength(100)]
        [Display(Name = "First name")]
        public string FirstName { get; set; } = "";

        [Required, StringLength(100)]
        [Display(Name = "Last name")]
        public string LastName { get; set; } = "";

        [Phone, StringLength(50)]
        public string? Phone { get; set; }
    }
}
