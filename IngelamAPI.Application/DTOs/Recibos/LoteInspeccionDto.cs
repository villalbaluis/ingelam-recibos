namespace IngelamAPI.Application.DTOs.Recibos;

public record LoteInspeccionDto(
    int Id,
    string Estado,
    DateTime FechaCreacion,
    IEnumerable<MuestreoDto> Muestreos
);