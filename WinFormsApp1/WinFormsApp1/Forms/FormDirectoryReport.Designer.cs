namespace WinFormsApp1.Forms
{
    partial class FormDirectoryReport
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
            checkBoxFaculties = new CheckBox();
            checkBoxGroups = new CheckBox();
            checkBoxDisciplines = new CheckBox();
            btnCreateReport = new Button();
            SuspendLayout();
            // 
            // checkBoxFaculties
            // 
            checkBoxFaculties.AutoSize = true;
            checkBoxFaculties.Location = new Point(95, 33);
            checkBoxFaculties.Name = "checkBoxFaculties";
            checkBoxFaculties.Size = new Size(174, 36);
            checkBoxFaculties.TabIndex = 0;
            checkBoxFaculties.Text = "Факультеты";
            checkBoxFaculties.UseVisualStyleBackColor = true;
            // 
            // checkBoxGroups
            // 
            checkBoxGroups.AutoSize = true;
            checkBoxGroups.Location = new Point(95, 100);
            checkBoxGroups.Name = "checkBoxGroups";
            checkBoxGroups.Size = new Size(128, 36);
            checkBoxGroups.TabIndex = 1;
            checkBoxGroups.Text = "Группы";
            checkBoxGroups.UseVisualStyleBackColor = true;
            // 
            // checkBoxDisciplines
            // 
            checkBoxDisciplines.AutoSize = true;
            checkBoxDisciplines.Location = new Point(95, 165);
            checkBoxDisciplines.Name = "checkBoxDisciplines";
            checkBoxDisciplines.Size = new Size(188, 36);
            checkBoxDisciplines.TabIndex = 2;
            checkBoxDisciplines.Text = "Дисциплины";
            checkBoxDisciplines.UseVisualStyleBackColor = true;
            // 
            // btnCreateReport
            // 
            btnCreateReport.Location = new Point(528, 83);
            btnCreateReport.Name = "btnCreateReport";
            btnCreateReport.Size = new Size(150, 46);
            btnCreateReport.TabIndex = 3;
            btnCreateReport.Text = "Добавить";
            btnCreateReport.UseVisualStyleBackColor = true;
            btnCreateReport.Click += btnCreateReport_Click;
            // 
            // FormDirectoryReport
            // 
            AutoScaleDimensions = new SizeF(13F, 32F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1109, 654);
            Controls.Add(btnCreateReport);
            Controls.Add(checkBoxDisciplines);
            Controls.Add(checkBoxGroups);
            Controls.Add(checkBoxFaculties);
            Name = "FormDirectoryReport";
            Text = "ФормаОтчета";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private CheckBox checkBoxFaculties;
        private CheckBox checkBoxGroups;
        private CheckBox checkBoxDisciplines;
        private Button btnCreateReport;
    }
}