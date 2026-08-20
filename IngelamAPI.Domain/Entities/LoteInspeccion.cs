using IngelamAPI.Domain.Enums;

namespace IngelamAPI.Domain.Entities;

public class LoteInspeccion
{
    public int Id { get; set; }

    public int ReciboId { get; set; }

    public EstadoLoteInspeccion Estado { get; set; }

    public DateTime FechaCreacion { get; set; }

    public ReciboMateriaPrima Recibo { get; set; } = null!;

    public ICollection<Muestreo> Muestreos { get; set; } = new List<Muestreo>();
}