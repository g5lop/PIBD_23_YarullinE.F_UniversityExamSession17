using System;
using WinFormsApp1.Enums;

namespace WinFormsApp1.Models
{
    public class ExamResult
    {
        public int Id { get; internal set; }
        public int StudentId { get; internal set; }
        public int DisciplineId { get; internal set; }
        public Grade Grade { get; internal set; }
        public DateTime ExamDate { get; internal set; }  

        public Student? Student { get; internal set; }
        public Discipline? Discipline { get; internal set; }

        protected ExamResult() { }

        private ExamResult(int id, int studentId, int disciplineId, Grade grade, DateTime examDate)
        {
            Id = id;
            StudentId = studentId;
            DisciplineId = disciplineId;
            Grade = grade;
            ExamDate = examDate;
        }

        public static ExamResult Create(int id, int studentId, int disciplineId, Grade grade)
        {
            if (studentId <= 0) throw new ArgumentException("Выберите студента", nameof(studentId));
            if (disciplineId <= 0) throw new ArgumentException("Выберите дисциплину", nameof(disciplineId));
            return new ExamResult(id, studentId, disciplineId, grade, DateTime.Now);  // ← дата сама
        }
    }
}