using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SalesDatabase.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace SalesDatabase.Data.TypeConfigurations
{
    internal class ProductConfiguration : BaseEntityConfiguration<Product>
    {
        protected override void ConfigureEntity(EntityTypeBuilder<Product> builder)
        {
            builder.HasKey(p => p.ProductId);

            builder.Property(p => p.Name)
                .HasMaxLength(50)
                .IsUnicode()
                .IsRequired();

            builder.Property(p => p.Quantity)
                .IsRequired();

            builder.Property(p => p.Price)
                .HasPrecision(18, 2)
                .IsRequired();

            builder.Property(p => p.Description)
                .HasMaxLength(250);
        }
    }
}
