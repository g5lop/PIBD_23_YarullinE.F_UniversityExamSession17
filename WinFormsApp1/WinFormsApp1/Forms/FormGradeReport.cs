using System;
using System.IO;
using System.Linq;
using System.Windows.Forms;
using Autofac;
using WinFormsApp1.Repositories.Interfaces;
using WinFormsApp1.Reports;

namespace WinFormsApp1.Forms
{
    public partial class FormGradeReport : Form
    {
        private readonly IComponentContext _container;
        private string _fileName = string.Empty;

        public FormGradeReport()
        {
            InitializeComponent();
        }

        public FormGradeReport(IComponentContext container, IDisciplineRepository disciplineRepository) : this()
        {
            _container = container ?? throw new ArgumentNullException(nameof(container));
            if (disciplineRepository != null)
            {
                cmbDiscipline.DataSource = disciplineRepository.GetAll().ToList();
                cmbDiscipline.DisplayMember = "Name";
                cmbDiscipline.ValueMember = "Id";
            }
            dtpDate.Value = DateTime.Today;
        }

        private void btnSelectPath_Click(object sender, EventArgs e)
        {
            using var sfd = new SaveFileDialog { Filter = "Pdf Files (*.pdf)|*.pdf" };
            if (sfd.ShowDialog() == DialogResult.OK)
            {
                _fileName = sfd.FileName;
                lblFileName.Text = Path.GetFileName(_fileName);
            }
        }

        private void btnCreate_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(_fileName))
                    throw new Exception("Отсутствует имя файла для отчёта");
                if (cmbDiscipline.SelectedValue == null)
                    throw new Exception("Не выбрана дисциплина");

                var report = _container.Resolve<GradeDistributionReport>();
                bool ok = report.CreateChart(_fileName, (int)cmbDiscipline.SelectedValue, dtpDate.Value);

                if (ok)
                    MessageBox.Show("Документ сформирован", "Формирование документа",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                else
                    MessageBox.Show(report.LastError, "Ошибка формирования",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Ошибка при создании отчёта",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}