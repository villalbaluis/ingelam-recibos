using System.ComponentModel.DataAnnotations;

namespace IngelamAPI.Application.DTOs.Receipts.Requests;

public record CreateReceiptRequest
{
    [Required]
    [MaxLength(150)]
    public string Supplier { get; init; } = string.Empty;

    [Required]
    [MaxLength(150)]
    public string RawMaterial { get; init; } = string.Empty;

    [Required]
    [MaxLength(20)]
    public string VehiclePlate { get; init; } = string.Empty;

    [Range(0.01, double.MaxValue)]
    public decimal Quantity { get; init; }
}