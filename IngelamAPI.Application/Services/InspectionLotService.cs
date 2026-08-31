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

    public async Task<InspectionLotResponse> CreateAsync(int receiptId, CancellationToken cancellationToken = default)
    {
        var receipt = await _context.Receipts.AsNoTracking().FirstOrDefaultAsync(x => x.Id == receiptId, cancellationToken);
        if (receipt is null) throw new NotFoundException($"Receipt with ID: {receiptId} not found.");

        var lotExists = await _context.InspectionLots.AsNoTracking().AnyAsync(x => x.ReceiptId == receiptId, cancellationToken);
        if (lotExists) throw new ConflictException("The receipt already has an associated inspection lot.");

        var lote = new InspectionLot
        {
            ReceiptId = receiptId,
            Status = InspectionLotStatus.Pending,
            CreatedAt = DateTime.Now
        };

        _context.InspectionLots.Add(lote);

        await _context.SaveChangesAsync(cancellationToken);

        return new InspectionLotResponse(
            lote.Id,
            lote.ReceiptId,
            lote.Status.ToString(),
            receipt.Status.ToString(),
            lote.CreatedAt);
    }

    public async Task<InspectionLotResponse> ApproveAsync(int lotId, CancellationToken cancellationToken = default)
    {
        var lot = await _context.InspectionLots.Include(x => x.Receipt).FirstOrDefaultAsync(x => x.Id == lotId, cancellationToken);

        if (lot is null) throw new NotFoundException($"Inspection lot with ID: {lotId} not found.");

        lot.Approve();

        await _context.SaveChangesAsync(cancellationToken);

        return new InspectionLotResponse(
            lot.Id,
            lot.ReceiptId,
            lot.Status.ToString(),
            lot.Receipt.Status.ToString(),
            lot.CreatedAt);
    }

    public async Task<InspectionLotResponse> RejectAsync(int lotId, CancellationToken cancellationToken = default)
    {
        var lot = await _context.InspectionLots.Include(x => x.Receipt).FirstOrDefaultAsync(x => x.Id == lotId, cancellationToken);

        if (lot is null) throw new NotFoundException($"Inspection lot with ID: {lotId} not found.");

        lot.Reject();

        await _context.SaveChangesAsync(cancellationToken);

        return new InspectionLotResponse(
            lot.Id,
            lot.ReceiptId,
            lot.Status.ToString(),
            lot.Receipt.Status.ToString(),
            lot.CreatedAt);
    }
}