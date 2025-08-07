using AnalisisQuimicos.Core.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;

namespace AnalisisQuimicos.Core.Data.Configuration
{
    public class LogsbbddsConfiguration : IEntityTypeConfiguration<Logsbbdds>
    {
        public void Configure(EntityTypeBuilder<Logsbbdds> builder)
        {

            builder.ToTable("Logsbbdds");

            builder.HasKey(e => e.Id);

            builder.Property(e => e.Linea);
            builder.Property(e => e.Dispositivo);
            builder.Property(e => e.Producto);
            builder.Property(e => e.Lote);
            builder.Property(e => e.Cantidad);
            builder.Property(e => e.SSCC);
            builder.Property(e => e.FechaHoraLog);
            builder.Property(e => e.Modo);
            builder.Property(e => e.Tipo);
            builder.Property(e => e.Mensaje);
            builder.Property(e => e.Logger);
            builder.Property(e => e.Exception);

            //builder.Property(e => e.ModDate).HasColumnType("datetime");
            //builder.Property(e => e.DelDate).HasColumnType("datetime");
        }
    }
}
