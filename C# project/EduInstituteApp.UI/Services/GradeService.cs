using EduInstituteApp.UI.Exceptions;
using EduInstituteApp.UI.Interfaces;

namespace EduInstituteApp.UI.Services
{
    public class GradeService : IGradingService
    {
        private readonly ExcelDataService _excelService;

        public GradeService(ExcelDataService excelService)
        {
            _excelService = excelService;
        }

        public void RecordGrade(string courseId, string studentId, double score)
        {
            if (score < 0 || score > 100)
            {
                throw new GradeException("Score must be between 0 and 100");
            }
            _excelService.SaveGrade(courseId, studentId, score);
        }

        public double GetGrade(string courseId, string studentId)
        {
            var grade = _excelService.GetGrade(courseId, studentId);
            if (grade == null)
            {
                throw new GradeException("Grade not found for student in course");
            }
            return grade.Value;
        }
    }
}
