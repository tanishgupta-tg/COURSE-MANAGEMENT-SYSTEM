using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using ClosedXML.Excel;
using EduInstituteApp.UI.Enums;
using EduInstituteApp.UI.Models;

namespace EduInstituteApp.UI.Services
{
    public class ExcelDataService
    {
        private readonly string _excelFilePath;
        
        /// <summary>
        /// Gets the full path to the Excel file. This file is in the project folder and can be edited externally.
        /// </summary>
        public string ExcelFilePath => _excelFilePath;
        
        private const string SheetUsers = "Users";
        private const string SheetStudents = "Students";
        private const string SheetInstructors = "Instructors";
        private const string SheetCourses = "Courses";
        private const string SheetEnrollments = "Enrollments";
        private const string SheetGrades = "Grades";

        public ExcelDataService(string? dataDirectory = null)
        {
            if (string.IsNullOrEmpty(dataDirectory))
            {
                // Get the executable location
                var exeLocation = System.Reflection.Assembly.GetExecutingAssembly().Location;
                var exeDirectory = Path.GetDirectoryName(exeLocation) ?? AppDomain.CurrentDomain.BaseDirectory;
                
                // Navigate from bin/Debug/net9.0-windows or bin/Release/net9.0-windows to project root
                var directoryInfo = new DirectoryInfo(exeDirectory);
                
                // Navigate up: net9.0-windows -> Debug/Release -> bin -> Project root
                if (directoryInfo.Name == "net9.0-windows" || directoryInfo.Name == "net8.0-windows" || directoryInfo.Name == "net7.0-windows")
                {
                    directoryInfo = directoryInfo.Parent; // Debug or Release
                }
                if (directoryInfo?.Name == "Debug" || directoryInfo?.Name == "Release")
                {
                    directoryInfo = directoryInfo.Parent; // bin
                }
                if (directoryInfo?.Name == "bin")
                {
                    directoryInfo = directoryInfo.Parent; // Project root (EduInstituteApp.UI)
                }
                
                var projectRoot = directoryInfo?.FullName ?? exeDirectory;
                var dataFolder = Path.Combine(projectRoot, "Data");
                Directory.CreateDirectory(dataFolder);
                _excelFilePath = Path.Combine(dataFolder, "EduInstituteData.xlsx");
            }
            else
            {
                Directory.CreateDirectory(dataDirectory);
                _excelFilePath = Path.Combine(dataDirectory, "EduInstituteData.xlsx");
            }
            
            InitializeExcelFile();
        }

