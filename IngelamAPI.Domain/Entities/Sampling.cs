namespace IngelamAPI.Domain.Entities;

public class Sampling
{
    public int Id { get; set; }

    public int InspectionLotId { get; set; }

    public string Description { get; set; } = string.Empty;

    public InspectionLot InspectionLot { get; set; } = null!;
}