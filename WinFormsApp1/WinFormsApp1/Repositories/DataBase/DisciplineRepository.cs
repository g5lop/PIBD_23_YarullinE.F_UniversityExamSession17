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
    public class DisciplineRepository : IDisciplineRepository
    {
        private readonly AppDbContext _context;
        private readonly ILogger<DisciplineRepository> _logger;

        public DisciplineRepository(AppDbContext context, ILogger<DisciplineRepository> logger)
        {
            _context = context;
            _logger = logger;
        }

        public IEnumerable<Discipline> GetAll() => _context.Disciplines.AsNoTracking().ToList();

        public Discipline? GetById(int id) => _context.Disciplines.AsNoTracking().FirstOrDefault(d => d.Id == id);

        public void Add(Discipline discipline)
        {
            _context.Disciplines.Add(discipline);
            _context.SaveChanges();
            _logger.LogInformation("Добавлена дисциплина: {Name}, Преподаватель: {Teacher} (ID: {Id})", discipline.Name, discipline.Teacher, discipline.Id);
        }

        public void Update(Discipline discipline)
        {
            _context.Disciplines.Update(discipline);
            _context.SaveChanges();
            _logger.LogInformation("Обновлена дисциплина: {Name} (ID: {Id})", discipline.Name, discipline.Id);
        }

        public void Delete(int id)
        {
            var discipline = _context.Disciplines.Find(id);
            if (discipline != null)
            {
                _context.Disciplines.Remove(discipline);
                _context.SaveChanges();
                _logger.LogInformation("Удалена дисциплина: {Name} (ID: {Id})", discipline.Name, discipline.Id);
            }
        }
    }
}