using IngelamAPI.Domain.Enums;

namespace IngelamAPI.Domain.Entities;

public class RawMaterialReceipt
{
    public int Id { get; set; }

    public string Supplier { get; set; } = string.Empty;

    public string RawMaterial { get; set; } = string.Empty;

    public string VehiclePlate { get; set; } = string.Empty;

    public decimal Quantity { get; set; }

    public DateTime ReceivedAt { get; set; }

    public ReceiptStatus Status { get; set; }

    public InspectionLot? InspectionLot { get; set; }
}