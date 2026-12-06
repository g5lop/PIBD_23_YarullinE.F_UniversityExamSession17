namespace WinFormsApp1.Forms
{
    partial class DisciplineListForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            dataGridViewDisciplines = new DataGridView();
            btnAdd = new Button();
            btnDelete = new Button();
            button1 = new Button();
            ((System.ComponentModel.ISupportInitialize)dataGridViewDisciplines).BeginInit();
            SuspendLayout();
            // 
            // dataGridViewDisciplines
            // 
            dataGridViewDisciplines.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewDisciplines.Location = new Point(130, 56);
            dataGridViewDisciplines.Name = "dataGridViewDisciplines";
            dataGridViewDisciplines.RowHeadersWidth = 82;
            dataGridViewDisciplines.Size = new Size(648, 276);
            dataGridViewDisciplines.TabIndex = 0;
            // 
            // btnAdd
            // 
            btnAdd.Location = new Point(1107, 35);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(150, 46);
            btnAdd.TabIndex = 1;
            btnAdd.Text = "Создать";
            btnAdd.UseVisualStyleBackColor = true;
            btnAdd.Click += btnAdd_Click;
            // 
            // btnDelete
            // 
            btnDelete.Location = new Point(1107, 154);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(150, 46);
            btnDelete.TabIndex = 2;
            btnDelete.Text = "Удалить";
            btnDelete.UseVisualStyleBackColor = true;
            btnDelete.Click += btnDelete_Click;
            // 
            // button1
            // 
            button1.Location = new Point(1107, 253);
            button1.Name = "button1";
            button1.Size = new Size(150, 46);
            button1.TabIndex = 3;
            button1.Text = "Изменить";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // DisciplineListForm
            // 
            AutoScaleDimensions = new SizeF(13F, 32F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1570, 744);
            Controls.Add(button1);
            Controls.Add(btnDelete);
            Controls.Add(btnAdd);
            Controls.Add(dataGridViewDisciplines);
            Name = "DisciplineListForm";
            Text = "Список дисциплин";
            ((System.ComponentModel.ISupportInitialize)dataGridViewDisciplines).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private DataGridView dataGridViewDisciplines;
        private Button btnAdd;
        private Button btnDelete;
        private Button button1;
    }
}