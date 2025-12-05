using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SalesDatabase.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace SalesDatabase.Data.TypeConfigurations
{
    public class StoreConfiguration : BaseEntityConfiguration<Store>
    {
        protected override void ConfigureEntity(EntityTypeBuilder<Store> builder)
        {
            builder.HasKey(s => s.StoreId);

            builder.Property(s => s.Name)
                .HasMaxLength(80)
                .IsUnicode()
                .IsRequired();
        }
    }
}
