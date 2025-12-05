using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using StudentSystem.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace StudentSystem.Data.TypeConfigurations
{
    public class HomeworkConfiguration : BaseEntityConfiguration<Homework>
    {
        protected override void ConfigureEntity(EntityTypeBuilder<Homework> builder)
        {
            builder
                .HasKey(h => h.HomeworkId)
                .HasName("PK_Homeworks");

            builder
                .Property(h => h.Content)
                .IsUnicode(false)
                .IsRequired();

            builder
                .Property(h => h.ContentType)
                .HasMaxLength(20)
                .IsRequired();

            // Relationships
            builder
                .HasOne(h => h.Student)
                .WithMany(s => s.Homeworks)
                .HasForeignKey(h => h.StudentId);

            builder
                .HasOne(h => h.Course)
                .WithMany(c => c.Homeworks)
                .HasForeignKey(h => h.CourseId);
        }
    }
}
