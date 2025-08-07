using AnalisisQuimicos.Core.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;

namespace AnalisisQuimicos.Core.Data.Configuration
{
    public class PrintedProductsConfiguration : IEntityTypeConfiguration<PrintedProducts>
    {
        public void Configure(EntityTypeBuilder<PrintedProducts> builder)
        {

            builder.ToTable("PrintedProducts");

            builder.HasKey(e => e.Id);

            builder.Property(e => e.LineDescriptionId);
            builder.Property(e => e.PalletizerId);
            builder.Property(e => e.SSCC);
            builder.Property(e => e.Lot);
            builder.Property(e => e.BestBefore);
            builder.Property(e => e.PrintedOn);
            builder.Property(e => e.SAPStatus);
            builder.Property(e => e.IdProduct);
            builder.Property(e => e.Description1);
            builder.Property(e => e.Description2);
            builder.Property(e => e.Description3);
            builder.Property(e => e.Description4);
            builder.Property(e => e.EAN);
            builder.Property(e => e.DUN14);
            builder.Property(e => e.GroupUnits);
            builder.Property(e => e.PalletBoxes);
            builder.Property(e => e.UnitaryLabelFormat);
            builder.Property(e => e.GroupLabelFormat);
            builder.Property(e => e.PalletLabelFormat);
            builder.Property(e => e.BestBeforeUnits);
            builder.Property(e => e.BestBeforeQty);
            builder.Property(e => e.CustomField1);
            builder.Property(e => e.CustomField2);
            builder.Property(e => e.CustomField3);
            builder.Property(e => e.CustomField4);
            builder.Property(e => e.CustomField5);
            builder.Property(e => e.CustomField6);
            builder.Property(e => e.CustomField7);
            builder.Property(e => e.CustomField8);
            builder.Property(e => e.CustomField9);
            builder.Property(e => e.CustomField10);
            builder.Property(e => e.CustomField11);
            builder.Property(e => e.CustomField12);
            builder.Property(e => e.CustomField13);
            builder.Property(e => e.CustomField14);
            builder.Property(e => e.CustomField15);
            builder.Property(e => e.CustomField16);
            builder.Property(e => e.CustomField17);
            builder.Property(e => e.CustomField18);
            builder.Property(e => e.CustomField19);
            builder.Property(e => e.CustomField20);
            builder.Property(e => e.Origen);

            //builder.Property(e => e.ModDate).HasColumnType("datetime");
            //builder.Property(e => e.DelDate).HasColumnType("datetime");
        }
    }
}
