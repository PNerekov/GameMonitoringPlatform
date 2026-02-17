using Contracts.Dtos.Admin;
using Contracts.Dtos.Common;
using Contracts.Dtos.User;

namespace WebApp.Services.ApiClients
{
    public class UsersApiClient : IUsersApiClient
    {
        private readonly HttpClient _http;
        private readonly string _adminKey;
        public UsersApiClient(HttpClient http, IConfiguration cfg)
        {
            _http = http;
            _adminKey = cfg["WebApi:AdminKey"] ?? cfg["AdminKey"] ?? "";
        }

        public async Task<UserProfileDto?> GetMeAsync(int userId)
        {
            using var req = new HttpRequestMessage(HttpMethod.Get, "/api/users/me");
            req.Headers.TryAddWithoutValidation("X-User-Id", userId.ToString());
            var res = await _http.SendAsync(req);
            if (!res.IsSuccessStatusCode) return null;
            return await res.Content.ReadFromJsonAsync<UserProfileDto>();
        }


        public async Task<bool> UpdateMeAsync(int userId, UserProfileUpdateDto dto)
        {
            using var req = new HttpRequestMessage(HttpMethod.Put, "/api/users/me");
            req.Headers.TryAddWithoutValidation("X-User-Id", userId.ToString());
            req.Content = JsonContent.Create(dto);
            var res = await _http.SendAsync(req);
            return res.IsSuccessStatusCode;
        }

        // ----- admin list -----
        public async Task<PagedResult<AdminUserListItemDto>?> GetUsersAsync(string? q, int page, int size)
        {
            using var req = new HttpRequestMessage(HttpMethod.Get, $"/api/users?q={Uri.EscapeDataString(q ?? "")}&page={page}&size={size}");
            if (!string.IsNullOrEmpty(_adminKey))
                req.Headers.TryAddWithoutValidation("X-Admin-Key", _adminKey);

            var res = await _http.SendAsync(req);
            if (!res.IsSuccessStatusCode) return null;
            return await res.Content.ReadFromJsonAsync<PagedResult<AdminUserListItemDto>>();
        }

        public async Task<List<AdminUserReviewItemDto>> GetUserReviewsAsync(int userId, int n = 50)
        {
            using var req = new HttpRequestMessage(HttpMethod.Get, $"/api/users/{userId}/reviews?n={n}");
            if (!string.IsNullOrEmpty(_adminKey))
                req.Headers.TryAddWithoutValidation("X-Admin-Key", _adminKey);

            var res = await _http.SendAsync(req);
            if (!res.IsSuccessStatusCode) return new();
            return await res.Content.ReadFromJsonAsync<List<AdminUserReviewItemDto>>() ?? new();
        }
        
        public async Task<bool> ChangePasswordAsync(int userId, ChangePasswordDto dto)
        {
            using var req = new HttpRequestMessage(HttpMethod.Put, $"/api/users/{userId}/password")
            { Content = JsonContent.Create(dto) };
            req.Headers.TryAddWithoutValidation("X-User-Id", userId.ToString());
            var res = await _http.SendAsync(req);
            return res.IsSuccessStatusCode;
        }
    }
}
