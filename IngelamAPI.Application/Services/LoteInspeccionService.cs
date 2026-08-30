using IngelamAPI.Application.Common.Exceptions;
using IngelamAPI.Application.Common.Interfaces;
using IngelamAPI.Application.DTOs.LotesInspeccion.Responses;
using IngelamAPI.Application.Interfaces;
using IngelamAPI.Domain.Entities;
using IngelamAPI.Domain.Enums;
using Microsoft.EntityFrameworkCore;

namespace IngelamAPI.Application.Services;

public class LoteInspeccionService(IApplicationDbContext context) : ILoteInspeccionService
{
    private readonly IApplicationDbContext _context = context;

    public async Task<LoteInspeccionResponse> CreateAsync(int reciboId, CancellationToken cancellationToken = default)
    {
        var recibo = await _context.RecibosMateriaPrima.AsNoTracking().FirstOrDefaultAsync(x => x.Id == reciboId, cancellationToken);
        if (recibo is null) throw new NotFoundException($"No se encontró el recibo con Id {reciboId}.");

        var loteExiste = await _context.LotesInspeccion.AsNoTracking().AnyAsync(x => x.ReciboId == reciboId, cancellationToken);
        if (loteExiste) throw new ConflictException("El recibo ya tiene un lote de inspección asociado.");

        var lote = new LoteInspeccion
        {
            ReciboId = reciboId,
            Estado = EstadoLoteInspeccion.Pendiente,
            FechaCreacion = DateTime.Now
        };

        _context.LotesInspeccion.Add(lote);

        await _context.SaveChangesAsync(cancellationToken);

        return new LoteInspeccionResponse(
            lote.Id,
            lote.ReciboId,
            lote.Estado.ToString(),
            recibo.Estado.ToString(),
            lote.FechaCreacion);
    }

    public async Task<LoteInspeccionResponse> ApproveAsync(int loteId, CancellationToken cancellationToken = default)
    {
        var lote = await _context.LotesInspeccion.Include(x => x.Recibo).FirstOrDefaultAsync(x => x.Id == loteId, cancellationToken);

        if (lote is null) throw new NotFoundException($"No se encontró el lote de inspección con Id {loteId}.");

        if (lote.Estado != EstadoLoteInspeccion.Pendiente) throw new ConflictException("El lote ya fue procesado y no puede cambiar nuevamente de estado.");

        lote.Estado = EstadoLoteInspeccion.Aprobado;

        lote.Recibo.Estado = EstadoRecibo.AprobadaPorCalidad;

        await _context.SaveChangesAsync(cancellationToken);

        return new LoteInspeccionResponse(
            lote.Id,
            lote.ReciboId,
            lote.Estado.ToString(),
            lote.Recibo.Estado.ToString(),
            lote.FechaCreacion);
    }

    public async Task<LoteInspeccionResponse> RejectAsync(int loteId, CancellationToken cancellationToken = default)
    {
        var lote = await _context.LotesInspeccion.Include(x => x.Recibo).FirstOrDefaultAsync(x => x.Id == loteId, cancellationToken);

        if (lote is null) throw new NotFoundException($"No se encontró el lote de inspección con Id {loteId}.");

        if (lote.Estado != EstadoLoteInspeccion.Pendiente) throw new ConflictException("El lote ya fue procesado y no puede cambiar nuevamente de estado.");

        lote.Estado = EstadoLoteInspeccion.Rechazado;

        lote.Recibo.Estado = EstadoRecibo.RechazadaPorCalidad;

        await _context.SaveChangesAsync(cancellationToken);

        return new LoteInspeccionResponse(
            lote.Id,
            lote.ReciboId,
            lote.Estado.ToString(),
            lote.Recibo.Estado.ToString(),
            lote.FechaCreacion);
    }
}