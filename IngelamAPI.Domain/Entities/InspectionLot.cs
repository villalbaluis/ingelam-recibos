using IngelamAPI.Domain.Enums;

namespace IngelamAPI.Domain.Entities;

public class InspectionLot
{
    public int Id { get; set; }

    public int ReceiptId { get; set; }

    public InspectionLotStatus Status { get; set; }

    public DateTime CreatedAt { get; set; }

    public RawMaterialReceipt Receipt { get; set; } = null!;

    public ICollection<Sampling> Samplings { get; set; } = new List<Sampling>();
}