using IngelamAPI.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace IngelamAPI.Application.Common.Interfaces;

public interface IApplicationDbContext
{
    DbSet<ReciboMateriaPrima> RecibosMateriaPrima { get; }

    DbSet<LoteInspeccion> LotesInspeccion { get; }

    DbSet<Muestreo> Muestreos { get; }

    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}