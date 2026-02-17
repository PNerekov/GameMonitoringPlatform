using System;
using System.Collections.Generic;

namespace WebAPI.Models;

public partial class Game
{
    public int Id { get; set; }

    public string Name { get; set; } = null!;

    public string Description { get; set; } = null!;

    public int ReleaseYear { get; set; }

    public int AvgPlaytimeMinutes { get; set; }

    public string Studio { get; set; } = null!;

    public string? CoverImageUrl { get; set; }

    public int GameTypeId { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime UpdatedAt { get; set; }

    public virtual GameType GameType { get; set; } = null!;

    public virtual ICollection<Review> Reviews { get; set; } = new List<Review>();

    public virtual ICollection<Genre> Genres { get; set; } = new List<Genre>();
}
