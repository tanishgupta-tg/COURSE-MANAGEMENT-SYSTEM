using System;
using System.Collections.Generic;
using EduInstituteApp.UI.Enums;

namespace EduInstituteApp.UI.Models
{
    public class Course
    {
        public static int TotalCourses { get; private set; }

        public string Id { get; set; }
        public string Name { get; set; }
        public CourseCategory Category { get; set; }
        public string? InstructorId { get; set; }
        public string? InstructorName { get; set; }
        public List<string> EnrolledStudentIds { get; }

        public Course()
        {
            Id = Guid.NewGuid().ToString();
            Name = string.Empty;
            EnrolledStudentIds = new List<string>();
            TotalCourses++;
        }
    }
}
