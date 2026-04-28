using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Windows.Input;
using EduInstituteApp.UI.Enums;
using EduInstituteApp.UI.Models;
using EduInstituteApp.UI.Services;
using EduInstituteApp.UI.ViewModels;

namespace EduInstituteApp.UI.ViewModels
{
    public class MainViewModel : BaseViewModel
    {
        private readonly EnrollmentService _enrollmentService;
        private readonly GradeService _gradeService;

        public ObservableCollection<Course> Courses { get; }
        public ObservableCollection<Student> Students { get; }
        public ObservableCollection<Instructor> Instructors { get; }

        private CourseCategory? _selectedCategory;
        public CourseCategory? SelectedCategory
        {
            get => _selectedCategory;
            set { _selectedCategory = value; OnPropertyChanged(); ApplyFilter(); }
        }

        private ObservableCollection<Course> _filteredCourses;
        public ObservableCollection<Course> FilteredCourses
        {
            get => _filteredCourses;
            private set { _filteredCourses = value; OnPropertyChanged(); }
        }

        private string _searchText = string.Empty;
        public string SearchText
        {
            get => _searchText;
            set { _searchText = value; OnPropertyChanged(); ApplyFilter(); }
        }

        public int TotalStudents => Students.Count;
        public int TotalCourses => Courses.Count;
        public int TotalInstructors => Instructors.Count;

        public ICommand EnrollCommand { get; }
        public ICommand UnenrollCommand { get; }
        public ICommand AssignGradeCommand { get; }

        private Course? _selectedCourse;
        public Course? SelectedCourse
        {
            get => _selectedCourse;
            set { _selectedCourse = value; OnPropertyChanged(); OnPropertyChanged(nameof(CurrentGradeDisplay)); }
        }

        private Student? _selectedStudent;
        public Student? SelectedStudent
        {
            get => _selectedStudent;
            set { _selectedStudent = value; OnPropertyChanged(); OnPropertyChanged(nameof(CurrentGradeDisplay)); RefreshStudentEnrollments(); }
        }

        public string CurrentGradeDisplay
        {
            get
            {
                if (SelectedCourse == null || SelectedStudent == null)
                    return "Grade: -";

                try
                {
                    double grade = _gradeService.GetGrade(SelectedCourse.Id, SelectedStudent.Id);
                    return $"Grade: {grade}";
                }
                catch
                {
                    return "Grade: -";
                }
            }
        }

        private ObservableCollection<StudentEnrollmentViewItem> _selectedStudentEnrollments = new ObservableCollection<StudentEnrollmentViewItem>();
        public ObservableCollection<StudentEnrollmentViewItem> SelectedStudentEnrollments
        {
            get => _selectedStudentEnrollments;
            private set { _selectedStudentEnrollments = value; OnPropertyChanged(); }
        }

        private StudentEnrollmentViewItem? _selectedEnrollmentItem;
        public StudentEnrollmentViewItem? SelectedEnrollmentItem
        {
            get => _selectedEnrollmentItem;
            set { _selectedEnrollmentItem = value; OnPropertyChanged(); }
        }

        public MainViewModel(
            ObservableCollection<Course> courses,
            ObservableCollection<Student> students,
            ObservableCollection<Instructor> instructors,
            EnrollmentService enrollmentService,
            GradeService gradeService)
        {
            Courses = courses;
            Students = students;
            Instructors = instructors;
            _enrollmentService = enrollmentService;
            _gradeService = gradeService;

            _filteredCourses = new ObservableCollection<Course>(Courses);

            EnrollCommand = new RelayCommand(arg =>
            {
                if (arg is (Student student, Course course))
                {
                    _enrollmentService.Enroll(student, course);
                    EnsureGradeExists(course.Id, student.Id);
                    RefreshStudentEnrollments();
                    OnPropertyChanged(nameof(CurrentGradeDisplay));
                }
            });

            UnenrollCommand = new RelayCommand(arg =>
            {
                if (arg is (Student student, Course course))
                {
                    _enrollmentService.Unenroll(student, course);
                }
            });

            AssignGradeCommand = new RelayCommand(arg =>
            {
                if (arg is (string courseId, string studentId, double score))
                {
                    _gradeService.RecordGrade(courseId, studentId, score);
                    OnPropertyChanged(nameof(CurrentGradeDisplay));
                    RefreshStudentEnrollments();
                }
            });
        }

        private void ApplyFilter()
        {
            var query = SearchText?.Trim() ?? string.Empty;
            bool hasSearchQuery = !string.IsNullOrWhiteSpace(query);

            var filtered = SelectedCategory == null
                ? Courses.AsEnumerable()
                : Courses.Where(c => c.Category == SelectedCategory);

            if (hasSearchQuery)
            {
                filtered = filtered.Where(course => MatchesSearch(course, query));
            }

            FilteredCourses = new ObservableCollection<Course>(filtered);
            OnPropertyChanged(nameof(TotalStudents));
            OnPropertyChanged(nameof(TotalCourses));
            OnPropertyChanged(nameof(TotalInstructors));
        }

        private static bool MatchesSearch(Course course, string query)
        {
            return (course.Name?.Contains(query, StringComparison.OrdinalIgnoreCase) ?? false) ||
                   (course.Id?.Contains(query, StringComparison.OrdinalIgnoreCase) ?? false) ||
                   (course.InstructorName?.Contains(query, StringComparison.OrdinalIgnoreCase) ?? false) ||
                   course.Category.ToString().Contains(query, StringComparison.OrdinalIgnoreCase);
        }

        public void RefreshStudentEnrollments()
        {
            var enrollments = new ObservableCollection<StudentEnrollmentViewItem>();

            if (SelectedStudent == null)
            {
                SelectedStudentEnrollments = enrollments;
                return;
            }

            foreach (var course in Courses)
            {
                if (!course.EnrolledStudentIds.Contains(SelectedStudent.Id))
                    continue;

                string gradeText = GetGradeText(course.Id, SelectedStudent.Id);
                enrollments.Add(new StudentEnrollmentViewItem
                {
                    CourseId = course.Id,
                    CourseName = course.Name,
                    Category = course.Category.ToString(),
                    Grade = gradeText,
                    Instructor = course.InstructorName ?? string.Empty
                });
            }

            SelectedStudentEnrollments = enrollments;
        }

        private string GetGradeText(string courseId, string studentId)
        {
            try
            {
                return _gradeService.GetGrade(courseId, studentId).ToString();
            }
            catch
            {
                return "-";
            }
        }

        private void EnsureGradeExists(string courseId, string studentId)
        {
            try
            {
                _gradeService.GetGrade(courseId, studentId);
            }
            catch
            {
                _gradeService.RecordGrade(courseId, studentId, 0.0);
            }
        }
    }
}
