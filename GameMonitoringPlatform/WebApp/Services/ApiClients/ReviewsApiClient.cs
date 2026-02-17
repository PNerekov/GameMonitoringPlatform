using Contracts.Dtos.Review;

public class ReviewsApiClient : IReviewsApiClient
{
    private readonly HttpClient _http;
    private readonly string _adminKey;
    public ReviewsApiClient(HttpClient http, IConfiguration cfg)
    {
        _http = http;
        _adminKey = cfg["WebApi:AdminKey"] ?? "";
    }

    public async Task<List<ReviewListItemDto>> GetForGameAsync(int gameId, int n = 25, int? me = null, bool all = false)
    {
        var url = $"/api/reviews/by-game/{gameId}?n={n}";
        if (me.HasValue) url += $"&me={me.Value}";
        if (all) url += $"&all=true";
        return await _http.GetFromJsonAsync<List<ReviewListItemDto>>(url) ?? new List<ReviewListItemDto>();
    }

    public async Task<ReviewListItemDto?> GetByIdAsync(int id, bool privileged = false)
    {
        using var req = new HttpRequestMessage(HttpMethod.Get, $"/api/reviews/{id}");
        if (privileged && !string.IsNullOrEmpty(_adminKey))
            req.Headers.TryAddWithoutValidation("X-Admin-Key", _adminKey);
        var res = await _http.SendAsync(req);
        if (!res.IsSuccessStatusCode) return null;
        return await res.Content.ReadFromJsonAsync<ReviewListItemDto>();
    }

    public async Task<ReviewListItemDto?> CreateAsync(ReviewCreateDto dto)
    {
        var res = await _http.PostAsJsonAsync("/api/reviews", dto);
        if (!res.IsSuccessStatusCode) return null;
        return await res.Content.ReadFromJsonAsync<ReviewListItemDto>();
    }
    public async Task<bool> ApproveAsync(int id)
    {
        using var req = new HttpRequestMessage(HttpMethod.Put, $"/api/reviews/{id}/approve");
        if (!string.IsNullOrEmpty(_adminKey))
            req.Headers.TryAddWithoutValidation("X-Admin-Key", _adminKey);
        var res = await _http.SendAsync(req);
        return res.IsSuccessStatusCode;
    }

    public async Task<bool> UpdateAsync(int id, ReviewUpdateDto dto)
    {
        using var req = new HttpRequestMessage(HttpMethod.Put, $"/api/reviews/{id}");
        if (!string.IsNullOrEmpty(_adminKey))
            req.Headers.TryAddWithoutValidation("X-Admin-Key", _adminKey);
        req.Content = JsonContent.Create(dto);
        var res = await _http.SendAsync(req);
        return res.IsSuccessStatusCode;
    }


    public async Task<bool> DeleteAsync(int id)
    {
        using var req = new HttpRequestMessage(HttpMethod.Delete, $"/api/reviews/{id}");
        if (!string.IsNullOrEmpty(_adminKey))
            req.Headers.TryAddWithoutValidation("X-Admin-Key", _adminKey);
        var res = await _http.SendAsync(req);
        return res.IsSuccessStatusCode;
    }

    public async Task<bool> UnapproveAsync(int id)
    {
        using var req = new HttpRequestMessage(HttpMethod.Put, $"/api/reviews/{id}/unapprove");
        if (!string.IsNullOrEmpty(_adminKey))
            req.Headers.TryAddWithoutValidation("X-Admin-Key", _adminKey);
        var res = await _http.SendAsync(req);
        return res.IsSuccessStatusCode;
    }
}
