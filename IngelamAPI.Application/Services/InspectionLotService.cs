using IngelamAPI.Application.Common.Exceptions;
using IngelamAPI.Application.Common.Interfaces;
using IngelamAPI.Application.DTOs.InspectionLots.Responses;
using IngelamAPI.Application.Interfaces;
using IngelamAPI.Domain.Entities;
using IngelamAPI.Domain.Enums;
using Microsoft.EntityFrameworkCore;

namespace IngelamAPI.Application.Services;

public class InspectionLotService(IApplicationDbContext context) : IInspectionLotService
{
    private readonly IApplicationDbContext _context = context;

    public async Task<InspectionLotResponse> CreateAsync(int reciboId, CancellationToken cancellationToken = default)
    {
        var recibo = await _context.Receipts.AsNoTracking().FirstOrDefaultAsync(x => x.Id == reciboId, cancellationToken);
        if (recibo is null) throw new NotFoundException($"Receipt with ID: {reciboId} not found.");

        var loteExiste = await _context.InspectionLots.AsNoTracking().AnyAsync(x => x.ReceiptId == reciboId, cancellationToken);
        if (loteExiste) throw new ConflictException("The receipt already has an associated inspection lot.");

        var lote = new InspectionLot
        {
            ReceiptId = reciboId,
            Status = InspectionLotStatus.Pending,
            CreatedAt = DateTime.Now
        };

        _context.InspectionLots.Add(lote);

        await _context.SaveChangesAsync(cancellationToken);

        return new InspectionLotResponse(
            lote.Id,
            lote.ReceiptId,
            lote.Status.ToString(),
            recibo.Status.ToString(),
            lote.CreatedAt);
    }

    public async Task<InspectionLotResponse> ApproveAsync(int loteId, CancellationToken cancellationToken = default)
    {
        var lote = await _context.InspectionLots.Include(x => x.Receipt).FirstOrDefaultAsync(x => x.Id == loteId, cancellationToken);

        if (lote is null) throw new NotFoundException($"Inspection lot with ID: {loteId} not found.");

        if (lote.Status != InspectionLotStatus.Pending) throw new ConflictException("The inspection lot has already been processed and cannot be updated.");

        lote.Status = InspectionLotStatus.Approved;

        lote.Receipt.Status = ReceiptStatus.ApprovedByQuality;

        await _context.SaveChangesAsync(cancellationToken);

        return new InspectionLotResponse(
            lote.Id,
            lote.ReceiptId,
            lote.Status.ToString(),
            lote.Receipt.Status.ToString(),
            lote.CreatedAt);
    }

    public async Task<InspectionLotResponse> RejectAsync(int loteId, CancellationToken cancellationToken = default)
    {
        var lote = await _context.InspectionLots.Include(x => x.Receipt).FirstOrDefaultAsync(x => x.Id == loteId, cancellationToken);

        if (lote is null) throw new NotFoundException($"Inspection lot with ID: {loteId} not found.");

        if (lote.Status != InspectionLotStatus.Pending) throw new ConflictException("The inspection lot has already been processed and cannot be updated.");

        lote.Status = InspectionLotStatus.Rejected;

        lote.Receipt.Status = ReceiptStatus.RejectedByQuality;

        await _context.SaveChangesAsync(cancellationToken);

        return new InspectionLotResponse(
            lote.Id,
            lote.ReceiptId,
            lote.Status.ToString(),
            lote.Receipt.Status.ToString(),
            lote.CreatedAt);
    }
}