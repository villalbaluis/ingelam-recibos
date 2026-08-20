using IngelamAPI.Application.DTOs.LotesInspeccion;

namespace IngelamAPI.Application.Interfaces;

public interface ILoteInspeccionService
{
    Task<LoteInspeccionCreadoDto> CreateAsync(int reciboId, CancellationToken cancellationToken = default);
}