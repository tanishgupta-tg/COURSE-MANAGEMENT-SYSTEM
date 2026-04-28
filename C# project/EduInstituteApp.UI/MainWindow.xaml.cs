using System;
using System.Collections.ObjectModel;
using System.Globalization;
using System.Linq;
using System.Windows;
using EduInstituteApp.UI.Enums;
using EduInstituteApp.UI.Models;
using EduInstituteApp.UI.Services;
using EduInstituteApp.UI.ViewModels;

namespace EduInstituteApp.UI;

public partial class MainWindow : Window
{
    private readonly MainViewModel _vm;

    public MainWindow(User loggedIn)
    {
        InitializeComponent();

        // Use project folder for Excel file - it will be in the project root
        var excelService = new ExcelDataService();

        // Load all data from Excel
        var data = DataSeeder.LoadFromExcel(excelService);

        // Initialize default data only if Excel file was just created (empty)
        DataSeeder.InitializeDefaultDataIfNeeded(data.courses, data.students, excelService);

        // Create services with Excel backend
        var enrollmentService = new EnrollmentService(excelService, data.courses, data.students);
        var gradeService = new GradeService(excelService);

        _vm = new MainViewModel(
            new ObservableCollection<Course>(data.courses),
            new ObservableCollection<Student>(data.students),
            new ObservableCollection<Instructor>(data.instructors),
            enrollmentService,
            gradeService);

        DataContext = _vm;
    }

    private void OnCategoryChanged(object sender, System.Windows.Controls.SelectionChangedEventArgs e)
    {
        var selectedContent = (CategoryCombo.SelectedItem as System.Windows.Controls.ComboBoxItem)?.Content?.ToString();
        _vm.SelectedCategory = selectedContent switch
        {
            "Science" => CourseCategory.Science,
            "Arts" => CourseCategory.Arts,
            "Commerce" => CourseCategory.Commerce,
            "Technology" => CourseCategory.Technology,
            _ => null
        };
    }

    private void OnCourseSelected(object sender, System.Windows.Controls.SelectionChangedEventArgs e)
    {
        // Selection is handled by SelectedItem binding
    }

    private void OnEnrollSelected(object sender, RoutedEventArgs e)
    {
        if (!ValidateStudentAndCourseSelection())
            return;

        _vm.EnrollCommand.Execute((_vm.SelectedStudent, _vm.SelectedCourse));
        ShowMessage("Enrolled.");
    }

    private void OnUnenrollSelected(object sender, RoutedEventArgs e)
    {
        if (!ValidateStudentAndCourseSelection())
            return;

        _vm.UnenrollCommand.Execute((_vm.SelectedStudent, _vm.SelectedCourse));
        ShowMessage("Unenrolled.");
        _vm.RefreshStudentEnrollments();
    }

    private void OnEnrollFromEnrollmentTab(object sender, RoutedEventArgs e)
    {
        if (_vm.SelectedStudent == null)
        {
            ShowMessage("Select a student first.");
            return;
        }

        if (_vm.SelectedCourse == null)
        {
            ShowMessage("Select a course from the list above.");
            return;
        }

        _vm.EnrollCommand.Execute((_vm.SelectedStudent, _vm.SelectedCourse));
        ShowMessage("Enrolled.");
        _vm.RefreshStudentEnrollments();
    }

    private void OnUnenrollFromEnrollmentTab(object sender, RoutedEventArgs e)
    {
        if (_vm.SelectedStudent == null || _vm.SelectedEnrollmentItem == null)
            return;

        var course = FindCourseById(_vm.SelectedEnrollmentItem.CourseId);
        if (course == null)
            return;

        _vm.UnenrollCommand.Execute((_vm.SelectedStudent, course));
        ShowMessage("Unenrolled.");
        _vm.RefreshStudentEnrollments();
    }

    private Course? FindCourseById(string id)
    {
        return _vm.Courses.FirstOrDefault(c => c.Id == id);
    }

    private void OnEnrollFromPicker(object sender, RoutedEventArgs e)
    {
        if (_vm.SelectedStudent == null)
        {
            ShowMessage("Select a student first.");
            return;
        }

        if (_vm.SelectedCourse == null)
        {
            ShowMessage("Pick a course to enroll.");
            return;
        }

        _vm.EnrollCommand.Execute((_vm.SelectedStudent, _vm.SelectedCourse));
        ShowMessage("Enrolled.");
        _vm.RefreshStudentEnrollments();
    }

    private void OnEnrollmentSelectionChanged(object sender, System.Windows.Controls.SelectionChangedEventArgs e)
    {
        // Selection is handled by SelectedItem binding
    }

    private void OnEnrollmentCellEditEnding(object sender, System.Windows.Controls.DataGridCellEditEndingEventArgs e)
    {
        if (e.Column.Header?.ToString() == "Grade" && _vm.SelectedStudent != null && _vm.SelectedEnrollmentItem != null)
        {
            if (e.EditingElement is System.Windows.Controls.TextBox tb)
            {
                if (double.TryParse(tb.Text, NumberStyles.Number, CultureInfo.InvariantCulture, out double score))
                {
                    _vm.AssignGradeCommand.Execute((_vm.SelectedEnrollmentItem.CourseId, _vm.SelectedStudent.Id, score));
                }
                else
                {
                    ShowMessage("Invalid grade. Enter a number (0-100).");
                }
            }
        }
    }

    private bool ValidateStudentAndCourseSelection()
    {
        if (_vm.SelectedStudent != null && _vm.SelectedCourse != null)
            return true;

        ShowMessage("Select a student and a course first.");
        return false;
    }

    private static void ShowMessage(string message)
    {
        MessageBox.Show(message);
    }
}