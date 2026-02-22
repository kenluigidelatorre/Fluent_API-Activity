using System;

namespace DEMO.Models
{
    public class Enrollment
    {
        public Guid EnrollmentId { get; set; }

        public Guid StudentId { get; set; }
        public Guid CourseId { get; set; }
        public string Semester { get; set; } = string.Empty;

        public Student? Student { get; set; }
        public Course? Course { get; set; }
    }
}