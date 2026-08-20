using IngelamAPI.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace IngelamAPI.Infrastructure.Data.Configurations;

public class MuestreoConfiguration
    : IEntityTypeConfiguration<Muestreo>
{
    public void Configure(EntityTypeBuilder<Muestreo> builder)
    {
        builder.ToTable("Muestreos");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.Id)
            .ValueGeneratedOnAdd();

        builder.Property(x => x.Descripcion)
            .HasMaxLength(1000)
            .IsRequired();

        builder.HasIndex(x => x.LoteInspeccionId);
    }
}