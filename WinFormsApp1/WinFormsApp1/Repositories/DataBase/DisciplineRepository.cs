using System.Collections.Generic;
using System.Linq;
using WinFormsApp1.Data;
using WinFormsApp1.Models;
using WinFormsApp1.Repositories.Interfaces;

namespace WinFormsApp1.Repositories.Database
{
    public class DisciplineRepository : IDisciplineRepository
    {
        private readonly AppDbContext _context;

        public DisciplineRepository(AppDbContext context)
        {
            _context = context;
        }

        public IEnumerable<Discipline> GetAll() => _context.Disciplines.ToList();

        public Discipline? GetById(int id) => _context.Disciplines.FirstOrDefault(d => d.Id == id);

        public void Add(Discipline discipline)
        {
            _context.Disciplines.Add(discipline);
            _context.SaveChanges();
        }

        public void Update(Discipline discipline)
        {
            _context.Disciplines.Update(discipline);
            _context.SaveChanges();
        }

        public void Delete(int id)
        {
            var discipline = GetById(id);
            if (discipline != null)
            {
                _context.Disciplines.Remove(discipline);
                _context.SaveChanges();
            }
        }
    }
}