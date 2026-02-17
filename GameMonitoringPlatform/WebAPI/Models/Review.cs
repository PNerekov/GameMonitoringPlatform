using System;
using System.Collections.Generic;

namespace WebAPI.Models;

public partial class Review
{
    public int Id { get; set; }

    public int GamerId { get; set; }

    public int GameId { get; set; }

    public byte Rating { get; set; }

    public string? Title { get; set; }

    public string? Body { get; set; }

    public bool? Approved { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime UpdatedAt { get; set; }

    public virtual Game Game { get; set; } = null!;

    public virtual Gamer Gamer { get; set; } = null!;
}
