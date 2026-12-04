using System.Collections.Generic;
using System.Linq;
using WinFormsApp1.Data;
using WinFormsApp1.Models;
using WinFormsApp1.Repositories.Interfaces;

namespace WinFormsApp1.Repositories.DataBase
{
    public class FacultyRepository : IFacultyRepository
    {
        private readonly AppDbContext _context;
        public FacultyRepository(AppDbContext context) { _context = context; }

        public IEnumerable<Faculty> GetAll() => _context.Faculties.ToList();
        public Faculty? GetById(int id) => _context.Faculties.FirstOrDefault(f => f.Id == id);
        public void Add(Faculty faculty) { _context.Faculties.Add(faculty); _context.SaveChanges(); }
        public void Update(Faculty faculty) { _context.Faculties.Update(faculty); _context.SaveChanges(); }
        public void Delete(int id) { var f = GetById(id); if (f != null) { _context.Faculties.Remove(f); _context.SaveChanges(); } }
    }
}