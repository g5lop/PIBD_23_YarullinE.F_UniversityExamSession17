using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using WinFormsApp1.Data;
using WinFormsApp1.Models;
using WinFormsApp1.Repositories.Interfaces;

namespace WinFormsApp1.Repositories.Database
{
    public class ExamResultRepository : IExamResultRepository
    {
        private readonly AppDbContext _context;
        private readonly ILogger<ExamResultRepository> _logger;

        public ExamResultRepository(AppDbContext context, ILogger<ExamResultRepository> logger)
        {
            _context = context;
            _logger = logger;
        }

        public IEnumerable<ExamResult> GetAll() => _context.ExamResults.AsNoTracking().ToList();

        public void Add(ExamResult result)
        {
            using var transaction = _context.Database.BeginTransaction();
            try
            {
                _context.ExamResults.Add(result);
                _context.SaveChanges();
                transaction.Commit();
                _logger.LogInformation("Добавлена оценка: Студент ID {StudentId}, Дисциплина ID {DisciplineId}, Оценка: {Grade}, Дата: {Date}",
                    result.StudentId, result.DisciplineId, result.Grade, result.ExamDate);
            }
            catch (Exception ex)
            {
                transaction.Rollback();
                _logger.LogError(ex, "Ошибка при добавлении оценки для студента ID {StudentId}", result.StudentId);
                throw;
            }
        }

        public IEnumerable<ExamResultDto> GetAllForDisplay()
        {
            return _context.ExamResults
                .AsNoTracking()
                .Include(e => e.Student)
                .Include(e => e.Discipline)
                .Select(e => new ExamResultDto
                {
                    StudentName = e.Student != null ? e.Student.FullName : "Неизвестно",
                    GroupName = e.Student != null
                        ? _context.StudentGroups.Where(g => g.Id == e.Student.GroupId).Select(g => g.GroupNumber).FirstOrDefault() ?? "—"
                        : "—",
                    DisciplineName = e.Discipline != null ? e.Discipline.Name : "Неизвестно",
                    GradeText = e.Grade.ToString(),
                    ExamDate = e.ExamDate
                }).ToList();
        }

        public IEnumerable<ExamResultDto> GetByPeriod(int disciplineId, DateTime from, DateTime to)
        {
            _logger.LogInformation("Выборка результатов за период с {From} по {To} по дисциплине ID {DisciplineId}",
                from, to, disciplineId);

            return _context.ExamResults
                .AsNoTracking()
                .Include(e => e.Student)
                .Include(e => e.Discipline)
                .Where(e => e.DisciplineId == disciplineId
                         && e.ExamDate >= from
                         && e.ExamDate <= to)
                .Select(e => new ExamResultDto
                {
                    StudentName = e.Student != null ? e.Student.FullName : "Неизвестно",
                    GroupName = e.Student != null
                        ? _context.StudentGroups.Where(g => g.Id == e.Student.GroupId).Select(g => g.GroupNumber).FirstOrDefault() ?? "—"
                        : "—",
                    DisciplineName = e.Discipline != null ? e.Discipline.Name : "Неизвестно",
                    GradeText = e.Grade.ToString(),
                    ExamDate = e.ExamDate
                })
                .ToList();
        }
    }
}