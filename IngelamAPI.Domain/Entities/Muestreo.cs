namespace IngelamAPI.Domain.Entities;

public class Muestreo
{
    public int Id { get; set; }

    public int LoteInspeccionId { get; set; }

    public string Descripcion { get; set; } = string.Empty;

    public LoteInspeccion LoteInspeccion { get; set; } = null!;
}