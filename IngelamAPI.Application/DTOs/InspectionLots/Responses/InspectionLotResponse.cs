namespace IngelamAPI.Application.DTOs.InspectionLots.Responses;

public record InspectionLotResponse(
    int Id,
    int ReceiptId,
    string Status,
    string ReceiptStatus,
    DateTime CreationDate = default
);