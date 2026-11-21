using System;
using System.Collections.Generic;
using WinFormsApp1.Models;
using WinFormsApp1.Repositories.Interfaces;

namespace WinFormsApp1.Repositories.Stubs
{
    public class StudentRepositoryStub : IStudentRepository
    {
        public IEnumerable<Student> GetAll() => throw new NotImplementedException();
        public void Add(Student student) => throw new NotImplementedException();
    }
}