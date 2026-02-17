using Contracts.Dtos.Auth;

public record ApiCallResult<T>(bool Ok, int StatusCode, T? Data = default, Dictionary<string, string[]>? ModelErrors = null);
public record ApiCallResult(bool Ok, int StatusCode, Dictionary<string, string[]>? ModelErrors = null);
public interface IAuthApiClient
{
    Task<LoginResponseDto?> LoginAsync(LoginRequestDto dto);
    Task<ApiCallResult<RegisterResponseDto>> RegisterAsync(RegisterRequestDto dto);
    Task<ForgotPasswordResponseDto?> ForgotAsync(ForgotPasswordRequestDto dto);
    Task<bool> ResetAsync(ResetPasswordRequestDto dto);
}
