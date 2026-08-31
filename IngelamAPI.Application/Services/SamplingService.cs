using IngelamAPI.Application.Common.Exceptions;
using IngelamAPI.Application.Common.Interfaces;
using IngelamAPI.Application.DTOs.Samplings.Requests;
using IngelamAPI.Application.DTOs.Samplings.Responses;
using IngelamAPI.Application.Interfaces;
using IngelamAPI.Domain.Entities;
using IngelamAPI.Domain.Enums;
using Microsoft.EntityFrameworkCore;

namespace IngelamAPI.Application.Services;

public class SamplingService : ISamplingService
{
    private readonly IApplicationDbContext _context;

    public SamplingService(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<SamplingResponse> CreateAsync(int loteInspeccionId, CreateSamplingRequest request, CancellationToken cancellationToken = default)
    {
        var lote = await _context.InspectionLots.FirstOrDefaultAsync(x => x.Id == loteInspeccionId, cancellationToken);

        if (lote is null) throw new NotFoundException($"Inspection lot with ID {loteInspeccionId} was not found.");

        if (lote.Status != InspectionLotStatus.Pending) throw new ConflictException("Sampling results cannot be recorded for a batch that has already been approved or rejected.");

        var muestreo = new Sampling
        {
            InspectionLotId = loteInspeccionId,
            Description = request.Description.Trim()
        };

        _context.Samplings.Add(muestreo);

        await _context.SaveChangesAsync(cancellationToken);

        return new SamplingResponse(
            muestreo.Id,
            muestreo.InspectionLotId,
            muestreo.Description);
    }
}