using AnalisisQuimicos.Core.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;

namespace AnalisisQuimicos.Core.Data.Configuration
{
    public class LineDescriptionsConfiguration : IEntityTypeConfiguration<LineDescriptions>
    {
        public void Configure(EntityTypeBuilder<LineDescriptions> builder)
        {

            builder.ToTable("LineDescriptions");

            builder.HasKey(e => e.Id);

            builder.Property(e => e.Name);
            builder.Property(e => e.LineLetterIdentifier);
            builder.Property(e => e.PaletizerId);
            builder.Property(e => e.VerifierId);
            builder.Property(e => e.LineOrigin);
            builder.Property(e => e.ProductId);
            builder.Property(e => e.IsFaultModeOn);
            builder.Property(e => e.IsGPIOModeOn);
            builder.Property(e => e.IsVerifierModeOn);
            builder.Property(e => e.TimeToVerifier);

            //builder.Property(e => e.ModDate).HasColumnType("datetime");
            //builder.Property(e => e.DelDate).HasColumnType("datetime");
        }
    }
}
