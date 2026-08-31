using IngelamAPI.Application.Common.Exceptions;
using IngelamAPI.Application.Common.Interfaces;
using IngelamAPI.Application.DTOs.Samplings.Requests;
using IngelamAPI.Application.DTOs.Samplings.Responses;
using IngelamAPI.Application.Interfaces;
using IngelamAPI.Domain.Entities;
using IngelamAPI.Domain.Enums;
using Microsoft.EntityFrameworkCore;

namespace IngelamAPI.Application.Services;

public class SamplingService(IApplicationDbContext context) : ISamplingService
{
    private readonly IApplicationDbContext _context = context;

    public async Task<SamplingResponse> CreateAsync(int inspectionLotId, CreateSamplingRequest request, CancellationToken cancellationToken = default)
    {
        var lot = await _context.InspectionLots.FirstOrDefaultAsync(x => x.Id == inspectionLotId, cancellationToken);

        if (lot is null) throw new NotFoundException($"Inspection lot with ID {inspectionLotId} was not found.");

        if (lot.Status != InspectionLotStatus.Pending) throw new ConflictException("Sampling results cannot be recorded for a batch that has already been approved or rejected.");

        var sampling = new Sampling
        {
            InspectionLotId = inspectionLotId,
            Description = request.Description.Trim()
        };

        _context.Samplings.Add(sampling);

        await _context.SaveChangesAsync(cancellationToken);

        return new SamplingResponse(
            sampling.Id,
            sampling.InspectionLotId,
            sampling.Description);
    }
}