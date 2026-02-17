using System.ComponentModel.DataAnnotations;

namespace Contracts.Dtos.GameType;

public class GameTypeCreateDto
{
    [Required, StringLength(50)]
    public string Name { get; set; } = "";

    [StringLength(500)]
    public string? Description { get; set; }
}
