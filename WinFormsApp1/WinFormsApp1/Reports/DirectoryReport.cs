using System;
using System.Collections.Generic;
using System.Linq;
using WinFormsApp1.Builders;
using WinFormsApp1.Repositories.Interfaces;

namespace WinFormsApp1.Reports
{
    public class DirectoryReport
    {
        private readonly IFacultyRepository _facultyRepository;
        private readonly IStudentGroupRepository _groupRepository;
        private readonly IDisciplineRepository _disciplineRepository;

        public DirectoryReport(
            IFacultyRepository facultyRepository,
            IStudentGroupRepository groupRepository,
            IDisciplineRepository disciplineRepository)
        {
            _facultyRepository = facultyRepository ?? throw new ArgumentNullException(nameof(facultyRepository));
            _groupRepository = groupRepository ?? throw new ArgumentNullException(nameof(groupRepository));
            _disciplineRepository = disciplineRepository ?? throw new ArgumentNullException(nameof(disciplineRepository));
        }

        public bool CreateReport(string filePath, bool includeFaculties, bool includeGroups, bool includeDisciplines)
        {
            try
            {
                var builder = new WordBuilder(filePath);
                builder.AddTitle("Справочники университета");

                if (includeFaculties)
                {
                    builder.AddTitle("Факультеты");
                    builder.AddTable(
                        new List<string> { "ID", "Наименование факультета" },
                        _facultyRepository.GetAll()
                            .Select(f => new List<string> { f.Id.ToString(), f.Name })
                            .ToList()
                    );
                }

                if (includeGroups)
                {
                    builder.AddTitle("Студенческие группы");
                    builder.AddTable(
                        new List<string> { "ID", "Номер группы" },
                        _groupRepository.GetAll()
                            .Select(g => new List<string> { g.Id.ToString(), g.GroupNumber })
                            .ToList()
                    );
                }

                if (includeDisciplines)
                {
                    builder.AddTitle("Дисциплины");
                    builder.AddTable(
                        new List<string> { "Наименование", "Преподаватель" },
                        _disciplineRepository.GetAll()
                            .Select(d => new List<string> { d.Name, d.Teacher })
                            .ToList()
                    );
                }
                builder.Save();
                return true;
            }
            catch (Exception)
            {
                return false;
            }
        }
    }
}