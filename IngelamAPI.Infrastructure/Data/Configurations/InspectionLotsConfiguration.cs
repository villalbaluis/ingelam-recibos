using IngelamAPI.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace IngelamAPI.Infrastructure.Data.Configurations;

public class InspectionLotConfiguration : IEntityTypeConfiguration<InspectionLot>
{
    public void Configure(EntityTypeBuilder<InspectionLot> builder)
    {
        builder.ToTable("LotesInspeccion");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.Id).ValueGeneratedOnAdd();

        builder.Property(x => x.ReceiptId).HasColumnName("ReciboId").IsRequired();

        builder.Property(x => x.Status).HasColumnName("Estado").HasConversion<int>().IsRequired();

        builder.Property(x => x.CreatedAt).HasColumnName("FechaCreacion").IsRequired();

        builder.HasIndex(x => x.ReceiptId).IsUnique();

        builder.HasMany(x => x.Samplings)
            .WithOne(x => x.InspectionLot)
            .HasForeignKey(x => x.InspectionLotId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}