using System.ComponentModel.DataAnnotations;

namespace IngelamAPI.Application.DTOs.Muestreos;

public record CreateMuestreoDto
{
    [Required]
    [MaxLength(1000)]
    public string Descripcion { get; init; } = string.Empty;
}