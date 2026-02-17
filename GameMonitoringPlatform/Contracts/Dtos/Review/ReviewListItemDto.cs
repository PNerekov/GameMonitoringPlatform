namespace Contracts.Dtos.Review;

public class ReviewListItemDto
{
    public int Id { get; set; }
    public int GamerId { get; set; }
    public string GamerName { get; set; } = "";
    public int GameId { get; set; }
    public string GameName { get; set; } = "";
    public byte Rating { get; set; }
    public string? Title { get; set; }
    public string? Body { get; set; }
    public bool? Approved { get; set; }
    public DateTime CreatedAt { get; set; }
}
