namespace Contracts.Dtos.Game;

public class GameListItemDto
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
    public int ReleaseYear { get; set; }
    public int AvgPlaytimeMinutes { get; set; }
    public string Studio { get; set; } = "";
    public string GameType { get; set; } = "";
    public IEnumerable<string> Genres { get; set; } = Enumerable.Empty<string>();

    public string? CoverImageUrl { get; set; }
}
