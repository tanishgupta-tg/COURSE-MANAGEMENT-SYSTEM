using System;

namespace EduInstituteApp.UI.Interfaces
{
    public interface IGradingService
    {
        void RecordGrade(string courseId, string studentId, double score);
        double GetGrade(string courseId, string studentId);
    }
}

