using System.Collections.Generic;
using System.Linq;
using WinFormsApp1.Data;
using WinFormsApp1.Models;
using WinFormsApp1.Repositories.Interfaces;

namespace WinFormsApp1.Repositories.Database
{
    public class StudentRepository : IStudentRepository
    {
        private readonly AppDbContext _context;
        public StudentRepository(AppDbContext context) { _context = context; }

        public IEnumerable<Student> GetAll() => _context.Students.ToList();
        public void Add(Student student) { _context.Students.Add(student); _context.SaveChanges(); }
    }
}