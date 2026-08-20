namespace IngelamAPI.Application.DTOs.Muestreos;

public record MuestreoCreadoDto(
    int Id,
    int LoteInspeccionId,
    string Descripcion
);