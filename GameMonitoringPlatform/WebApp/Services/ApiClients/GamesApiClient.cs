using Contracts.Dtos.Common;
using Contracts.Dtos.Game;
using System.Net.Http.Json;

public class GamesApiClient : IGamesApiClient
{
    private readonly HttpClient _http;
    public GamesApiClient(HttpClient http) => _http = http;

    public Task<PagedResult<GameListItemDto>> GetAsync(string? q, int? gameTypeId, int? genreId, int page, int size, string? sort)
        => _http.GetFromJsonAsync<PagedResult<GameListItemDto>>(
            $"/api/games?q={Uri.EscapeDataString(q ?? "")}&gameTypeId={(gameTypeId?.ToString() ?? "")}&genreId={(genreId?.ToString() ?? "")}&page={page}&size={size}&sort={Uri.EscapeDataString(sort ?? "name")}")!;

    public Task<GameDetailsDto?> GetByIdAsync(int id)
    => _http.GetFromJsonAsync<GameDetailsDto>($"/api/games/{id}");

    public async Task<GameDetailsDto?> CreateAsync(GameCreateDto dto)
    {
        var resp = await _http.PostAsJsonAsync("/api/games", dto);
        if (!resp.IsSuccessStatusCode) return null;
        return await resp.Content.ReadFromJsonAsync<GameDetailsDto>();
    }

    public async Task<bool> UpdateAsync(int id, GameUpdateDto dto)
        => (await _http.PutAsJsonAsync($"/api/games/{id}", dto)).IsSuccessStatusCode;

    public async Task<bool> DeleteAsync(int id)
        => (await _http.DeleteAsync($"/api/games/{id}")).IsSuccessStatusCode;
}
