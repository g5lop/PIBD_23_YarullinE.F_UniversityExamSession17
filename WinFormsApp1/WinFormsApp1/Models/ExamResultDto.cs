using System;

namespace WinFormsApp1.Models
{
    public class ExamResultDto
    {
        public string StudentName { get; set; } = string.Empty;
        public string GroupName { get; set; } = "—";
        public string DisciplineName { get; set; } = string.Empty;
        public string GradeText { get; set; } = string.Empty;
        public DateTime ExamDate { get; set; }
    }
}