using System;
using System.Collections.Generic;
using WinFormsApp1.Models;
using WinFormsApp1.Repositories.Interfaces;

namespace WinFormsApp1.Repositories.Stubs
{
    public class StudentGroupRepositoryStub : IStudentGroupRepository
    {
        public IEnumerable<StudentGroup> GetAll() => throw new NotImplementedException();
        public StudentGroup? GetById(int id) => throw new NotImplementedException();
        public void Add(StudentGroup group) => throw new NotImplementedException();
        public void Update(StudentGroup group) => throw new NotImplementedException();
        public void Delete(int id) => throw new NotImplementedException();
    }
}