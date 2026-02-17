using System.Net.Http.Json;
using Contracts.Dtos.GameType;

public class GameTypesApiClient : IGameTypesApiClient
{
    private readonly HttpClient _http;
    public GameTypesApiClient(HttpClient http) => _http = http;

    public Task<IEnumerable<GameTypeDto>> GetAsync()
        => _http.GetFromJsonAsync<IEnumerable<GameTypeDto>>("/api/gametypes")!;
    public async Task<GameTypeDto?> CreateAsync(GameTypeCreateDto dto)
    {
        var resp = await _http.PostAsJsonAsync("/api/gametypes", dto);
        if (!resp.IsSuccessStatusCode) return null;
        return await resp.Content.ReadFromJsonAsync<GameTypeDto>();
    }
    public Task<HttpResponseMessage> CreateRawAsync(GameTypeCreateDto dto)
    => _http.PostAsJsonAsync("/api/gametypes", dto);

    public Task<HttpResponseMessage> UpdateRawAsync(GameTypeUpdateDto dto)
        => _http.PutAsJsonAsync($"/api/gametypes/{dto.Id}", dto);

}
