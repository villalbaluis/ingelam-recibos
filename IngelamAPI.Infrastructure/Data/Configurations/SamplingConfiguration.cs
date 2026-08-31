using IngelamAPI.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace IngelamAPI.Infrastructure.Data.Configurations;

public class SamplingConfiguration : IEntityTypeConfiguration<Sampling>
{
    public void Configure(EntityTypeBuilder<Sampling> builder)
    {
        builder.ToTable("Muestreos");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.Id).ValueGeneratedOnAdd();

        builder.Property(x => x.InspectionLotId).HasColumnName("LoteInspeccionId").IsRequired();

        builder.Property(x => x.Description).HasColumnName("Descripcion").HasMaxLength(1000).IsRequired();

        builder.HasIndex(x => x.InspectionLotId);
    }
}