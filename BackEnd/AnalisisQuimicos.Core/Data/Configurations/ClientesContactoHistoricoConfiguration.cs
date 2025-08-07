using AnalisisQuimicos.Core.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;

namespace AnalisisQuimicos.Core.Data.Configuration
{
    public class ClientesContactoHistoricoConfiguration : IEntityTypeConfiguration<ClientesContactosHistorico>
    {
        public void Configure(EntityTypeBuilder<ClientesContactosHistorico> builder)
        {

            builder.HasKey(e => e.Id);

            builder.ToTable("GES_ClientesContactosHistorico");

            builder.Property(e => e.AddDate).HasColumnType("datetime");

            builder.Property(e => e.DelDate).HasColumnType("datetime");

            builder.Property(e => e.ModDate).HasColumnType("datetime");
        }
    }
}
