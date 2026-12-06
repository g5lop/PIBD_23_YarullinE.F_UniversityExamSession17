using System;
using System.Windows.Forms;
using WinFormsApp1.Models;
using WinFormsApp1.Repositories.Interfaces;

namespace WinFormsApp1.Forms
{
    public partial class DisciplineEditForm : Form
    {
        private IDisciplineRepository? _repository;

        public Discipline? DisciplineToEdit { get; set; }

        public DisciplineEditForm()
        {
            InitializeComponent();
        }

        public DisciplineEditForm(IDisciplineRepository repository) : this()
        {
            _repository = repository;
        }

        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);
            if (DisciplineToEdit != null)
            {
                txtName.Text = DisciplineToEdit.Name;
                txtTeacher.Text = DisciplineToEdit.Teacher;
                Text = "Редактирование дисциплины";
            }
        }

        private void btnSave_Click_1(object sender, EventArgs e)
        {
            if (_repository == null) return;

            try
            {
                if (DisciplineToEdit == null)
                {
                    var discipline = Discipline.Create(0, txtName.Text.Trim(), txtTeacher.Text.Trim());
                    _repository.Add(discipline);
                }
                else
                {
                    var discipline = Discipline.Create(DisciplineToEdit.Id, txtName.Text.Trim(), txtTeacher.Text.Trim());
                    _repository.Update(discipline);
                }

                DialogResult = DialogResult.OK;
                Close();
            }
            catch (ArgumentException ex)
            {
                MessageBox.Show(ex.Message, "Ошибка ввода", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Системная ошибка: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}