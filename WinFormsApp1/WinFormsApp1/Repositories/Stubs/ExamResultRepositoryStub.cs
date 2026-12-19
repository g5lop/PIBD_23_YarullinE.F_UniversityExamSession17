using System;
using System.Collections.Generic;
using System.Linq;
using WinFormsApp1.Models;
using WinFormsApp1.Repositories.Interfaces;

namespace WinFormsApp1.Repositories.Stubs
{
    public class ExamResultRepositoryStub : IExamResultRepository
    {
        private readonly List<ExamResult> _results = new List<ExamResult>();
        private int _currentId = 1;
        private readonly IStudentRepository _studentRepo;
        private readonly IDisciplineRepository _disciplineRepo;
        private readonly IStudentGroupRepository _groupRepo;

        public ExamResultRepositoryStub(
            IStudentRepository studentRepo,
            IDisciplineRepository disciplineRepo,
            IStudentGroupRepository groupRepo)
        {
            _studentRepo = studentRepo;
            _disciplineRepo = disciplineRepo;
            _groupRepo = groupRepo;
        }

        public IEnumerable<ExamResult> GetAll() => _results;

        public void Add(ExamResult result)
        {
            var newResult = ExamResult.Create(_currentId++, result.StudentId, result.DisciplineId, result.Grade);
            _results.Add(newResult);
        }

        public IEnumerable<ExamResultDto> GetAllForDisplay()
        {
            return BuildDtoList(_results);
        }

        public IEnumerable<ExamResultDto> GetByPeriod(int disciplineId, DateTime from, DateTime to)
        {
            var disciplineName = _disciplineRepo.GetAll()
                .FirstOrDefault(d => d.Id == disciplineId)?.Name;

            return BuildDtoList(_results)
                .Where(x => x.DisciplineName == disciplineName
                         && x.ExamDate >= from
                         && x.ExamDate <= to)
                .ToList();
        }

        private List<ExamResultDto> BuildDtoList(IEnumerable<ExamResult> results)
        {
            var students = _studentRepo.GetAll().ToList();
            var disciplines = _disciplineRepo.GetAll().ToList();
            var groups = _groupRepo.GetAll().ToList();

            return (from res in results
                    join st in students on res.StudentId equals st.Id
                    join disc in disciplines on res.DisciplineId equals disc.Id
                    join gr in groups on st.GroupId equals gr.Id into gjoin
                    from gr in gjoin.DefaultIfEmpty()
                    select new ExamResultDto
                    {
                        StudentName = st.FullName,
                        GroupName = gr?.GroupNumber ?? "—",
                        DisciplineName = disc.Name,
                        GradeText = res.Grade.ToString(),
                        ExamDate = res.ExamDate
                    }).ToList();
        }
    }
}