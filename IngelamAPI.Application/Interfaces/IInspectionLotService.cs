using IngelamAPI.Application.DTOs.InspectionLots.Responses;

namespace IngelamAPI.Application.Interfaces;

public interface IInspectionLotService
{
    Task<InspectionLotResponse> CreateAsync(int reciboId, CancellationToken cancellationToken = default);

    Task<InspectionLotResponse> ApproveAsync(int loteId, CancellationToken cancellationToken = default);

    Task<InspectionLotResponse> RejectAsync(int loteId, CancellationToken cancellationToken = default);
}