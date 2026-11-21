using System;
using System.Collections.Generic;
using WinFormsApp1.Models;
using WinFormsApp1.Repositories.Interfaces;

namespace WinFormsApp1.Repositories.Stubs
{
    public class FacultyRepositoryStub : IFacultyRepository
    {
        public IEnumerable<Faculty> GetAll() => throw new NotImplementedException();
        public Faculty? GetById(int id) => throw new NotImplementedException();
        public void Add(Faculty faculty) => throw new NotImplementedException();
        public void Update(Faculty faculty) => throw new NotImplementedException();
        public void Delete(int id) => throw new NotImplementedException();
    }
}