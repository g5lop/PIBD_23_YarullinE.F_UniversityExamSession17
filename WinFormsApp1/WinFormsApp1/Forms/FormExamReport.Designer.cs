namespace WinFormsApp1.Forms
{
    partial class FormExamReport
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            lblDiscipline = new Label();
            cmbDiscipline = new ComboBox();
            lblStart = new Label();
            dtpStart = new DateTimePicker();
            lblEnd = new Label();
            dtpEnd = new DateTimePicker();
            lblPath = new Label();
            txtFilePath = new TextBox();
            btnSelectPath = new Button();
            btnCreate = new Button();
            SuspendLayout();
            // 
            // lblDiscipline
            // 
            lblDiscipline.AutoSize = true;
            lblDiscipline.Location = new Point(32, 32);
            lblDiscipline.Margin = new Padding(5, 0, 5, 0);
            lblDiscipline.Name = "lblDiscipline";
            lblDiscipline.Size = new Size(156, 32);
            lblDiscipline.TabIndex = 0;
            lblDiscipline.Text = "Дисциплина:";
            // 
            // cmbDiscipline
            // 
            cmbDiscipline.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbDiscipline.Location = new Point(228, 27);
            cmbDiscipline.Margin = new Padding(5, 5, 5, 5);
            cmbDiscipline.Name = "cmbDiscipline";
            cmbDiscipline.Size = new Size(452, 40);
            cmbDiscipline.TabIndex = 1;
            // 
            // lblStart
            // 
            lblStart.AutoSize = true;
            lblStart.Location = new Point(32, 96);
            lblStart.Margin = new Padding(5, 0, 5, 0);
            lblStart.Name = "lblStart";
            lblStart.Size = new Size(88, 32);
            lblStart.TabIndex = 2;
            lblStart.Text = "Дата с:";
            // 
            // dtpStart
            // 
            dtpStart.Location = new Point(228, 91);
            dtpStart.Margin = new Padding(5, 5, 5, 5);
            dtpStart.Name = "dtpStart";
            dtpStart.Size = new Size(225, 39);
            dtpStart.TabIndex = 3;
            // 
            // lblEnd
            // 
            lblEnd.AutoSize = true;
            lblEnd.Location = new Point(488, 96);
            lblEnd.Margin = new Padding(5, 0, 5, 0);
            lblEnd.Name = "lblEnd";
            lblEnd.Size = new Size(105, 32);
            lblEnd.TabIndex = 4;
            lblEnd.Text = "Дата по:";
            // 
            // dtpEnd
            // 
            dtpEnd.Location = new Point(650, 91);
            dtpEnd.Margin = new Padding(5, 5, 5, 5);
            dtpEnd.Name = "dtpEnd";
            dtpEnd.Size = new Size(225, 39);
            dtpEnd.TabIndex = 5;
            // 
            // lblPath
            // 
            lblPath.AutoSize = true;
            lblPath.Location = new Point(32, 168);
            lblPath.Margin = new Padding(5, 0, 5, 0);
            lblPath.Name = "lblPath";
            lblPath.Size = new Size(75, 32);
            lblPath.TabIndex = 6;
            lblPath.Text = "Файл:";
            // 
            // txtFilePath
            // 
            txtFilePath.Location = new Point(228, 163);
            txtFilePath.Margin = new Padding(5, 5, 5, 5);
            txtFilePath.Name = "txtFilePath";
            txtFilePath.Size = new Size(485, 39);
            txtFilePath.TabIndex = 7;
            // 
            // btnSelectPath
            // 
            btnSelectPath.Location = new Point(731, 160);
            btnSelectPath.Margin = new Padding(5, 5, 5, 5);
            btnSelectPath.Name = "btnSelectPath";
            btnSelectPath.Size = new Size(146, 48);
            btnSelectPath.TabIndex = 8;
            btnSelectPath.Text = "Обзор...";
            btnSelectPath.Click += btnSelectPath_Click;
            // 
            // btnCreate
            // 
            btnCreate.Location = new Point(228, 240);
            btnCreate.Margin = new Padding(5, 5, 5, 5);
            btnCreate.Name = "btnCreate";
            btnCreate.Size = new Size(325, 64);
            btnCreate.TabIndex = 9;
            btnCreate.Text = "Сформировать отчёт";
            btnCreate.Click += btnCreate_Click;
            // 
            // FormExamReport
            // 
            AutoScaleDimensions = new SizeF(13F, 32F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1061, 518);
            Controls.Add(lblDiscipline);
            Controls.Add(cmbDiscipline);
            Controls.Add(lblStart);
            Controls.Add(dtpStart);
            Controls.Add(lblEnd);
            Controls.Add(dtpEnd);
            Controls.Add(lblPath);
            Controls.Add(txtFilePath);
            Controls.Add(btnSelectPath);
            Controls.Add(btnCreate);
            Margin = new Padding(5, 5, 5, 5);
            Name = "FormExamReport";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Отчёт: Успеваемость (Excel)";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblDiscipline;
        private ComboBox cmbDiscipline;
        private Label lblStart;
        private DateTimePicker dtpStart;
        private Label lblEnd;
        private DateTimePicker dtpEnd;
        private Label lblPath;
        private TextBox txtFilePath;
        private Button btnSelectPath;
        private Button btnCreate;
    }
}