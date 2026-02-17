namespace Contracts.Dtos.Auth;
public class ForgotPasswordResponseDto
{
    public bool Sent { get; set; }
    public string? DemoResetLink { get; set; }
    public string Message { get; set; } = "";
}
