using IngelamAPI.Application.Common.Interfaces;
using IngelamAPI.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace IngelamAPI.Infrastructure.Data;

public class PmsDbContext : DbContext, IApplicationDbContext
{
    public PmsDbContext(DbContextOptions<PmsDbContext> options)
        : base(options)
    {
    }

    public DbSet<ReciboMateriaPrima> RecibosMateriaPrima => Set<ReciboMateriaPrima>();

    public DbSet<LoteInspeccion> LotesInspeccion => Set<LoteInspeccion>();

    public DbSet<Muestreo> Muestreos => Set<Muestreo>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.ApplyConfigurationsFromAssembly(
            typeof(PmsDbContext).Assembly);
    }
}