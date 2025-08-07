using AnalisisQuimicos.Core.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;

namespace AnalisisQuimicos.Core.Data.Configuration
{
    public class VistaClientesHistoricoInfoCompletaConfiguration : IEntityTypeConfiguration<VistaClienteHistoricoInfoCompleta>
    {
        public void Configure(EntityTypeBuilder<VistaClienteHistoricoInfoCompleta> builder)
        {

            builder.ToTable("GES_V_ClientesHistoricoInfoCompleta");

            builder.HasKey(e => e.Id);


            //builder.Property(e => e.AddDate).HasColumnType("datetime");

            //builder.Property(e => e.CodigoINV).HasMaxLength(50);
            //builder.Property(e => e.Grupo).HasMaxLength(50);
            //builder.Property(e => e.Estado);

            //builder.Property(e => e.ModDate).HasColumnType("datetime");
            //builder.Property(e => e.DelDate).HasColumnType("datetime");
        }
    }
}
