namespace IngelamAPI.Application.DTOs.InspectionLots.Responses;

public record InspectionLotStatusResponse(
    int Id,
    int ReceiptId,
    string Status,
    DateTime CreationDate
);