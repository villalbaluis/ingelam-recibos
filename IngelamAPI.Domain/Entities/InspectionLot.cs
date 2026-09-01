using IngelamAPI.Domain.Enums;
using IngelamAPI.Domain.Exceptions;

namespace IngelamAPI.Domain.Entities;

public class InspectionLot
{
    public int Id { get; set; }

    public int ReceiptId { get; set; }

    public InspectionLotStatus Status { get; set; }

    public DateTime CreatedAt { get; set; }

    public RawMaterialReceipt Receipt { get; set; } = null!;

    public ICollection<Sampling> Samplings { get; set; } = new List<Sampling>();

    public void Approve()
    {
        EnsurePending();
        Status = InspectionLotStatus.Approved;
        Receipt.ApproveQuality();
    }

    public void Reject()
    {
        EnsurePending();
        Status = InspectionLotStatus.Rejected;
        Receipt.RejectQuality();
    }

    public void AddSampling(Sampling sampling)
    {
        EnsurePending();
        Samplings.Add(sampling);
    }

    private void EnsurePending()
    {
        if (Status != InspectionLotStatus.Pending)
        {
            throw new DomainException("The inspection lot has already been processed.");
        }
    }
}