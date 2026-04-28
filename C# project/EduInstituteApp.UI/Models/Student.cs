using System.Collections.Generic;
using EduInstituteApp.UI.Enums;

namespace EduInstituteApp.UI.Models
{
    public class Student : User
    {
        public static int TotalStudents { get; private set; }

        public double Gpa { get; set; }
        public List<string> EnrolledCourseIds { get; }

        public Student()
        {
            Role = UserRole.Student;
            EnrolledCourseIds = new List<string>();
            TotalStudents++;
        }

        public static bool operator >(Student a, Student b) => a.Gpa > b.Gpa;
        public static bool operator <(Student a, Student b) => a.Gpa < b.Gpa;
        public static bool operator >=(Student a, Student b) => a.Gpa >= b.Gpa;
        public static bool operator <=(Student a, Student b) => a.Gpa <= b.Gpa;
    }
}

