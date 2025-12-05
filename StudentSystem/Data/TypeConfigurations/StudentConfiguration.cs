using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using StudentSystem.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace StudentSystem.Data.TypeConfigurations
{
    public class StudentConfiguration : BaseEntityConfiguration<Student>
    {
        protected override void ConfigureEntity(EntityTypeBuilder<Student> builder)
        {
            builder
                .HasKey(s => s.StudentId)
                .HasName("PK_Students");

            builder
                .Property(s => s.Name)
                .HasMaxLength(100)
                .IsUnicode();

            builder
                .Property(s => s.PhoneNumber)
                .HasMaxLength(10)
                .IsUnicode(false)
                .IsRequired(false);

            builder
                .Property(s => s.RegisteredOn)
                .IsRequired();

            builder
                .Property(s => s.Birthday)
                .IsRequired(false);

            // Relationships
            builder
                .HasMany(s => s.StudentCourses)
                .WithOne(sc => sc.Student)
                .HasForeignKey(sc => sc.StudentId);
        }
    }
}
