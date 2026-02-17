using System.ComponentModel.DataAnnotations;

namespace Contracts.Dtos.Game;

public class GameUpdateDto : GameCreateDto
{
    [Required]
    public int Id { get; set; }
}