        private void InitializeExcelFile()
        {
            if (File.Exists(_excelFilePath))
                return;

            using var workbook = new XLWorkbook();

            // Users sheet
            var usersSheet = workbook.Worksheets.Add(SheetUsers);
            usersSheet.Cell(1, 1).Value = "Id";
            usersSheet.Cell(1, 2).Value = "FullName";
            usersSheet.Cell(1, 3).Value = "Username";
            usersSheet.Cell(1, 4).Value = "Password";
            usersSheet.Cell(1, 5).Value = "Role";
            usersSheet.Row(1).Style.Font.Bold = true;

            // Default users
            usersSheet.Cell(2, 1).Value = Guid.NewGuid().ToString();
            usersSheet.Cell(2, 2).Value = "Admin";
            usersSheet.Cell(2, 3).Value = "admin";
            usersSheet.Cell(2, 4).Value = "admin123";
            usersSheet.Cell(2, 5).Value = "Admin";

            usersSheet.Cell(3, 1).Value = Guid.NewGuid().ToString();
            usersSheet.Cell(3, 2).Value = "Instructor";
            usersSheet.Cell(3, 3).Value = "instructor";
            usersSheet.Cell(3, 4).Value = "teach123";
            usersSheet.Cell(3, 5).Value = "Instructor";

            usersSheet.Cell(4, 1).Value = Guid.NewGuid().ToString();
            usersSheet.Cell(4, 2).Value = "Student";
            usersSheet.Cell(4, 3).Value = "student";
            usersSheet.Cell(4, 4).Value = "stud123";
            usersSheet.Cell(4, 5).Value = "Student";

            // Students sheet
            var studentsSheet = workbook.Worksheets.Add(SheetStudents);
            studentsSheet.Cell(1, 1).Value = "Id";
            studentsSheet.Cell(1, 2).Value = "FullName";
            studentsSheet.Cell(1, 3).Value = "Username";
            studentsSheet.Cell(1, 4).Value = "Password";
            studentsSheet.Cell(1, 5).Value = "GPA";
            studentsSheet.Cell(1, 6).Value = "EnrolledCourseIds";
            studentsSheet.Row(1).Style.Font.Bold = true;

            // Instructors sheet
            var instructorsSheet = workbook.Worksheets.Add(SheetInstructors);
            instructorsSheet.Cell(1, 1).Value = "Id";
            instructorsSheet.Cell(1, 2).Value = "FullName";
            instructorsSheet.Cell(1, 3).Value = "Username";
            instructorsSheet.Cell(1, 4).Value = "Password";
            instructorsSheet.Cell(1, 5).Value = "AssignedCourseIds";
            instructorsSheet.Row(1).Style.Font.Bold = true;

            // Default instructors
            var instructorIds = new List<string>();
            for (int i = 0; i < 4; i++)
            {
                var id = $"INS{(i + 1):000}";
                instructorIds.Add(id);
                int row = i + 2;
                instructorsSheet.Cell(row, 1).Value = id;
                instructorsSheet.Cell(row, 2).Value = new[] { "Ian Instructor", "Irene Newton", "Carlos Rivera", "Meera Gupta" }[i];
                instructorsSheet.Cell(row, 3).Value = new[] { "instructor", "irene", "carlos", "meera" }[i];
                instructorsSheet.Cell(row, 4).Value = i == 0 ? "teach123" : "teach";
                instructorsSheet.Cell(row, 5).Value = "";
            }

            // Courses sheet
            var coursesSheet = workbook.Worksheets.Add(SheetCourses);
            coursesSheet.Cell(1, 1).Value = "Id";
            coursesSheet.Cell(1, 2).Value = "Name";
            coursesSheet.Cell(1, 3).Value = "Category";
            coursesSheet.Cell(1, 4).Value = "InstructorId";
            coursesSheet.Cell(1, 5).Value = "InstructorName";
            coursesSheet.Cell(1, 6).Value = "EnrolledStudentIds";
            coursesSheet.Row(1).Style.Font.Bold = true;

            var courseData = new[]
            {
                ("SCI-001", "Physics 101", "Science", instructorIds[0], "Ian Instructor"),
                ("SCI-002", "Chemistry Basics", "Science", instructorIds[1], "Irene Newton"),
                ("SCI-003", "Biology Fundamentals", "Science", instructorIds[0], "Ian Instructor"),
                ("ART-001", "World History", "Arts", instructorIds[2], "Carlos Rivera"),
                ("ART-002", "Introduction to Philosophy", "Arts", instructorIds[2], "Carlos Rivera"),
                ("ART-003", "Creative Writing", "Arts", instructorIds[3], "Meera Gupta"),
                ("COM-001", "Accounting Basics", "Commerce", instructorIds[1], "Irene Newton"),
                ("COM-002", "Microeconomics", "Commerce", instructorIds[1], "Irene Newton"),
                ("COM-003", "Business Management", "Commerce", instructorIds[3], "Meera Gupta"),
                ("TECH-001", "Intro to C#", "Technology", instructorIds[0], "Ian Instructor"),
                ("TECH-002", "Data Structures", "Technology", instructorIds[3], "Meera Gupta"),
                ("TECH-003", "Databases 101", "Technology", instructorIds[2], "Carlos Rivera")
            };

            for (int i = 0; i < courseData.Length; i++)
            {
                int row = i + 2;
                coursesSheet.Cell(row, 1).Value = courseData[i].Item1;
                coursesSheet.Cell(row, 2).Value = courseData[i].Item2;
                coursesSheet.Cell(row, 3).Value = courseData[i].Item3;
                coursesSheet.Cell(row, 4).Value = courseData[i].Item4;
                coursesSheet.Cell(row, 5).Value = courseData[i].Item5;
                coursesSheet.Cell(row, 6).Value = "";
            }

            // Default students
            var studentData = new[]
            {
                ("Aarav Mehta", "student", "stud123", 3.6),
                ("Ishita Verma", "sasha", "pass", 3.9),
                ("Rohan Kapoor", "ben", "pass", 2.8),
                ("Priya Patel", "priya", "pass", 3.2),
                ("Liam Brown", "liam", "pass", 3.1),
                ("Olivia Davis", "olivia", "pass", 3.7),
                ("Noah Wilson", "noah", "pass", 2.9),
                ("Emma Thompson", "emma", "pass", 3.8),
                ("Arjun Sharma", "arjun", "pass", 3.4),
                ("Mia Chen", "mia", "pass", 3.5)
            };

            for (int i = 0; i < studentData.Length; i++)
            {
                int row = i + 2;
                studentsSheet.Cell(row, 1).Value = Guid.NewGuid().ToString();
                studentsSheet.Cell(row, 2).Value = studentData[i].Item1;
                studentsSheet.Cell(row, 3).Value = studentData[i].Item2;
                studentsSheet.Cell(row, 4).Value = studentData[i].Item3;
                studentsSheet.Cell(row, 5).Value = studentData[i].Item4;
                studentsSheet.Cell(row, 6).Value = "";
            }

            // Enrollments sheet
            var enrollmentsSheet = workbook.Worksheets.Add(SheetEnrollments);
            enrollmentsSheet.Cell(1, 1).Value = "CourseId";
            enrollmentsSheet.Cell(1, 2).Value = "StudentId";
            enrollmentsSheet.Row(1).Style.Font.Bold = true;

            // Grades sheet
            var gradesSheet = workbook.Worksheets.Add(SheetGrades);
            gradesSheet.Cell(1, 1).Value = "CourseId";
            gradesSheet.Cell(1, 2).Value = "StudentId";
            gradesSheet.Cell(1, 3).Value = "Score";
            gradesSheet.Row(1).Style.Font.Bold = true;

            workbook.SaveAs(_excelFilePath);
        }

