using AnalisisQuimicos.Core.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;

namespace AnalisisQuimicos.Core.Data.Configuration
{
    public class ClientesConfiguration : IEntityTypeConfiguration<Clientes>
    {
        public void Configure(EntityTypeBuilder<Clientes> builder)
        {

            builder.ToTable("GES_Clientes");

            builder.HasKey(e => e.Id);


            //builder.Property(e => e.AddDate).HasColumnType("datetime");

            builder.Property(e => e.CodigoINV).HasMaxLength(50);
            builder.Property(e => e.Grupo).HasMaxLength(50);
            builder.Property(e => e.Estado);

            //builder.Property(e => e.ModDate).HasColumnType("datetime");
            //builder.Property(e => e.DelDate).HasColumnType("datetime");
        }
    }
}
