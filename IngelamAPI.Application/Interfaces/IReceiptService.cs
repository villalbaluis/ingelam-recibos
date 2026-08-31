using IngelamAPI.Application.DTOs.Receipts.Requests;
using IngelamAPI.Application.DTOs.Receipts.Responses;

namespace IngelamAPI.Application.Interfaces;

public interface IReceiptService
{
    Task<IEnumerable<ReceiptResponse>> GetAllAsync(CancellationToken cancellationToken = default);

    Task<ReceiptDetailResponse?> GetByIdAsync(int id, CancellationToken cancellationToken = default);

    Task<ReceiptResponse> CreateAsync(CreateReceiptRequest request, CancellationToken cancellationToken = default);
}