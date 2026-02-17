using Contracts.Dtos.Common;
using Contracts.Dtos.Game;
public interface IGamesApiClient
{
    Task<PagedResult<GameListItemDto>> GetAsync(string? q, int? gameTypeId, int? genreId, int page, int size, string? sort);
    Task<GameDetailsDto?> GetByIdAsync(int id);
    Task<GameDetailsDto?> CreateAsync(GameCreateDto dto);
    Task<bool> UpdateAsync(int id, GameUpdateDto dto);
    Task<bool> DeleteAsync(int id);
}
