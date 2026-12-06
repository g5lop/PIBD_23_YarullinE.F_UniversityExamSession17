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
    public class StudentGroupRepository : IStudentGroupRepository
    {
        private readonly AppDbContext _context;
        private readonly ILogger<StudentGroupRepository> _logger;

        public StudentGroupRepository(AppDbContext context, ILogger<StudentGroupRepository> logger)
        {
            _context = context;
            _logger = logger;
        }

        public IEnumerable<StudentGroup> GetAll() => _context.StudentGroups.AsNoTracking().ToList();

        public StudentGroup? GetById(int id) => _context.StudentGroups.AsNoTracking().FirstOrDefault(g => g.Id == id);

        public void Add(StudentGroup group)
        {
            _context.StudentGroups.Add(group);
            _context.SaveChanges();
            _logger.LogInformation("Добавлена группа: {GroupNumber} (ID: {Id})", group.GroupNumber, group.Id);
        }

        public void Update(StudentGroup group)
        {
            _context.StudentGroups.Update(group);
            _context.SaveChanges();
            _logger.LogInformation("Обновлена группа: {GroupNumber} (ID: {Id})", group.GroupNumber, group.Id);
        }

        public void Delete(int id)
        {
            var group = _context.StudentGroups.Find(id);
            if (group != null)
            {
                _context.StudentGroups.Remove(group);
                _context.SaveChanges();
                _logger.LogInformation("Удалена группа: {GroupNumber} (ID: {Id})", group.GroupNumber, group.Id);
            }
        }
    }
}