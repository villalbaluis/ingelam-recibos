using IngelamAPI.Application.DTOs.LotesInspeccion;
using IngelamAPI.Application.DTOs.LotesInspeccion.Responses;

namespace IngelamAPI.Application.Interfaces;

public interface ILoteInspeccionService
{
    Task<LoteInspeccionResponse> CreateAsync(int reciboId, CancellationToken cancellationToken = default);
     
    Task<LoteInspeccionResponse> ApproveAsync(int loteId, CancellationToken cancellationToken = default);

    Task<LoteInspeccionResponse> RejectAsync(int loteId, CancellationToken cancellationToken = default);
}