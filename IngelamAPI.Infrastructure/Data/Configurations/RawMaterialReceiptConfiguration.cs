using IngelamAPI.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace IngelamAPI.Infrastructure.Data.Configurations;

public class RawMaterialReceiptConfiguration : IEntityTypeConfiguration<RawMaterialReceipt>
{
    public void Configure(EntityTypeBuilder<RawMaterialReceipt> builder)
    {
        builder.ToTable("RecibosMateriaPrima");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.Id).ValueGeneratedOnAdd();

        builder.Property(x => x.Supplier).HasColumnName("Proveedor").HasMaxLength(150).IsRequired();

        builder.Property(x => x.RawMaterial).HasColumnName("MateriaPrima").HasMaxLength(150).IsRequired();

        builder.Property(x => x.VehiclePlate).HasColumnName("PlacaVehiculo").HasMaxLength(20).IsRequired();

        builder.Property(x => x.Quantity).HasColumnName("Cantidad").HasPrecision(18, 2).IsRequired();

        builder.Property(x => x.ReceivedAt).HasColumnName("FechaRecepcion").IsRequired();

        builder.Property(x => x.Status).HasColumnName("Estado").HasConversion<int>().IsRequired();

        builder.HasOne(x => x.InspectionLot)
            .WithOne(x => x.Receipt)
            .HasForeignKey<InspectionLot>(x => x.ReceiptId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}