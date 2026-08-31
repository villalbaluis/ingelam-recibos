using IngelamAPI.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace IngelamAPI.Application.Common.Interfaces;

public interface IApplicationDbContext
{
    DbSet<RawMaterialReceipt> Receipts { get; }

    DbSet<InspectionLot> InspectionLots { get; }

    DbSet<Sampling> Samplings { get; }

    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}