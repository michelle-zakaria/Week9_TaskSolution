using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using StudentSystem.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace StudentSystem.Data.TypeConfigurations
{
    public class ResourceConfiguration : BaseEntityConfiguration<Resource>
    {
        protected override void ConfigureEntity(EntityTypeBuilder<Resource> builder)
        {
            builder
                .HasKey(r => r.ResourceId)
                .HasName("PK_Resources");

            builder
                .Property(r => r.Name)
                .HasMaxLength(50)
                .IsUnicode()
                .IsRequired();

            builder
                .Property(r => r.Url)
                .IsUnicode(false)
                .IsRequired();

            builder
                .Property(r => r.ResourceType)
                .HasMaxLength(20)
                .IsRequired();

            // Relationships
            builder
                .HasOne(r => r.Courses)
                .WithMany(c => c.Resources)
                .HasForeignKey(r => r.CourseId);
        }
    }
}
