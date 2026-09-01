using IngelamAPI.Application.Common.Interfaces;
using IngelamAPI.Application.DTOs.Receipts.Requests;
using IngelamAPI.Application.DTOs.Receipts.Responses;
using IngelamAPI.Application.Interfaces;
using IngelamAPI.Domain.Entities;
using IngelamAPI.Domain.Enums;
using Microsoft.EntityFrameworkCore;

namespace IngelamAPI.Application.Services;

public class ReceiptService(IApplicationDbContext context) : IReceiptService
{
    private readonly IApplicationDbContext _context = context;

    public async Task<IEnumerable<ReceiptResponse>> GetAllAsync(CancellationToken cancellationToken = default)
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
        var receipt = await _context.Receipts
            .AsNoTracking()
            .Include(x => x.InspectionLot)
            .ThenInclude(x => x.Samplings)
            .FirstOrDefaultAsync(x => x.Id == id, cancellationToken);

        if (receipt is null) return null;

        InspectionLotDetailResponse? loteResponse = null;

        if (receipt.InspectionLot is not null)
        {
            loteResponse = new InspectionLotDetailResponse(
                receipt.InspectionLot.Id,
                receipt.InspectionLot.Status.ToString(),
                receipt.InspectionLot.CreatedAt,
                receipt.InspectionLot.Samplings
                    .Select(x => new SamplingDetailResponse(
                        x.Id,
                        x.Description))
                    .ToList());
        }

        return new ReceiptDetailResponse(
            receipt.Id,
            receipt.Supplier,
            receipt.RawMaterial,
            receipt.VehiclePlate,
            receipt.Quantity,
            receipt.ReceivedAt,
            receipt.Status.ToString(),
            loteResponse);
    }

    public async Task<ReceiptResponse> CreateAsync(CreateReceiptRequest request, CancellationToken cancellationToken = default)
    {
        var receipt = new RawMaterialReceipt
        {
            Supplier = request.Supplier.Trim(),
            RawMaterial = request.RawMaterial.Trim(),
            VehiclePlate = request.VehiclePlate.Trim().ToUpperInvariant(),
            Quantity = request.Quantity,
            ReceivedAt = DateTime.Now,
            Status = ReceiptStatus.PendingQuality
        };

        _context.Receipts.Add(receipt);

        await _context.SaveChangesAsync(cancellationToken);

        return new ReceiptResponse(
            receipt.Id,
            receipt.Supplier,
            receipt.RawMaterial,
            receipt.VehiclePlate,
            receipt.Quantity,
            receipt.ReceivedAt,
            receipt.Status.ToString());
    }
}