namespace IngelamAPI.Application.DTOs.LotesInspeccion;

public record LoteInspeccionCreadoDto(
    int Id,
    int ReciboId,
    string Estado,
    DateTime FechaCreacion
);