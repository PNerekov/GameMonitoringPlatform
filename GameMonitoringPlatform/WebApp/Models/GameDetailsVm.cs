using Contracts.Dtos.Game;
using Contracts.Dtos.Review;

namespace WebApp.Models;

public class GameDetailsVm
{
    public GameDetailsDto Game { get; set; } = new();
    public List<ReviewListItemDto> Reviews { get; set; } = new();
    public bool CanPostReview { get; set; }
    public ReviewCreateDto NewReview { get; set; } = new();
}
