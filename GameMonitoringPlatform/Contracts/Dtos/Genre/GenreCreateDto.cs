using System.ComponentModel.DataAnnotations;

namespace Contracts.Dtos.Genre;

public class GenreCreateDto
{
    [Required, StringLength(50)]
    public string Name { get; set; } = "";

    [StringLength(500)]
    public string? Description { get; set; }
}
