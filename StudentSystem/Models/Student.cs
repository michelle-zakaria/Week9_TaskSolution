using System;
using System.Collections.Generic;
using System.Text;

namespace StudentSystem.Models
{
    public class Student
    {
        public int StudentId { get; set; }
        public string Name { get; set; } = null!;
        public string PhoneNumber { get; set; } = null!;
        public DateTime RegisteredOn { get; set; }
        public DateTime? Birthday { get; set; }

        // Navigation properties
        public ICollection<StudentCourse> StudentCourses { get; set; } = new List<StudentCourse>();
        public ICollection<Homework> Homeworks { get; set; } = new List<Homework>();
    }
}
