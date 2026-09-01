namespace IngelamAPI.Application.DTOs.Samplings.Responses;

public record SamplingResponse(
    int Id,
    int InspectionLotId,
    string Description
);