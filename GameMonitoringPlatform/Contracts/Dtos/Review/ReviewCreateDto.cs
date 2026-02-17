using System.ComponentModel.DataAnnotations;

namespace Contracts.Dtos.Review;

public class ReviewCreateDto
{
    [Required] public int GameId { get; set; }
    [Required] public int GamerId { get; set; }

    [Range(1, 5)]
    public byte Rating { get; set; }

    [Required, StringLength(100)]
    public string Title { get; set; } = "";

    [Required, StringLength(2000)]
    public string Body { get; set; } = "";
}
