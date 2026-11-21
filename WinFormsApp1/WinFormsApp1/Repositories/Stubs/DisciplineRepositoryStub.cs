using System;
using System.Collections.Generic;
using WinFormsApp1.Models;
using WinFormsApp1.Repositories.Interfaces;

namespace WinFormsApp1.Repositories.Stubs
{
    public class DisciplineRepositoryStub : IDisciplineRepository
    {
        public IEnumerable<Discipline> GetAll() => throw new NotImplementedException();
        public Discipline? GetById(int id) => throw new NotImplementedException();
        public void Add(Discipline discipline) => throw new NotImplementedException();
        public void Update(Discipline discipline) => throw new NotImplementedException();
        public void Delete(int id) => throw new NotImplementedException();
    }
}