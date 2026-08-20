using IngelamAPI.Application.DTOs.Recibos;

namespace IngelamAPI.Application.Interfaces;

public interface IReciboService
{
    Task<IEnumerable<ReciboDto>> GetAllAsync(CancellationToken cancellationToken = default);

    Task<ReciboDetalleDto?> GetByIdAsync(int id, CancellationToken cancellationToken = default);

    Task<ReciboDto> CreateAsync(CreateReciboDto request, CancellationToken cancellationToken = default);
}