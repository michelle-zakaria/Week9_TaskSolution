using StudentSystem.Data.Enum;
using System;
using System.Collections.Generic;
using System.Text;

namespace StudentSystem.Models
{
    public class Resource
    {
        public int ResourceId { get; set; }
        public string Name { get; set; } = null!;
        public string Url { get; set; } = null!;
        public ResourceType ResourceType { get; set; }

        // Navigation properties
        public int CourseId { get; set; }
        public Course Courses { get; set; } = null!;
    }
}
