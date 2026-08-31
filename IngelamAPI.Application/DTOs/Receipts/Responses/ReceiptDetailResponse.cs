namespace IngelamAPI.Application.DTOs.Receipts.Responses;

public record ReceiptDetailResponse(
    int Id,
    string Supplier,
    string RawMaterial,
    string VehiclePlate,
    decimal Quantity,
    DateTime ReceptionDate,
    string Status,
    InspectionLotDetailResponse? InspectionLot
);