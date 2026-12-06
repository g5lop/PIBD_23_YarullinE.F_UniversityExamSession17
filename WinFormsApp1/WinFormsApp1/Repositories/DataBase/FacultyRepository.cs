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
    public class FacultyRepository : IFacultyRepository
    {
        private readonly AppDbContext _context;
        private readonly ILogger<FacultyRepository> _logger;

        public FacultyRepository(AppDbContext context, ILogger<FacultyRepository> logger)
        {
            _context = context;
            _logger = logger;
        }

        public IEnumerable<Faculty> GetAll() => _context.Faculties.AsNoTracking().ToList();

        public Faculty? GetById(int id) => _context.Faculties.AsNoTracking().FirstOrDefault(f => f.Id == id);

        public void Add(Faculty faculty)
        {
            _context.Faculties.Add(faculty);
            _context.SaveChanges();
            _logger.LogInformation("Добавлен факультет: {Name} (ID: {Id})", faculty.Name, faculty.Id);
        }

        public void Update(Faculty faculty)
        {
            _context.Faculties.Update(faculty);
            _context.SaveChanges();
            _logger.LogInformation("Обновлен факультет: {Name} (ID: {Id})", faculty.Name, faculty.Id);
        }

        public void Delete(int id)
        {
            var faculty = _context.Faculties.Find(id);
            if (faculty != null)
            {
                _context.Faculties.Remove(faculty);
                _context.SaveChanges();
                _logger.LogInformation("Удален факультет: {Name} (ID: {Id})", faculty.Name, faculty.Id);
            }
        }
    }
}