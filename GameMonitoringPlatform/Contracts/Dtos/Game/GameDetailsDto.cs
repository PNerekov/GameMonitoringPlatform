namespace Contracts.Dtos.Game;

public class GameDetailsDto : GameListItemDto
{
    public string Description { get; set; } = "";
    public string? CoverImageUrl { get; set; }
}