        public List<User> LoadUsers()
        {
            var users = new List<User>();
            using var workbook = new XLWorkbook(_excelFilePath);
            var worksheet = workbook.Worksheet(SheetUsers);

            var lastRowUsed = worksheet.LastRowUsed();
            if (lastRowUsed == null)
                return users;

            var lastRow = lastRowUsed.RowNumber();
            for (int rowNum = 2; rowNum <= lastRow; rowNum++)
            {
                var row = worksheet.Row(rowNum);
                if (row.IsEmpty())
                    continue;

                var roleStr = row.Cell(5).GetString().Trim();
                if (!Enum.TryParse<UserRole>(roleStr, out var role))
                    continue;

                User? user = role switch
                {
                    UserRole.Student => new Student(),
                    UserRole.Instructor => new Instructor(),
                    UserRole.Admin => new Admin(),
                    _ => null
                };

                if (user == null)
                    continue;

                user.Id = row.Cell(1).GetString().Trim();
                user.FullName = row.Cell(2).GetString().Trim();
                user.Username = row.Cell(3).GetString().Trim();
                user.Password = row.Cell(4).GetString().Trim();

                users.Add(user);
            }

            return users;
        }

        public List<Student> LoadStudents()
        {
            var students = new List<Student>();
            using var workbook = new XLWorkbook(_excelFilePath);
            var worksheet = workbook.Worksheet(SheetStudents);

            if (worksheet.LastRowUsed() == null)
                return students;

            var lastRow = worksheet.LastRowUsed().RowNumber();
            for (int rowNum = 2; rowNum <= lastRow; rowNum++)
            {
                var row = worksheet.Row(rowNum);
                if (row.IsEmpty())
                    continue;

                var student = new Student
                {
                    Id = row.Cell(1).GetString().Trim(),
                    FullName = row.Cell(2).GetString().Trim(),
                    Username = row.Cell(3).GetString().Trim(),
                    Password = row.Cell(4).GetString().Trim(),
                    Gpa = row.Cell(5).GetDouble()
                };

                // Note: Enrollments are loaded separately via LoadEnrollmentsFromExcel
                // Don't load from column 6 here to avoid conflicts

                students.Add(student);
            }

            return students;
        }

