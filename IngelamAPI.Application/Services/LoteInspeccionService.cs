using IngelamAPI.Application.Common.Exceptions;
using IngelamAPI.Application.Common.Interfaces;
using IngelamAPI.Application.DTOs.LotesInspeccion;
using IngelamAPI.Application.Interfaces;
using IngelamAPI.Domain.Entities;
using IngelamAPI.Domain.Enums;
using Microsoft.EntityFrameworkCore;

namespace IngelamAPI.Application.Services;

public class LoteInspeccionService : ILoteInspeccionService
{
    private readonly IApplicationDbContext _context;

    public LoteInspeccionService(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<LoteInspeccionCreadoDto> CreateAsync(int reciboId, CancellationToken cancellationToken = default)
    {
        var reciboExiste = await _context.RecibosMateriaPrima
            .AsNoTracking()
            .AnyAsync(x => x.Id == reciboId, cancellationToken);

        if (!reciboExiste) throw new NotFoundException($"No se encontró el recibo con Id {reciboId}.");

        var loteExiste = await _context.LotesInspeccion
            .AsNoTracking()
            .AnyAsync(x => x.ReciboId == reciboId, cancellationToken);

        if (loteExiste) throw new ConflictException("El recibo ya tiene un lote de inspección asociado.");

        var lote = new LoteInspeccion
        {
            ReciboId = reciboId,
            Estado = EstadoLoteInspeccion.Pendiente,
            FechaCreacion = DateTime.Now
        };

        _context.LotesInspeccion.Add(lote);

        await _context.SaveChangesAsync(cancellationToken);

        return new LoteInspeccionCreadoDto(
            lote.Id,
            lote.ReciboId,
            lote.Estado.ToString(),
            lote.FechaCreacion);
    }
}