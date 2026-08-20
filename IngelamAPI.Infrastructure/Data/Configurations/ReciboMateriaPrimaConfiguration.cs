using IngelamAPI.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace IngelamAPI.Infrastructure.Data.Configurations;

public class ReciboMateriaPrimaConfiguration
    : IEntityTypeConfiguration<ReciboMateriaPrima>
{
    public void Configure(EntityTypeBuilder<ReciboMateriaPrima> builder)
    {
        builder.ToTable("RecibosMateriaPrima");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.Id)
            .ValueGeneratedOnAdd();

        builder.Property(x => x.Proveedor)
            .HasMaxLength(150)
            .IsRequired();

        builder.Property(x => x.MateriaPrima)
            .HasMaxLength(150)
            .IsRequired();

        builder.Property(x => x.PlacaVehiculo)
            .HasMaxLength(20)
            .IsRequired();

        builder.Property(x => x.Cantidad)
            .HasPrecision(18, 2)
            .IsRequired();

        builder.Property(x => x.FechaRecepcion)
            .IsRequired();

        builder.Property(x => x.Estado)
            .HasConversion<int>()
            .IsRequired();

        builder.HasOne(x => x.LoteInspeccion)
            .WithOne(x => x.Recibo)
            .HasForeignKey<LoteInspeccion>(x => x.ReciboId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}