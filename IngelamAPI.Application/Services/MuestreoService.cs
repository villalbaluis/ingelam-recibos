using IngelamAPI.Application.Common.Exceptions;
using IngelamAPI.Application.Common.Interfaces;
using IngelamAPI.Application.DTOs.Muestreos;
using IngelamAPI.Application.Interfaces;
using IngelamAPI.Domain.Entities;
using IngelamAPI.Domain.Enums;
using Microsoft.EntityFrameworkCore;

namespace IngelamAPI.Application.Services;

public class MuestreoService : IMuestreoService
{
    private readonly IApplicationDbContext _context;

    public MuestreoService(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<MuestreoCreadoDto> CreateAsync(int loteInspeccionId, CreateMuestreoDto request, CancellationToken cancellationToken = default)
    {
        var lote = await _context.LotesInspeccion
            .FirstOrDefaultAsync(x => x.Id == loteInspeccionId, cancellationToken);

        if (lote is null) throw new NotFoundException($"No se encontró el lote de inspección con Id {loteInspeccionId}.");

        if (lote.Estado != EstadoLoteInspeccion.Pendiente) throw new ConflictException("No se pueden registrar muestreos en un lote que ya fue aprobado o rechazado.");

        var muestreo = new Muestreo
        {
            LoteInspeccionId = loteInspeccionId,
            Descripcion = request.Descripcion.Trim()
        };

        _context.Muestreos.Add(muestreo);

        await _context.SaveChangesAsync(cancellationToken);

        return new MuestreoCreadoDto(
            muestreo.Id,
            muestreo.LoteInspeccionId,
            muestreo.Descripcion);
    }
}