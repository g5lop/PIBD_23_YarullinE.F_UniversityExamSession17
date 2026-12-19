using System;
using System.Collections.Generic;
using System.Linq;
using WinFormsApp1.Builders;
using WinFormsApp1.Repositories.Interfaces;

namespace WinFormsApp1.Reports
{
    public class ExamReport
    {
        private readonly IExamResultRepository _examResultRepository;
        private readonly IDisciplineRepository _disciplineRepository;

        public string LastError { get; private set; } = string.Empty;  // ← ЭТО СВОЙСТВО ДОБАВЛЕНО

        public ExamReport(IExamResultRepository examResultRepository, IDisciplineRepository disciplineRepository)
        {
            _examResultRepository = examResultRepository ?? throw new ArgumentNullException(nameof(examResultRepository));
            _disciplineRepository = disciplineRepository ?? throw new ArgumentNullException(nameof(disciplineRepository));
        }

        public bool CreateTable(string filePath, int disciplineId, DateTime startDate, DateTime endDate)
        {
            try
            {
                var disciplineName = _disciplineRepository.GetAll()
                    .FirstOrDefault(d => d.Id == disciplineId)?.Name ?? "—";

                new ExcelBuilder(filePath)
                    .AddHeader("Ведомость по дисциплине", 0, 4)
                    .AddParagraph($"{disciplineName} за период с {startDate:dd.MM.yyyy} по {endDate:dd.MM.yyyy}", 0)
                    .AddTable(new[] { 25, 12, 10, 12 }, GetData(disciplineId, startDate, endDate))
                    .Build();
                return true;
            }
            catch (Exception ex)
            {
                LastError = ex.ToString();  // ← ловим текст ошибки
                return false;
            }
        }

        private List<string[]> GetData(int disciplineId, DateTime startDate, DateTime endDate)
        {
            var rows = _examResultRepository.GetByPeriod(disciplineId, startDate, endDate)
                .OrderBy(x => x.GroupName)
                .ThenBy(x => x.StudentName)
                .ToList();

            var result = new List<string[]>
            {
                new[] { "ФИО студента", "Группа", "Оценка", "Дата" }
            };

            result.AddRange(rows.Select(r => new[]
            {
                r.StudentName,
                r.GroupName,
                GradeToText(r.GradeText),
                r.ExamDate.ToString("dd.MM.yyyy")
            }));

            double avg = 0;
            int count = 0;
            foreach (var r in rows)
            {
                var g = GradeToNumber(r.GradeText);
                if (g > 0) { avg += g; count++; }
            }
            avg = count > 0 ? avg / count : 0;

            result.Add(new[] { $"Всего записей: {rows.Count}", "", $"Средний балл: {avg:F2}", "" });
            return result;
        }

        private static string GradeToText(string grade) => grade switch
        {
            "Excellent" => "Отлично",
            "Good" => "Хорошо",
            "Satisfactory" => "Удовл.",      
            "Fair" => "Удовл.",              
            "Poor" => "Неудовл.",
            _ => grade
        };

        private static int GradeToNumber(string grade) => grade switch
        {
            "Excellent" => 5,
            "Good" => 4,
            "Satisfactory" => 3,             
            "Fair" => 3,                  
            "Poor" => 2,
            _ => 0
        };
    }
}