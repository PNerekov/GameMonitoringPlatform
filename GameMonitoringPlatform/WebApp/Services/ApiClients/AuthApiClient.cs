using System.Net.Http.Json;
using Contracts.Dtos.Auth;
using Microsoft.AspNetCore.Mvc;

public class AuthApiClient : IAuthApiClient
{
    private readonly HttpClient _http;
    public AuthApiClient(HttpClient http) => _http = http;

    public async Task<LoginResponseDto?> LoginAsync(LoginRequestDto dto)
    {
        var resp = await _http.PostAsJsonAsync("/api/auth/login", dto);
        if (!resp.IsSuccessStatusCode) return null;
        return await resp.Content.ReadFromJsonAsync<LoginResponseDto>();
    }
    public async Task<ApiCallResult<RegisterResponseDto>> RegisterAsync(RegisterRequestDto dto)
    {
        var resp = await _http.PostAsJsonAsync("/api/auth/register", dto);

        if (resp.IsSuccessStatusCode)
        {
            var payload = await resp.Content.ReadFromJsonAsync<RegisterResponseDto>();
            return new(true, (int)resp.StatusCode, payload);
        }

        Dictionary<string, string[]>? errors = null;

        try
        {
            var vpd = await resp.Content.ReadFromJsonAsync<ValidationProblemDetails>();
            errors = vpd?.Errors?.ToDictionary(k => k.Key, v => v.Value);
        }
        catch { }

        return new(false, (int)resp.StatusCode, null, errors);
    }

    public async Task<ForgotPasswordResponseDto?> ForgotAsync(ForgotPasswordRequestDto dto)
    {
        var resp = await _http.PostAsJsonAsync("api/auth/forgot", dto);
        resp.EnsureSuccessStatusCode();
        return await resp.Content.ReadFromJsonAsync<ForgotPasswordResponseDto>();
    }

    public async Task<bool> ResetAsync(ResetPasswordRequestDto dto)
    {
        var r = await _http.PostAsJsonAsync("/api/auth/reset", dto);
        return r.IsSuccessStatusCode;
    }
}
