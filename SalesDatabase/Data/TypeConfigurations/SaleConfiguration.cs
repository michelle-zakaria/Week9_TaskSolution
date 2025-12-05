using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SalesDatabase.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace SalesDatabase.Data.TypeConfigurations
{
    public class SaleConfiguration : BaseEntityConfiguration<Sale>
    {
        protected override void ConfigureEntity(EntityTypeBuilder<Sale> builder)
        {
            builder.HasKey(s => s.SaleId);

            builder.Property(s => s.Date)
                .IsRequired()
                .HasDefaultValueSql("GETDATE()");

            // Foreign key relationships
            builder.HasOne(s => s.Product)
                .WithMany(p => p.Sales)
                .HasForeignKey(s => s.ProductId);

            builder.HasOne(s => s.Customer)
                .WithMany(c => c.Sales)
                .HasForeignKey(s => s.CustomerId);

            builder.HasOne(s => s.Store)
                .WithMany(st => st.Sales)
                .HasForeignKey(s => s.StoreId);
        }
    }
}
