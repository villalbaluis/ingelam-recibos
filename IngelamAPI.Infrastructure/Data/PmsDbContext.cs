using IngelamAPI.Application.Common.Interfaces;
using IngelamAPI.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace IngelamAPI.Infrastructure.Data;

public class PmsDbContext(DbContextOptions<PmsDbContext> options) : DbContext(options), IApplicationDbContext
{
    public DbSet<RawMaterialReceipt> Receipts => Set<RawMaterialReceipt>();

    public DbSet<InspectionLot> InspectionLots => Set<InspectionLot>();

    public DbSet<Sampling> Samplings => Set<Sampling>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(PmsDbContext).Assembly);
    }
}