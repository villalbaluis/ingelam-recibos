using IngelamAPI.Application.DTOs.Samplings.Requests;
using IngelamAPI.Application.DTOs.Samplings.Responses;

namespace IngelamAPI.Application.Interfaces;

public interface ISamplingService
{
    Task<SamplingResponse> CreateAsync(int loteInspeccionId, CreateSamplingRequest request, CancellationToken cancellationToken = default);
}