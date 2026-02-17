using Contracts.Dtos.Genre;

public interface IGenresApiClient
{
    Task<IEnumerable<GenreDto>> GetAsync();
    Task<GenreDto?> CreateAsync(GenreCreateDto dto);

    Task<HttpResponseMessage> CreateRawAsync(GenreCreateDto dto);
    Task<HttpResponseMessage> UpdateRawAsync(GenreUpdateDto dto);

    Task<List<Contracts.Dtos.Genre.GenreListItemDto>> GetAllAsync();
}
