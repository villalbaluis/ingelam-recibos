using System.ComponentModel.DataAnnotations;

namespace IngelamAPI.Application.DTOs.Samplings.Requests;

public record CreateSamplingRequest
{
    [Required]
    [MaxLength(1000)]
    public string Description { get; init; } = string.Empty;
}