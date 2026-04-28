using System;
using System.Collections.Generic;
using System.Linq;
using ClosedXML.Excel;
using EduInstituteApp.UI.Models;

namespace EduInstituteApp.UI.Services
{
    public static class DataSeeder
    {
        public static (List<Course> courses, List<Student> students, List<Instructor> instructors) LoadFromExcel(ExcelDataService excelService)
        {
            // Load base data first (without enrollments)
            var courses = excelService.LoadCourses();
            var students = excelService.LoadStudents();
            var instructors = excelService.LoadInstructors();

            // Then load enrollments from all sources in Excel and sync them
            excelService.LoadEnrollmentsFromExcel(courses, students);
            
            // Ensure enrollments are saved consistently after loading
            excelService.SaveEnrollments(courses, students);

            return (courses, students, instructors);
        }

        public static void InitializeDefaultDataIfNeeded(List<Course> courses, List<Student> students, ExcelDataService excelService)
        {
            // Only seed if Excel file was just created (has no enrollments/grades)
            bool hasEnrollments = false;
            bool hasGrades = false;

            using var workbook = new XLWorkbook(excelService.ExcelFilePath);
            
            var enrollmentsSheet = workbook.Worksheet("Enrollments");
            if (enrollmentsSheet.LastRowUsed() != null && enrollmentsSheet.LastRowUsed().RowNumber() > 1)
            {
                hasEnrollments = true;
            }

            var gradesSheet = workbook.Worksheet("Grades");
            if (gradesSheet.LastRowUsed() != null && gradesSheet.LastRowUsed().RowNumber() > 1)
            {
                hasGrades = true;
            }

            // Seed enrollments if missing
            if (!hasEnrollments && courses.Count > 0 && students.Count > 0)
            {
                const int minEnrollments = 5;
                const int maxEnrollments = 6;
                const int randomSeed = 12345;
                var random = new Random(randomSeed);

                foreach (var student in students)
                {
                    int targetEnrollments = random.Next(minEnrollments, maxEnrollments + 1);
                    var shuffledCourses = courses.OrderBy(_ => random.Next()).ToList();

                    foreach (var course in shuffledCourses)
                    {
                        if (student.EnrolledCourseIds.Count >= targetEnrollments)
                            break;

                        if (!course.EnrolledStudentIds.Contains(student.Id))
                        {
                            course.EnrolledStudentIds.Add(student.Id);
                            student.EnrolledCourseIds.Add(course.Id);
                        }
                    }
                }

                excelService.SaveEnrollments(courses, students);
            }

            // Seed grades for enrolled students if missing
            if (!hasGrades)
            {
                const double minScore = 60.0;
                const double maxScoreRange = 40.0;

                foreach (var course in courses)
                {
                    foreach (var student in students)
                    {
                        if (!course.EnrolledStudentIds.Contains(student.Id))
                            continue;

                        var existingGrade = excelService.GetGrade(course.Id, student.Id);
                        if (existingGrade == null)
                        {
                            int seed = (course.Id + student.Id).GetHashCode();
                            var random = new Random(seed);
                            double score = minScore + random.NextDouble() * maxScoreRange;
                            excelService.SaveGrade(course.Id, student.Id, Math.Round(score, 1));
                        }
                    }
                }
            }
        }
    }
}
