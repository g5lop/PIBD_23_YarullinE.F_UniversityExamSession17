using System.Collections.Generic;
using System.Linq;
using WinFormsApp1.Data;
using WinFormsApp1.Models;
using WinFormsApp1.Repositories.Interfaces;

namespace WinFormsApp1.Repositories.Database
{
    public class StudentGroupRepository : IStudentGroupRepository
    {
        private readonly AppDbContext _context;

        public StudentGroupRepository(AppDbContext context)
        {
            _context = context;
        }

        public IEnumerable<StudentGroup> GetAll() => _context.StudentGroups.ToList();

        public StudentGroup? GetById(int id) => _context.StudentGroups.FirstOrDefault(g => g.Id == id);

        public void Add(StudentGroup group)
        {
            _context.StudentGroups.Add(group);
            _context.SaveChanges();
        }

        public void Update(StudentGroup group)
        {
            _context.StudentGroups.Update(group);
            _context.SaveChanges();
        }

        public void Delete(int id)
        {
            var group = GetById(id);
            if (group != null)
            {
                _context.StudentGroups.Remove(group);
                _context.SaveChanges();
            }
        }
    }
}