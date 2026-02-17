using System.ComponentModel.DataAnnotations;

namespace Contracts.Dtos.User;

public class UserProfileUpdateDto
{
    [Required, EmailAddress, StringLength(256)]
    public string Email { get; set; } = "";

    [StringLength(100)]
    public string? FirstName { get; set; }

    [StringLength(100)]
    public string? LastName { get; set; }

    [StringLength(50)]
    public string? Phone { get; set; }
}