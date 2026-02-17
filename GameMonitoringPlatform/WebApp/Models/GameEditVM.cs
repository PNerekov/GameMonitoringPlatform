using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace WebApp.Models;

public class GameEditVM
{
    public int Id { get; set; }


    [Required, StringLength(100)]
    public string Name { get; set; } = "";

    [StringLength(1000)]
    public string? Description { get; set; }

    [Range(1970, 2100)]
    public int ReleaseYear { get; set; }

    [Range(1, 10_000)]
    public int AvgPlaytimeMinutes { get; set; }

    [Required, StringLength(100)]
    public string Studio { get; set; } = "";

    [Url, StringLength(2048)]
    public string? CoverImageUrl { get; set; }

    [Required]
    public int GameTypeId { get; set; }

    [MinLength(0)]
    public List<int> GenreIds { get; set; } = new();

    public IEnumerable<SelectListItem> GameTypes { get; set; } = [];
    public IEnumerable<SelectListItem> Genres { get; set; } = [];
}
