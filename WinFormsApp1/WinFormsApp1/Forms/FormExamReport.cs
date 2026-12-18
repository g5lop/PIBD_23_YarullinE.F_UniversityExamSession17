using System;
using System.Linq;
using System.Windows.Forms;
using Autofac;
using WinFormsApp1.Repositories.Interfaces;
using WinFormsApp1.Reports;

namespace WinFormsApp1.Forms
{
    public partial class FormExamReport : Form
    {
        private readonly IComponentContext _container;

        public FormExamReport()
        {
            InitializeComponent();
        }

        public FormExamReport(IComponentContext container, IDisciplineRepository disciplineRepository) : this()
        {
            _container = container ?? throw new ArgumentNullException(nameof(container));
            if (disciplineRepository != null)
            {
                cmbDiscipline.DataSource = disciplineRepository.GetAll().ToList();
                cmbDiscipline.DisplayMember = "Name";
                cmbDiscipline.ValueMember = "Id";
            }
            dtpStart.Value = DateTime.Today.AddMonths(-1);
            dtpEnd.Value = DateTime.Today;
        }

        private void btnSelectPath_Click(object sender, EventArgs e)
        {
            using var sfd = new SaveFileDialog { Filter = "Excel Files (*.xlsx)|*.xlsx" };
            if (sfd.ShowDialog() == DialogResult.OK)
                txtFilePath.Text = sfd.FileName;
        }

        private void btnCreate_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(txtFilePath.Text))
                    throw new Exception("Укажите файл для отчёта");
                if (cmbDiscipline.SelectedValue == null)
                    throw new Exception("Не выбрана дисциплина");
                if (dtpEnd.Value <= dtpStart.Value)
                    throw new Exception("Дата окончания должна быть позже даты начала");

                var report = _container.Resolve<ExamReport>();
                bool ok = report.CreateTable(
                    txtFilePath.Text,
                    (int)cmbDiscipline.SelectedValue,
                    dtpStart.Value.Date,
                    dtpEnd.Value.Date.AddDays(1).AddSeconds(-1));

                if (ok)
                    MessageBox.Show("Документ сформирован", "Формирование документа",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                else
                    MessageBox.Show(report.LastError, "Ошибка формирования",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}