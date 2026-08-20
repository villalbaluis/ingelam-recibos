using IngelamAPI.Application.Common.Interfaces;
using IngelamAPI.Application.DTOs.Recibos;
using IngelamAPI.Application.Interfaces;
using IngelamAPI.Domain.Entities;
using IngelamAPI.Domain.Enums;
using Microsoft.EntityFrameworkCore;

namespace IngelamAPI.Application.Services;

public class ReciboService : IReciboService
{
    private readonly IApplicationDbContext _context;

    public ReciboService(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<ReciboDto>> GetAllAsync(
    CancellationToken cancellationToken = default)
    {
        return await _context.RecibosMateriaPrima
            .AsNoTracking()
            .OrderByDescending(x => x.FechaRecepcion)
            .Select(x => new ReciboDto(
                x.Id,
                x.Proveedor,
                x.MateriaPrima,
                x.PlacaVehiculo,
                x.Cantidad,
                x.FechaRecepcion,
                x.Estado.ToString()))
            .ToListAsync(cancellationToken);
    }

    public async Task<ReciboDetalleDto?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        var recibo = await _context.RecibosMateriaPrima
            .AsNoTracking()
            .Include(x => x.LoteInspeccion)
            .ThenInclude(x => x.Muestreos)
            .FirstOrDefaultAsync(x => x.Id == id, cancellationToken);

        if (recibo is null) return null;

        LoteInspeccionDto? loteDto = null;

        if (recibo.LoteInspeccion is not null)
        {
            loteDto = new LoteInspeccionDto(
                recibo.LoteInspeccion.Id,
                recibo.LoteInspeccion.Estado.ToString(),
                recibo.LoteInspeccion.FechaCreacion,
                recibo.LoteInspeccion.Muestreos
                    .Select(x => new MuestreoDto(
                        x.Id,
                        x.Descripcion))
                    .ToList());
        }

        return new ReciboDetalleDto(
            recibo.Id,
            recibo.Proveedor,
            recibo.MateriaPrima,
            recibo.PlacaVehiculo,
            recibo.Cantidad,
            recibo.FechaRecepcion,
            recibo.Estado.ToString(),
            loteDto);
    }

    public async Task<ReciboDto> CreateAsync(CreateReciboDto request, CancellationToken cancellationToken = default)
    {
        var recibo = new ReciboMateriaPrima
        {
            Proveedor = request.Proveedor.Trim(),
            MateriaPrima = request.MateriaPrima.Trim(),
            PlacaVehiculo = request.PlacaVehiculo.Trim().ToUpperInvariant(),
            Cantidad = request.Cantidad,
            FechaRecepcion = DateTime.Now,
            Estado = EstadoRecibo.PendienteDeCalidad
        };

        _context.RecibosMateriaPrima.Add(recibo);

        await _context.SaveChangesAsync(cancellationToken);

        return new ReciboDto(
            recibo.Id,
            recibo.Proveedor,
            recibo.MateriaPrima,
            recibo.PlacaVehiculo,
            recibo.Cantidad,
            recibo.FechaRecepcion,
            recibo.Estado.ToString());
    }
}