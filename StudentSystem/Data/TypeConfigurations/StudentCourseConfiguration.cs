using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using StudentSystem.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace StudentSystem.Data.TypeConfigurations
{
    public class StudentCourseConfiguration : BaseEntityConfiguration<StudentCourse>
    {
        protected override void ConfigureEntity(EntityTypeBuilder<StudentCourse> builder)
        {
            // Composite primary key
            builder.HasKey(sc => new { sc.StudentId, sc.CourseId });

            // Relationships
            builder.HasOne(sc => sc.Student)
                .WithMany(s => s.StudentCourses);

            builder.HasOne(sc => sc.Course)
                .WithMany(c => c.StudentCourses);
        }
    }
}
