using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.EntityFrameworkCore;
using WinFormsApp1.Data;
using WinFormsApp1.Models;
using WinFormsApp1.Repositories.Interfaces;

namespace WinFormsApp1.Repositories.Database
{
    public class ExamResultRepository : IExamResultRepository
    {
        private readonly AppDbContext _context;

        public ExamResultRepository(AppDbContext context)
        {
            _context = context;
        }

        public IEnumerable<ExamResult> GetAll() => _context.ExamResults.ToList();

        public void Add(ExamResult result)
        {
            using var transaction = _context.Database.BeginTransaction();
            try
            {
                _context.ExamResults.Add(result);
                _context.SaveChanges();
                transaction.Commit();
            }
            catch (Exception)
            {
                transaction.Rollback();
                throw;
            }
        }

        public IEnumerable<ExamResultDto> GetAllForDisplay()
        {
            return _context.ExamResults
                .Include(e => e.Student)
                .Include(e => e.Discipline)
                .Select(e => new ExamResultDto
                {
                    StudentName = e.Student != null ? e.Student.FullName : "Неизвестно",
                    DisciplineName = e.Discipline != null ? e.Discipline.Name : "Неизвестно",
                    GradeText = e.Grade.ToString()
                }).ToList();
        }
    }
}