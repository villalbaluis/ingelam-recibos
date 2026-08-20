using IngelamAPI.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace IngelamAPI.Infrastructure.Data.Configurations;

public class LoteInspeccionConfiguration
    : IEntityTypeConfiguration<LoteInspeccion>
{
    public void Configure(EntityTypeBuilder<LoteInspeccion> builder)
    {
        builder.ToTable("LotesInspeccion");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.Id)
            .ValueGeneratedOnAdd();

        builder.Property(x => x.Estado)
            .HasConversion<int>()
            .IsRequired();

        builder.Property(x => x.FechaCreacion)
            .IsRequired();

        builder.HasIndex(x => x.ReciboId)
            .IsUnique();

        builder.HasMany(x => x.Muestreos)
            .WithOne(x => x.LoteInspeccion)
            .HasForeignKey(x => x.LoteInspeccionId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}