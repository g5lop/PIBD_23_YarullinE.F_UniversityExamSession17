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
    public class StudentRepository : IStudentRepository
    {
        private readonly AppDbContext _context;
        private readonly ILogger<StudentRepository> _logger;

        public StudentRepository(AppDbContext context, ILogger<StudentRepository> logger)
        {
            _context = context;
            _logger = logger;
        }

        public IEnumerable<Student> GetAll() => _context.Students.AsNoTracking().ToList();

        public void Add(Student student)
        {
            _context.Students.Add(student);
            _context.SaveChanges();
            _logger.LogInformation("Добавлен студент: {FullName}, Средний балл: {AverageScore} (ID: {Id})", student.FullName, student.AverageScore, student.Id);
        }
    }
}