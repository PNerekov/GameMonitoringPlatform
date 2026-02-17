using Contracts.Dtos.GameType;

public interface IGameTypesApiClient
{
    Task<IEnumerable<GameTypeDto>> GetAsync();
    Task<GameTypeDto?> CreateAsync(GameTypeCreateDto dto);

    Task<HttpResponseMessage> CreateRawAsync(GameTypeCreateDto dto);
    Task<HttpResponseMessage> UpdateRawAsync(GameTypeUpdateDto dto);
}
