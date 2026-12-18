namespace WinFormsApp1.Forms
{
    partial class FormGradeReport
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            lblDiscipline = new Label();
            cmbDiscipline = new ComboBox();
            lblDate = new Label();
            dtpDate = new DateTimePicker();
            btnSelectPath = new Button();
            lblFileName = new Label();
            btnCreate = new Button();
            SuspendLayout();
            // 
            // lblDiscipline
            // 
            lblDiscipline.AutoSize = true;
            lblDiscipline.Location = new Point(20, 20);
            lblDiscipline.Name = "lblDiscipline";
            lblDiscipline.Text = "Дисциплина:";
            // 
            // cmbDiscipline
            // 
            cmbDiscipline.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbDiscipline.Location = new Point(140, 17);
            cmbDiscipline.Name = "cmbDiscipline";
            cmbDiscipline.Size = new Size(280, 28);
            // 
            // lblDate
            // 
            lblDate.AutoSize = true;
            lblDate.Location = new Point(20, 60);
            lblDate.Name = "lblDate";
            lblDate.Text = "Дата:";
            // 
            // dtpDate
            // 
            dtpDate.Location = new Point(140, 57);
            dtpDate.Name = "dtpDate";
            dtpDate.Size = new Size(140, 28);
            // 
            // btnSelectPath
            // 
            btnSelectPath.Location = new Point(20, 100);
            btnSelectPath.Name = "btnSelectPath";
            btnSelectPath.Size = new Size(140, 30);
            btnSelectPath.Text = "Выбрать файл...";
            btnSelectPath.Click += btnSelectPath_Click;
            // 
            // lblFileName
            // 
            lblFileName.AutoSize = true;
            lblFileName.Location = new Point(170, 105);
            lblFileName.Name = "lblFileName";
            lblFileName.Text = "Файл не выбран";
            // 
            // btnCreate
            // 
            btnCreate.Location = new Point(140, 150);
            btnCreate.Name = "btnCreate";
            btnCreate.Size = new Size(200, 40);
            btnCreate.Text = "Сформировать отчёт";
            btnCreate.Click += btnCreate_Click;
            // 
            // FormGradeReport
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(450, 220);
            Controls.Add(lblDiscipline);
            Controls.Add(cmbDiscipline);
            Controls.Add(lblDate);
            Controls.Add(dtpDate);
            Controls.Add(btnSelectPath);
            Controls.Add(lblFileName);
            Controls.Add(btnCreate);
            Name = "FormGradeReport";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Отчёт: Распределение оценок (PDF)";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblDiscipline;
        private ComboBox cmbDiscipline;
        private Label lblDate;
        private DateTimePicker dtpDate;
        private Button btnSelectPath;
        private Label lblFileName;
        private Button btnCreate;
    }
}