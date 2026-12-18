namespace WinFormsApp1.Forms
{
    partial class MainForm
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
            menuStrip1 = new MenuStrip();
            Directory = new ToolStripMenuItem();
            Faculties = new ToolStripMenuItem();
            disciplines = new ToolStripMenuItem();
            Groups = new ToolStripMenuItem();
            Operations = new ToolStripMenuItem();
            Students = new ToolStripMenuItem();
            SessionResult = new ToolStripMenuItem();
            ReportsMenu = new ToolStripMenuItem();
            WordReportMenuItem = new ToolStripMenuItem();
            ExcelReportMenuItem = new ToolStripMenuItem();
            PdfReportMenuItem = new ToolStripMenuItem();

            menuStrip1.SuspendLayout();
            SuspendLayout();
            // 
            // menuStrip1
            // 
            menuStrip1.ImageScalingSize = new Size(32, 32);
            menuStrip1.Items.AddRange(new ToolStripItem[] { Directory, Operations, ReportsMenu });
            menuStrip1.Location = new Point(0, 0);
            menuStrip1.Name = "menuStrip1";
            menuStrip1.Size = new Size(1288, 42);
            menuStrip1.TabIndex = 0;
            menuStrip1.Text = "menuStrip1";
            // 
            // Directory
            // 
            Directory.DropDownItems.AddRange(new ToolStripItem[] { Faculties, disciplines, Groups });
            Directory.Name = "Directory";
            Directory.Size = new Size(191, 38);
            Directory.Text = "Справочники";
            // 
            // Faculties
            // 
            Faculties.Name = "Faculties";
            Faculties.Size = new Size(289, 44);
            Faculties.Text = "Факультеты";
            Faculties.Click += Faculties_Click;
            // 
            // disciplines
            // 
            disciplines.Name = "disciplines";
            disciplines.Size = new Size(289, 44);
            disciplines.Text = "Дисциплины";
            disciplines.Click += disciplinesClick;
            // 
            // Groups
            // 
            Groups.Name = "Groups";
            Groups.Size = new Size(289, 44);
            Groups.Text = "Группы";
            Groups.Click += Groups_Click_1;
            // 
            // Operations
            // 
            Operations.DropDownItems.AddRange(new ToolStripItem[] { Students, SessionResult });
            Operations.Name = "Operations";
            Operations.Size = new Size(147, 38);
            Operations.Text = "Операции";
            // 
            // Students
            // 
            Students.Name = "Students";
            Students.Size = new Size(359, 44);
            Students.Text = "Студенты";
            Students.Click += Students_Click;
            // 
            // SessionResult
            // 
            SessionResult.Name = "SessionResult";
            SessionResult.Size = new Size(359, 44);
            SessionResult.Text = "Результаты Сессии";
            SessionResult.Click += SessionResult_Click;
            // 
            // ReportsMenu
            // 
            ReportsMenu.DropDownItems.AddRange(new ToolStripItem[] { WordReportMenuItem, ExcelReportMenuItem, PdfReportMenuItem });
            ReportsMenu.Name = "ReportsMenu";
            ReportsMenu.Size = new Size(147, 38);
            ReportsMenu.Text = "Отчеты";
            // 
            // WordReportMenuItem
            // 
            WordReportMenuItem.Name = "WordReportMenuItem";
            WordReportMenuItem.Size = new Size(359, 44);
            WordReportMenuItem.Text = "Справочники (Word)";
            WordReportMenuItem.Click += WordReportMenuItem_Click;
            // 
            // ExcelReportMenuItem
            // 
            ExcelReportMenuItem.Name = "ExcelReportMenuItem";
            ExcelReportMenuItem.Size = new Size(359, 44);
            ExcelReportMenuItem.Text = "Успеваемость (Excel)";
            ExcelReportMenuItem.Click += ExcelReportMenuItem_Click;
            // 
            // PdfReportMenuItem
            // 
            PdfReportMenuItem.Name = "PdfReportMenuItem";
            PdfReportMenuItem.Size = new Size(359, 44);
            PdfReportMenuItem.Text = "Распределение оценок (PDF)";
            PdfReportMenuItem.Click += PdfReportMenuItem_Click;
            // 
            // MainForm
            // 
            AutoScaleDimensions = new SizeF(13F, 32F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = Properties.Resources._8efc41d5a3d6f09cdffe682158ff7469;
            BackgroundImageLayout = ImageLayout.Stretch;
            ClientSize = new Size(1288, 821);
            Controls.Add(menuStrip1);
            MainMenuStrip = menuStrip1;
            Name = "MainForm";
            Text = "Учёт сессии";
            menuStrip1.ResumeLayout(false);
            menuStrip1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private MenuStrip menuStrip1;
        private ToolStripMenuItem Directory;
        private ToolStripMenuItem Faculties;
        private ToolStripMenuItem disciplines;
        private ToolStripMenuItem Groups;
        private ToolStripMenuItem Operations;
        private ToolStripMenuItem Students;
        private ToolStripMenuItem SessionResult;
        private ToolStripMenuItem ReportsMenu;
        private ToolStripMenuItem WordReportMenuItem;
        private ToolStripMenuItem ExcelReportMenuItem;
        private ToolStripMenuItem PdfReportMenuItem;
    }
}