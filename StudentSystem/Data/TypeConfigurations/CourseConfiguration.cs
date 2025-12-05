using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using StudentSystem.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace StudentSystem.Data.TypeConfigurations
{
    public class CourseConfiguration : BaseEntityConfiguration<Course>
    {
        protected override void ConfigureEntity(EntityTypeBuilder<Course> builder)
        {
            builder
            .HasKey(c => c.CourseId)
            .HasName("PK_Courses");

            builder
                .Property(c => c.Name)
                .HasMaxLength(80)
                .IsUnicode()
                .IsRequired();

            builder
                .Property(c => c.Description)
                .IsUnicode()
                .IsRequired(false);

            builder
                .Property(c => c.StartDate)
                .IsRequired();

            builder
                .Property(c => c.EndDate)
                .IsRequired();

            builder
                .Property(c => c.Price)
                .HasPrecision(18, 2)
                .IsRequired();

            // Relationships
            builder
                .HasMany(s => s.StudentCourses)
                .WithOne(sc => sc.Course)
                .HasForeignKey(sc => sc.CourseId);
        }
    }
}
