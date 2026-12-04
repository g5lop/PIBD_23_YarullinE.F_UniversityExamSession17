using System;
using System.Windows.Forms;
using WinFormsApp1.Models;
using WinFormsApp1.Repositories.Interfaces;

namespace WinFormsApp1.Forms
{
    public partial class GroupEditForm : Form
    {
        private IStudentGroupRepository? _repository;

        public StudentGroup? GroupToEdit { get; set; }

        public GroupEditForm()
        {
            InitializeComponent();
        }

        public GroupEditForm(IStudentGroupRepository repository) : this()
        {
            _repository = repository;
        }

        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);
            if (GroupToEdit != null)
            {
                txtGroupNumber.Text = GroupToEdit.GroupNumber;
                Text = "Редактирование группы";
            }
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (_repository == null) return;

            try
            {
                if (GroupToEdit == null)
                {
                    var group = StudentGroup.Create(0, txtGroupNumber.Text.Trim());
                    _repository.Add(group);
                }
                else
                {
                    var group = StudentGroup.Create(GroupToEdit.Id, txtGroupNumber.Text.Trim());
                    _repository.Update(group);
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