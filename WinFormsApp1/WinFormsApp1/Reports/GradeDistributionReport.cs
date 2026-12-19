using System;
using System.Collections.Generic;
using System.Linq;
using WinFormsApp1.Builders;
using WinFormsApp1.Repositories.Interfaces;

namespace WinFormsApp1.Reports
{
    public class GradeDistributionReport
    {
        private readonly IExamResultRepository _examResultRepository;
        private readonly IDisciplineRepository _disciplineRepository;

        public string LastError { get; private set; } = string.Empty;

        public GradeDistributionReport(
            IExamResultRepository examResultRepository,
            IDisciplineRepository disciplineRepository)
        {
            _examResultRepository = examResultRepository ?? throw new ArgumentNullException(nameof(examResultRepository));
            _disciplineRepository = disciplineRepository ?? throw new ArgumentNullException(nameof(disciplineRepository));
        }

        public bool CreateChart(string filePath, int disciplineId, DateTime date)
        {
            try
            {
                var disciplineName = _disciplineRepository.GetAll()
                    .FirstOrDefault(d => d.Id == disciplineId)?.Name ?? "—";

                new PdfBuilder(filePath)
                    .AddHeader("Распределение оценок по дисциплине")
                    .AddPieChart($"{disciplineName} на {date:dd.MM.yyyy}", GetData(disciplineId, date))
                    .Build();
                return true;
            }
            catch (Exception ex)
            {
                LastError = ex.ToString();
                return false;
            }
        }

        private List<(string Caption, double Value)> GetData(int disciplineId, DateTime date)
        {
            return _examResultRepository
                .GetByPeriod(disciplineId, date.Date, date.Date.AddDays(1).AddSeconds(-1))
                .GroupBy(x => x.GradeText)
                .Select(g => (Caption: GradeToText(g.Key), Value: (double)g.Count()))
                .ToList();
        }

        private static string GradeToText(string grade) => grade switch
        {
            "Excellent" => "Отлично",
            "Good" => "Хорошо",
            "Satisfactory" or "Fair" => "Удовлетворительно",
            "Unsatisfactory" or "Poor" => "Неудовлетворительно",
            _ => grade
        };
    }
}
