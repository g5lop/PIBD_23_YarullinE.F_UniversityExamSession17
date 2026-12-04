using System;
using System.Linq;
using System.Windows.Forms;
using Autofac;
using WinFormsApp1.Models;
using WinFormsApp1.Repositories.Interfaces;

namespace WinFormsApp1.Forms
{
    public partial class GroupListForm : Form
    {
        private IStudentGroupRepository? _repository;
        private IComponentContext? _container;

        public GroupListForm()
        {
            InitializeComponent();
        }

        public GroupListForm(IStudentGroupRepository repository, IComponentContext container) : this()
        {
            _repository = repository;
            _container = container;
            LoadData();
        }

        private void LoadData()
        {
            if (_repository != null)
            {
                dataGridViewGroups.DataSource = null;
                dataGridViewGroups.DataSource = _repository.GetAll().ToList();
            }
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (_container != null)
            {
                var form = _container.Resolve<GroupEditForm>();
                if (form.ShowDialog() == DialogResult.OK)
                {
                    LoadData();
                }
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (_repository != null && dataGridViewGroups.CurrentRow?.DataBoundItem is StudentGroup selected)
            {
                _repository.Delete(selected.Id);
                LoadData();
            }
            else
            {
                MessageBox.Show("Выберите строку для удаления!", "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnred_Click(object sender, EventArgs e)
        {
            {
                if (_container != null && dataGridViewGroups.CurrentRow?.DataBoundItem is StudentGroup selected)
                {
                    var form = _container.Resolve<GroupEditForm>();
                    form.GroupToEdit = selected;
                    if (form.ShowDialog() == DialogResult.OK) LoadData();
                }
                else
                {
                    MessageBox.Show("Выберите строку для редактирования!", "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
        }
    }
}