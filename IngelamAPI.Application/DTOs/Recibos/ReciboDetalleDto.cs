namespace IngelamAPI.Application.DTOs.Recibos;

public record ReciboDetalleDto(
    int Id,
    string Proveedor,
    string MateriaPrima,
    string PlacaVehiculo,
    decimal Cantidad,
    DateTime FechaRecepcion,
    string Estado,
    LoteInspeccionDto? LoteInspeccion
);