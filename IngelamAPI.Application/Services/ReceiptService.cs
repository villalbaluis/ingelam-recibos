using IngelamAPI.Application.Common.Interfaces;
using IngelamAPI.Application.DTOs.Receipts.Requests;
using IngelamAPI.Application.DTOs.Receipts.Responses;
using IngelamAPI.Application.Interfaces;
using IngelamAPI.Domain.Entities;
using IngelamAPI.Domain.Enums;
using Microsoft.EntityFrameworkCore;

namespace IngelamAPI.Application.Services;

public class ReceiptService : IReceiptService
{
    private readonly IApplicationDbContext _context;

    public ReceiptService(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<ReceiptResponse>> GetAllAsync(
    CancellationToken cancellationToken = default)
    {
        return await _context.Receipts
            .AsNoTracking()
            .OrderByDescending(x => x.ReceivedAt)
            .Select(x => new ReceiptResponse(
                x.Id,
                x.Supplier,
                x.RawMaterial,
                x.VehiclePlate,
                x.Quantity,
                x.ReceivedAt,
                x.Status.ToString()))
            .ToListAsync(cancellationToken);
    }

    public async Task<ReceiptDetailResponse?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        var recibo = await _context.Receipts
            .AsNoTracking()
            .Include(x => x.InspectionLot)
            .ThenInclude(x => x.Samplings)
            .FirstOrDefaultAsync(x => x.Id == id, cancellationToken);

        if (recibo is null) return null;

        InspectionLotDetailResponse? loteDto = null;

        if (recibo.InspectionLot is not null)
        {
            loteDto = new InspectionLotDetailResponse(
                recibo.InspectionLot.Id,
                recibo.InspectionLot.Status.ToString(),
                recibo.InspectionLot.CreatedAt,
                recibo.InspectionLot.Samplings
                    .Select(x => new SamplingDetailResponse(
                        x.Id,
                        x.Description))
                    .ToList());
        }

        return new ReceiptDetailResponse(
            recibo.Id,
            recibo.Supplier,
            recibo.RawMaterial,
            recibo.VehiclePlate,
            recibo.Quantity,
            recibo.ReceivedAt,
            recibo.Status.ToString(),
            loteDto);
    }

    public async Task<ReceiptResponse> CreateAsync(CreateReceiptRequest request, CancellationToken cancellationToken = default)
    {
        var recibo = new RawMaterialReceipt
        {
            Supplier = request.Supplier.Trim(),
            RawMaterial = request.RawMaterial.Trim(),
            VehiclePlate = request.VehiclePlate.Trim().ToUpperInvariant(),
            Quantity = request.Quantity,
            ReceivedAt = DateTime.Now,
            Status = ReceiptStatus.PendingQuality
        };

        _context.Receipts.Add(recibo);

        await _context.SaveChangesAsync(cancellationToken);

        return new ReceiptResponse(
            recibo.Id,
            recibo.Supplier,
            recibo.RawMaterial,
            recibo.VehiclePlate,
            recibo.Quantity,
            recibo.ReceivedAt,
            recibo.Status.ToString());
    }
}