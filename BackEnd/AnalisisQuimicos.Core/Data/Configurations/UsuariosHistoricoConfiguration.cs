using AnalisisQuimicos.Core.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AnalisisQuimicos.Core.Data.Configuration
{
    public class UsuariosHistoricoConfiguration : IEntityTypeConfiguration<UsuariosHistorico>
    {
        public void Configure(EntityTypeBuilder<UsuariosHistorico> builder)
        {
            

            builder.ToTable("SYS_UsuariosHistorico");

            builder.HasKey(e => e.Id);

            builder.Property(e => e.AddDate).HasColumnType("datetime");

            builder.Property(e => e.Apellidos).HasMaxLength(250);

            builder.Property(e => e.DelDate).HasColumnType("datetime");

            builder.Property(e => e.Firma).HasColumnName("Firma");

            //builder.Property(e => e.Login).HasMaxLength(50);

            builder.Property(e => e.ModDate).HasColumnType("datetime");

            builder.Property(e => e.Nombre).HasMaxLength(50);

            builder.Property(e => e.Password).HasMaxLength(150);

            builder.Property(e => e.Telefono).HasMaxLength(250);

            builder.Property(e => e.Usuario).HasMaxLength(50);

        }
    }

}