        public List<Instructor> LoadInstructors()
        {
            var instructors = new List<Instructor>();
            using var workbook = new XLWorkbook(_excelFilePath);
            var worksheet = workbook.Worksheet(SheetInstructors);

            if (worksheet.LastRowUsed() == null)
                return instructors;

            var lastRow = worksheet.LastRowUsed().RowNumber();
            for (int rowNum = 2; rowNum <= lastRow; rowNum++)
            {
                var row = worksheet.Row(rowNum);
                if (row.IsEmpty())
                    continue;

                var instructor = new Instructor
                {
                    Id = row.Cell(1).GetString().Trim(),
                    FullName = row.Cell(2).GetString().Trim(),
                    Username = row.Cell(3).GetString().Trim(),
                    Password = row.Cell(4).GetString().Trim()
                };

                var courseIdsStr = row.Cell(5).GetString().Trim();
                if (!string.IsNullOrEmpty(courseIdsStr))
                {
                    instructor.AssignedCourseIds.AddRange(
                        courseIdsStr.Split(';', StringSplitOptions.RemoveEmptyEntries)
                            .Select(id => id.Trim())
                            .Where(id => !string.IsNullOrEmpty(id))
                    );
                }

                instructors.Add(instructor);
            }

            return instructors;
        }

        public List<Course> LoadCourses()
        {
            var courses = new List<Course>();
            using var workbook = new XLWorkbook(_excelFilePath);
            var worksheet = workbook.Worksheet(SheetCourses);

            if (worksheet.LastRowUsed() == null)
                return courses;

            // Load instructors to sync InstructorName if needed
            var instructors = LoadInstructors();
            var instructorDict = instructors.ToDictionary(i => i.Id, i => i.FullName);

            var lastRow = worksheet.LastRowUsed().RowNumber();
            for (int rowNum = 2; rowNum <= lastRow; rowNum++)
            {
                var row = worksheet.Row(rowNum);
                if (row.IsEmpty())
                    continue;

                var categoryStr = row.Cell(3).GetString().Trim();
                if (!Enum.TryParse<CourseCategory>(categoryStr, out var category))
                    continue;

                var instructorId = row.Cell(4).GetString().Trim();
                var instructorName = row.Cell(5).GetString().Trim();
                
                // Sync InstructorName from instructors list if empty but InstructorId exists
                if (string.IsNullOrEmpty(instructorName) && !string.IsNullOrEmpty(instructorId))
                {
                    if (instructorDict.TryGetValue(instructorId, out var name))
                    {
                        instructorName = name;
                        // Update Excel with the synced name
                        row.Cell(5).Value = instructorName;
                    }
                }

                var course = new Course
                {
                    Id = row.Cell(1).GetString().Trim(),
                    Name = row.Cell(2).GetString().Trim(),
                    Category = category,
                    InstructorId = instructorId,
                    InstructorName = instructorName
                };

                // Note: Enrollments are loaded separately via LoadEnrollmentsFromExcel
                // Don't load from column 6 here to avoid conflicts

                courses.Add(course);
            }

            // Save if we updated any instructor names
            if (worksheet.LastRowUsed() != null)
            {
                workbook.Save();
            }

            return courses;
        }

