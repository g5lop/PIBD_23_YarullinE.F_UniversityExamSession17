using System;
using System.Collections.Generic;
using WinFormsApp1.Models;
using WinFormsApp1.Repositories.Interfaces;

namespace WinFormsApp1.Repositories.Stubs
{
    public class ExamResultRepositoryStub : IExamResultRepository
    {
        private readonly IStudentRepository _studentRepo;
        private readonly IDisciplineRepository _disciplineRepo;

        public ExamResultRepositoryStub(IStudentRepository studentRepo, IDisciplineRepository disciplineRepo)
        {
            _studentRepo = studentRepo;
            _disciplineRepo = disciplineRepo;
        }

        public IEnumerable<ExamResult> GetAll() => throw new NotImplementedException();
        public IEnumerable<ExamResultDto> GetAllForDisplay() => throw new NotImplementedException();
        public void Add(ExamResult result) => throw new NotImplementedException();
    }
}