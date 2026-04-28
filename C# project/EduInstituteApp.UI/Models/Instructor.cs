using System.Collections.Generic;
using EduInstituteApp.UI.Enums;

namespace EduInstituteApp.UI.Models
{
    public class Instructor : User
    {
        public List<string> AssignedCourseIds { get; }

        public Instructor()
        {
            Role = UserRole.Instructor;
            AssignedCourseIds = new List<string>();
        }
    }
}