        public void SaveEnrollments(List<Course> courses, List<Student> students)
        {
            using var workbook = new XLWorkbook(_excelFilePath);
            
            // Update Enrollments sheet (primary source - one row per enrollment)
            var enrollmentsSheet = workbook.Worksheet(SheetEnrollments);
            
            // Clear existing enrollments (keep header)
            if (enrollmentsSheet.LastRowUsed() != null)
            {
                var lastRow = enrollmentsSheet.LastRowUsed().RowNumber();
                if (lastRow > 1)
                {
                    enrollmentsSheet.Rows(2, lastRow).Delete();
                }
            }

            // Write all enrollments
            int row = 2;
            foreach (var course in courses)
            {
                foreach (var studentId in course.EnrolledStudentIds)
                {
                    enrollmentsSheet.Cell(row, 1).Value = course.Id;
                    enrollmentsSheet.Cell(row, 2).Value = studentId;
                    row++;
                }
            }

            // Update Courses sheet - Column 6 (EnrolledStudentIds)
            var coursesSheet = workbook.Worksheet(SheetCourses);
            if (coursesSheet.LastRowUsed() != null)
            {
                var lastCourseRow = coursesSheet.LastRowUsed().RowNumber();
                var courseDict = courses.ToDictionary(c => c.Id, StringComparer.OrdinalIgnoreCase);
                
                for (int rowNum = 2; rowNum <= lastCourseRow; rowNum++)
                {
                    var courseRow = coursesSheet.Row(rowNum);
                    var courseId = courseRow.Cell(1).GetString().Trim();
                    
                    if (courseDict.TryGetValue(courseId, out var course))
                    {
                        courseRow.Cell(6).Value = string.Join(";", course.EnrolledStudentIds);
                    }
                    else
                    {
                        // Course not in memory list - clear its enrollments
                        courseRow.Cell(6).Value = "";
                    }
                }
            }

            // Update Students sheet - Column 6 (EnrolledCourseIds)
            var studentsSheet = workbook.Worksheet(SheetStudents);
            if (studentsSheet.LastRowUsed() != null)
            {
                var lastStudentRow = studentsSheet.LastRowUsed().RowNumber();
                var studentDict = students.ToDictionary(s => s.Id, StringComparer.OrdinalIgnoreCase);
                
                for (int rowNum = 2; rowNum <= lastStudentRow; rowNum++)
                {
                    var studentRow = studentsSheet.Row(rowNum);
                    var studentId = studentRow.Cell(1).GetString().Trim();
                    
                    if (studentDict.TryGetValue(studentId, out var student))
                    {
                        studentRow.Cell(6).Value = string.Join(";", student.EnrolledCourseIds);
                    }
                    else
                    {
                        // Student not in memory list - clear their enrollments
                        studentRow.Cell(6).Value = "";
                    }
                }
            }

            workbook.Save();
        }

        public void SaveGrade(string courseId, string studentId, double score)
        {
            using var workbook = new XLWorkbook(_excelFilePath);
            var worksheet = workbook.Worksheet(SheetGrades);

            // Check if grade exists and update, otherwise add new
            bool found = false;
            if (worksheet.LastRowUsed() != null)
            {
                var lastRow = worksheet.LastRowUsed().RowNumber();
                for (int rowNum = 2; rowNum <= lastRow; rowNum++)
                {
                    var row = worksheet.Row(rowNum);
                    if (row.Cell(1).GetString().Trim() == courseId && row.Cell(2).GetString().Trim() == studentId)
                    {
                        row.Cell(3).Value = score;
                        found = true;
                        break;
                    }
                }
            }

            if (!found)
            {
                int newRow = (worksheet.LastRowUsed()?.RowNumber() ?? 1) + 1;
                worksheet.Cell(newRow, 1).Value = courseId;
                worksheet.Cell(newRow, 2).Value = studentId;
                worksheet.Cell(newRow, 3).Value = score;
            }

            workbook.Save();
        }

        public double? GetGrade(string courseId, string studentId)
        {
            using var workbook = new XLWorkbook(_excelFilePath);
            var worksheet = workbook.Worksheet(SheetGrades);

            if (worksheet.LastRowUsed() == null)
                return null;

            var lastRow = worksheet.LastRowUsed().RowNumber();
            for (int rowNum = 2; rowNum <= lastRow; rowNum++)
            {
                var row = worksheet.Row(rowNum);
                if (row.Cell(1).GetString().Trim() == courseId && row.Cell(2).GetString().Trim() == studentId)
                {
                    if (row.Cell(3).TryGetValue(out double score))
                    {
                        return score;
                    }
                }
            }

            return null;
        }

