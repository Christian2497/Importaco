using AnalisisQuimicos.Core.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AnalisisQuimicos.Core.Data.Configuration
{
    public class UsuariosSesionesHistoricoConfiguration : IEntityTypeConfiguration<UsuariosSesionesHistorico>
    {
        public void Configure(EntityTypeBuilder<UsuariosSesionesHistorico> builder)
        {
            

            builder.ToTable("SYS_UsuariosSesionesHistorico");

            builder.HasKey(e => e.Id);

            builder.Property(e => e.AddDate).HasColumnType("datetime");

            builder.Property(e => e.DelDate).HasColumnType("datetime");

            //builder.Property(e => e.Login).HasMaxLength(50);

            builder.Property(e => e.ModDate).HasColumnType("datetime");

        }
    }

}
