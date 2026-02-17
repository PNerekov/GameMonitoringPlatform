using System.Net.Http.Json;
using Contracts.Dtos.Genre;

public class GenresApiClient : IGenresApiClient
{
    private readonly HttpClient _http;
    public GenresApiClient(HttpClient http) => _http = http;

    public Task<IEnumerable<GenreDto>> GetAsync()
        => _http.GetFromJsonAsync<IEnumerable<GenreDto>>("/api/genres")!;

    public async Task<GenreDto?> CreateAsync(GenreCreateDto dto)
    {
        var resp = await _http.PostAsJsonAsync("/api/genres", dto);
        if (!resp.IsSuccessStatusCode) return null;
        return await resp.Content.ReadFromJsonAsync<GenreDto>();
    }

    public Task<HttpResponseMessage> CreateRawAsync(GenreCreateDto dto)
    => _http.PostAsJsonAsync("/api/genres", dto);

    public Task<HttpResponseMessage> UpdateRawAsync(GenreUpdateDto dto)
        => _http.PutAsJsonAsync($"/api/genres/{dto.Id}", dto);

    public async Task<List<GenreListItemDto>> GetAllAsync()
    {
        var res = await _http.GetAsync("/api/genres");
        if (!res.IsSuccessStatusCode)
            return new List<GenreListItemDto>();

        return await res.Content.ReadFromJsonAsync<List<GenreListItemDto>>()
               ?? new List<GenreListItemDto>();
    }
}
