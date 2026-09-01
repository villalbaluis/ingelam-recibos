namespace IngelamAPI.Application.DTOs.Receipts.Responses;

public record ReceiptResponse(
    int Id,
    string Supplier,
    string RawMaterial,
    string VehiclePlate,
    decimal Quantity,
    DateTime ReceptionDate,
    string Status
);