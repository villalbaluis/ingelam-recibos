using IngelamAPI.Domain.Enums;

namespace IngelamAPI.Domain.Entities;

public class ReciboMateriaPrima
{
    public int Id { get; set; }

    public string Proveedor { get; set; } = string.Empty;

    public string MateriaPrima { get; set; } = string.Empty;

    public string PlacaVehiculo { get; set; } = string.Empty;

    public decimal Cantidad { get; set; }

    public DateTime FechaRecepcion { get; set; }

    public EstadoRecibo Estado { get; set; }

    public LoteInspeccion? LoteInspeccion { get; set; }
}