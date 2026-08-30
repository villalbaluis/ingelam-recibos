namespace IngelamAPI.Application.DTOs.LotesInspeccion.Responses;

public record LoteInspeccionResponse(
    int Id,
    int ReciboId,
    string Estado,
    string EstadoRecibo,
    DateTime FechaCreacion = default
);