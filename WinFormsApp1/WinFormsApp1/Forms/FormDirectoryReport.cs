using Autofac;
using System;
using System.Windows.Forms;
using WinFormsApp1.Reports;
using WinFormsApp1.Repositories.Interfaces;

namespace WinFormsApp1.Forms
{
    public partial class FormDirectoryReport : Form
    {
        private readonly IComponentContext _container;

        public FormDirectoryReport()
        {
            InitializeComponent();
        }

        public FormDirectoryReport(IComponentContext container) : this()
        {
            _container = container ?? throw new ArgumentNullException(nameof(container));
        }

        private void btnCreateReport_Click(object sender, EventArgs e)
        {
            try
            {
                if (!checkBoxFaculties.Checked && !checkBoxGroups.Checked && !checkBoxDisciplines.Checked)
                {
                    MessageBox.Show("Выберите хотя бы один справочник!", "Ошибка",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                using var sfd = new SaveFileDialog
                {
                    Filter = "Word Documents (*.docx)|*.docx",
                    Title = "Сохранить отчёт по справочникам"
                };

                if (sfd.ShowDialog() != DialogResult.OK)
                    return;

                var facultyRepo = _container.Resolve<IFacultyRepository>();
                var groupRepo = _container.Resolve<IStudentGroupRepository>();
                var disciplineRepo = _container.Resolve<IDisciplineRepository>();

                var report = new DirectoryReport(facultyRepo, groupRepo, disciplineRepo);
                bool success = report.CreateReport(
                    sfd.FileName,
                    checkBoxFaculties.Checked,
                    checkBoxGroups.Checked,
                    checkBoxDisciplines.Checked
                );

                if (success)
                    MessageBox.Show("Отчёт успешно сформирован!", "Готово",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                else
                    MessageBox.Show("При формировании отчёта возникли ошибки.", "Ошибка",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }


    }
}