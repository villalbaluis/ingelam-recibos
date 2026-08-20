using System.ComponentModel.DataAnnotations;

namespace IngelamAPI.Application.DTOs.Recibos;

public record CreateReciboDto
{
    [Required]
    [MaxLength(150)]
    public string Proveedor { get; init; } = string.Empty;

    [Required]
    [MaxLength(150)]
    public string MateriaPrima { get; init; } = string.Empty;

    [Required]
    [MaxLength(20)]
    public string PlacaVehiculo { get; init; } = string.Empty;

    [Range(0.01, double.MaxValue)]
    public decimal Cantidad { get; init; }
}