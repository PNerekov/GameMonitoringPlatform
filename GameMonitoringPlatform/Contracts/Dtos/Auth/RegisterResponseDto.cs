using System.ComponentModel.DataAnnotations;

namespace Contracts.Dtos.Auth;
public class RegisterResponseDto
{
    public int GamerId { get; set; }
    public string Username { get; set; } = "";
    public string Role { get; set; } = "User";
}
