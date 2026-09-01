using IngelamAPI.Domain.Enums;
using IngelamAPI.Domain.Exceptions;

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

    public void ApproveQuality()
    {
        EnsurePendingQuality();
        Status = ReceiptStatus.ApprovedByQuality;
    }

    public void RejectQuality()
    {
        EnsurePendingQuality();
        Status = ReceiptStatus.RejectedByQuality;
    }

    private void EnsurePendingQuality()
    {
        if (Status != ReceiptStatus.PendingQuality)
        {
            throw new DomainException("The receipt has already completed the quality process.");
        }
    }
}