        public void LoadEnrollmentsFromExcel(List<Course> courses, List<Student> students)
        {
            using var workbook = new XLWorkbook(_excelFilePath);
            
            var courseDict = courses.ToDictionary(c => c.Id, StringComparer.OrdinalIgnoreCase);
            var studentDict = students.ToDictionary(s => s.Id, StringComparer.OrdinalIgnoreCase);

            // First, clear all existing enrollments
            foreach (var course in courses)
            {
                course.EnrolledStudentIds.Clear();
            }
            foreach (var student in students)
            {
                student.EnrolledCourseIds.Clear();
            }

            // Load from Enrollments sheet (primary source)
            var enrollmentsWorksheet = workbook.Worksheet(SheetEnrollments);
            if (enrollmentsWorksheet.LastRowUsed() != null)
            {
                var lastRow = enrollmentsWorksheet.LastRowUsed().RowNumber();
                for (int rowNum = 2; rowNum <= lastRow; rowNum++)
                {
                    var row = enrollmentsWorksheet.Row(rowNum);
                    if (row.IsEmpty())
                        continue;

                    var courseId = row.Cell(1).GetString().Trim();
                    var studentId = row.Cell(2).GetString().Trim();

                    if (string.IsNullOrEmpty(courseId) || string.IsNullOrEmpty(studentId))
                        continue;

                    if (courseDict.TryGetValue(courseId, out var course) && studentDict.TryGetValue(studentId, out var student))
                    {
                        if (!course.EnrolledStudentIds.Contains(studentId))
                            course.EnrolledStudentIds.Add(studentId);
                        if (!student.EnrolledCourseIds.Contains(courseId))
                            student.EnrolledCourseIds.Add(courseId);
                    }
                }
            }

            // Also load from Courses sheet column 6 (EnrolledStudentIds) to catch manual edits
            var coursesSheet = workbook.Worksheet(SheetCourses);
            if (coursesSheet.LastRowUsed() != null)
            {
                var lastRow = coursesSheet.LastRowUsed().RowNumber();
                for (int rowNum = 2; rowNum <= lastRow; rowNum++)
                {
                    var row = coursesSheet.Row(rowNum);
                    if (row.IsEmpty())
                        continue;

                    var courseId = row.Cell(1).GetString().Trim();
                    if (!courseDict.TryGetValue(courseId, out var course))
                        continue;

                    var enrolledIdsStr = row.Cell(6).GetString().Trim();
                    if (!string.IsNullOrEmpty(enrolledIdsStr))
                    {
                        var enrolledIds = enrolledIdsStr.Split(';', StringSplitOptions.RemoveEmptyEntries)
                            .Select(id => id.Trim())
                            .Where(id => !string.IsNullOrEmpty(id));

                        foreach (var studentId in enrolledIds)
                        {
                            if (studentDict.TryGetValue(studentId, out var student))
                            {
                                if (!course.EnrolledStudentIds.Contains(studentId))
                                    course.EnrolledStudentIds.Add(studentId);
                                if (!student.EnrolledCourseIds.Contains(courseId))
                                    student.EnrolledCourseIds.Add(courseId);
                            }
                        }
                    }
                }
            }

            // Also load from Students sheet column 6 (EnrolledCourseIds) to catch manual edits
            var studentsSheet = workbook.Worksheet(SheetStudents);
            if (studentsSheet.LastRowUsed() != null)
            {
                var lastRow = studentsSheet.LastRowUsed().RowNumber();
                for (int rowNum = 2; rowNum <= lastRow; rowNum++)
                {
                    var row = studentsSheet.Row(rowNum);
                    if (row.IsEmpty())
                        continue;

                    var studentId = row.Cell(1).GetString().Trim();
                    if (!studentDict.TryGetValue(studentId, out var student))
                        continue;

                    var enrolledCourseIdsStr = row.Cell(6).GetString().Trim();
                    if (!string.IsNullOrEmpty(enrolledCourseIdsStr))
                    {
                        var enrolledCourseIds = enrolledCourseIdsStr.Split(';', StringSplitOptions.RemoveEmptyEntries)
                            .Select(id => id.Trim())
                            .Where(id => !string.IsNullOrEmpty(id));

                        foreach (var courseId in enrolledCourseIds)
                        {
                            if (courseDict.TryGetValue(courseId, out var course))
                            {
                                if (!course.EnrolledStudentIds.Contains(studentId))
                                    course.EnrolledStudentIds.Add(studentId);
                                if (!student.EnrolledCourseIds.Contains(courseId))
                                    student.EnrolledCourseIds.Add(courseId);
                            }
                        }
                    }
                }
            }
        }

    }
}

