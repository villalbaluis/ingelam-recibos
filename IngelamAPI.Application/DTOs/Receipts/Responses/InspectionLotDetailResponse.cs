namespace IngelamAPI.Application.DTOs.Receipts.Responses;

public record InspectionLotDetailResponse(
    int Id,
    string Status,
    DateTime CreationDate,
    IEnumerable<SamplingDetailResponse> Samplings
);