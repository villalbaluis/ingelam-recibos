using IngelamAPI.Application.DTOs.Muestreos;

namespace IngelamAPI.Application.Interfaces;

public interface IMuestreoService
{
    Task<MuestreoCreadoDto> CreateAsync(int loteInspeccionId, CreateMuestreoDto request, CancellationToken cancellationToken = default);
}