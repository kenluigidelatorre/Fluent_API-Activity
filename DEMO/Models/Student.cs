using System;
using System.Collections.Generic;

namespace DEMO.Models
{
    public class Student
    {
        public Guid StudentId { get; set; }
        public int StudentNumber { get; set; }
        public string FirstName { get; set; } = string.Empty;
        public string MiddleName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public string Gender { get; set; } = string.Empty;
        public DateTime DateOfBirth { get; set; }
        public string Email { get; set; } = string.Empty;

    }
}