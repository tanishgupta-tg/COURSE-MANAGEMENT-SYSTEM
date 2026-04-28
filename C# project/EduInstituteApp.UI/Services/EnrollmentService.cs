using System.Collections.Generic;
using EduInstituteApp.UI.Exceptions;
using EduInstituteApp.UI.Models;

namespace EduInstituteApp.UI.Services
{
    public class EnrollmentService
    {
        private readonly ExcelDataService _excelService;
        private readonly List<Course> _courses;
        private readonly List<Student> _students;

        public EnrollmentService(ExcelDataService excelService, List<Course> courses, List<Student> students)
        {
            _excelService = excelService;
            _courses = courses;
            _students = students;
        }

        public void LoadExistingEnrollments(IEnumerable<Course> courses, IEnumerable<Student> students)
        {
            _excelService.LoadEnrollmentsFromExcel(_courses, _students);
        }

        public void Enroll(Student student, Course course)
        {
            if (student == null || course == null)
            {
                throw new EnrollmentException("Student or Course is null");
            }

            if (course.EnrolledStudentIds.Contains(student.Id))
            {
                throw new EnrollmentException("Student already enrolled in course");
            }

            course.EnrolledStudentIds.Add(student.Id);
            student.EnrolledCourseIds.Add(course.Id);
            _excelService.SaveEnrollments(_courses, _students);
        }

        public void Unenroll(Student student, Course course)
        {
            if (!course.EnrolledStudentIds.Remove(student.Id) || !student.EnrolledCourseIds.Remove(course.Id))
            {
                throw new EnrollmentException("Enrollment record not found");
            }
            _excelService.SaveEnrollments(_courses, _students);
        }
    }
}
