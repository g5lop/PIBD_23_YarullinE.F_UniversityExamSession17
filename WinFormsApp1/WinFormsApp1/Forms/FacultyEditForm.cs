using System;
using System.Windows.Forms;
using WinFormsApp1.Models;
using WinFormsApp1.Repositories.Interfaces;

namespace WinFormsApp1.Forms
{
    public partial class FacultyEditForm : Form
    {
        private IFacultyRepository? _repository;

        public Faculty? FacultyToEdit { get; set; }

        public FacultyEditForm()
        {
            InitializeComponent();
        }

        public FacultyEditForm(IFacultyRepository repository) : this()
        {
            _repository = repository;
        }

        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);
            if (FacultyToEdit != null)
            {
                txtName.Text = FacultyToEdit.Name;
                Text = "Редактирование факультета";
            }
        }

        private void btnSave_Click_1(object sender, EventArgs e)
        {
            if (_repository == null) return;

            try
            {
                if (FacultyToEdit == null)
                {
                    var faculty = Faculty.Create(0, txtName.Text.Trim());
                    _repository.Add(faculty);
                }
                else
                {
                    var faculty = Faculty.Create(FacultyToEdit.Id, txtName.Text.Trim());
                    _repository.Update(faculty);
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