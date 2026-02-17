namespace Contracts.Dtos.Auth;

public class LoginResponseDto
{
    public int GamerId { get; set; }
    public string Username { get; set; } = "";
    public string Role { get; set; } = "";
    public string FullName { get; set; } = "";
    public string Email { get; set; } = "";
}
