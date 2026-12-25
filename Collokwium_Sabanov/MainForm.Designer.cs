namespace Collokwium_Sabanov
{
    partial class MainForm
    {
        /// <summary>
        /// Обязательная переменная конструктора.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Освободить все используемые ресурсы.
        /// </summary>
        /// <param name="disposing">истинно, если управляемый ресурс должен быть удален; иначе ложно.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Код, автоматически созданный конструктором форм Windows

        /// <summary>
        /// Требуемый метод для поддержки конструктора —
        /// не изменяйте содержимое этого метода при помощи редактора кода.
        /// </summary>
        private void InitializeComponent()
        {
            this.menuStrip1 = new System.Windows.Forms.MenuStrip();
            this.menuItemFile = new System.Windows.Forms.ToolStripMenuItem();
            this.menuStartNew = new System.Windows.Forms.ToolStripMenuItem();
            this.menuItemHelp = new System.Windows.Forms.ToolStripMenuItem();
            this.menuAbout = new System.Windows.Forms.ToolStripMenuItem();
            this.labelProgress = new System.Windows.Forms.Label();
            this.labelQuestion = new System.Windows.Forms.Label();
            this.radioAnswer1 = new System.Windows.Forms.RadioButton();
            this.radioAnswer2 = new System.Windows.Forms.RadioButton();
            this.radioAnswer3 = new System.Windows.Forms.RadioButton();
            this.buttonNext = new System.Windows.Forms.Button();
            this.labelScore = new System.Windows.Forms.Label();
            this.checkBoxOnlyMistakes = new System.Windows.Forms.CheckBox();
            this.listViewResults = new System.Windows.Forms.ListView();
            this.columnHeader1 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.columnHeader2 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.columnHeader3 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.buttonRestart = new System.Windows.Forms.Button();
            this.menuStrip1.SuspendLayout();
            this.SuspendLayout();
            // 
            // menuStrip1
            // 
            this.menuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.menuItemFile,
            this.menuItemHelp});
            this.menuStrip1.Location = new System.Drawing.Point(0, 0);
            this.menuStrip1.Name = "menuStrip1";
            this.menuStrip1.Size = new System.Drawing.Size(500, 24);
            this.menuStrip1.TabIndex = 0;
            // 
            // menuItemFile
            // 
            this.menuItemFile.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.menuStartNew});
            this.menuItemFile.Name = "menuItemFile";
            this.menuItemFile.Size = new System.Drawing.Size(58, 20);
            this.menuItemFile.Text = "Тест";
            // 
            // menuStartNew
            // 
            this.menuStartNew.Name = "menuStartNew";
            this.menuStartNew.Size = new System.Drawing.Size(180, 22);
            this.menuStartNew.Text = "Начать заново";
            this.menuStartNew.Click += new System.EventHandler(this.menuStartNew_Click);
            // 
            // menuItemHelp
            // 
            this.menuItemHelp.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.menuAbout});
            this.menuItemHelp.Name = "menuItemHelp";
            this.menuItemHelp.Size = new System.Drawing.Size(68, 20);
            this.menuItemHelp.Text = "Справка";
            // 
            // menuAbout
            // 
            this.menuAbout.Name = "menuAbout";
            this.menuAbout.Size = new System.Drawing.Size(180, 22);
            this.menuAbout.Text = "О программе";
            this.menuAbout.Click += new System.EventHandler(this.menuAbout_Click);
            // 
            // labelProgress
            // 
            this.labelProgress.Location = new System.Drawing.Point(12, 40);
            this.labelProgress.Name = "labelProgress";
            this.labelProgress.Size = new System.Drawing.Size(300, 20);
            this.labelProgress.TabIndex = 1;
            this.labelProgress.Text = "Вопрос 1 из 5";
            // 
            // labelQuestion
            // 
            this.labelQuestion.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F);
            this.labelQuestion.Location = new System.Drawing.Point(12, 70);
            this.labelQuestion.Name = "labelQuestion";
            this.labelQuestion.Size = new System.Drawing.Size(460, 50);
            this.labelQuestion.TabIndex = 2;
            this.labelQuestion.Text = "";
            // 
            // radioAnswer1
            // 
            this.radioAnswer1.Location = new System.Drawing.Point(12, 130);
            this.radioAnswer1.Name = "radioAnswer1";
            this.radioAnswer1.Size = new System.Drawing.Size(440, 24);
            this.radioAnswer1.TabIndex = 3;
            this.radioAnswer1.Text = "Вариант 1";
            // 
            // radioAnswer2
            // 
            this.radioAnswer2.Location = new System.Drawing.Point(12, 160);
            this.radioAnswer2.Name = "radioAnswer2";
            this.radioAnswer2.Size = new System.Drawing.Size(440, 24);
            this.radioAnswer2.TabIndex = 4;
            this.radioAnswer2.Text = "Вариант 2";
            // 
            // radioAnswer3
            // 
            this.radioAnswer3.Location = new System.Drawing.Point(12, 190);
            this.radioAnswer3.Name = "radioAnswer3";
            this.radioAnswer3.Size = new System.Drawing.Size(440, 24);
            this.radioAnswer3.TabIndex = 5;
            this.radioAnswer3.Text = "Вариант 3";
            // 
            // buttonNext
            // 
            this.buttonNext.Location = new System.Drawing.Point(12, 230);
            this.buttonNext.Name = "buttonNext";
            this.buttonNext.Size = new System.Drawing.Size(120, 30);
            this.buttonNext.TabIndex = 6;
            this.buttonNext.Text = "Далее";
            this.buttonNext.Click += new System.EventHandler(this.buttonNext_Click);
            // 
            // labelScore
            // 
            this.labelScore.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold);
            this.labelScore.Location = new System.Drawing.Point(12, 275);
            this.labelScore.Name = "labelScore";
            this.labelScore.Size = new System.Drawing.Size(300, 25);
            this.labelScore.TabIndex = 7;
            this.labelScore.Text = "";
            this.labelScore.Visible = false;
            // 
            // checkBoxOnlyMistakes
            // 
            this.checkBoxOnlyMistakes.Location = new System.Drawing.Point(320, 277);
            this.checkBoxOnlyMistakes.Name = "checkBoxOnlyMistakes";
            this.checkBoxOnlyMistakes.Size = new System.Drawing.Size(150, 22);
            this.checkBoxOnlyMistakes.TabIndex = 8;
            this.checkBoxOnlyMistakes.Text = "Только ошибки";
            this.checkBoxOnlyMistakes.Visible = false;
            this.checkBoxOnlyMistakes.CheckedChanged += new System.EventHandler(this.checkBoxOnlyMistakes_CheckedChanged);
            // 
            // listViewResults
            // 
            this.listViewResults.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.columnHeader1,
            this.columnHeader2,
            this.columnHeader3});
            this.listViewResults.Location = new System.Drawing.Point(12, 305);
            this.listViewResults.Name = "listViewResults";
            this.listViewResults.Size = new System.Drawing.Size(460, 210);
            this.listViewResults.TabIndex = 9;
            this.listViewResults.UseCompatibleStateImageBehavior = false;
            this.listViewResults.View = System.Windows.Forms.View.Details;
            this.listViewResults.Visible = false;
            // 
            // columnHeader1
            // 
            this.columnHeader1.Text = "Вопрос";
            this.columnHeader1.Width = 60;
            // 
            // columnHeader2
            // 
            this.columnHeader2.Text = "Ваш ответ";
            this.columnHeader2.Width = 260;
            // 
            // columnHeader3
            // 
            this.columnHeader3.Text = "Результат";
            this.columnHeader3.Width = 100;
            // 
            // buttonRestart
            // 
            this.buttonRestart.Location = new System.Drawing.Point(12, 525);
            this.buttonRestart.Name = "buttonRestart";
            this.buttonRestart.Size = new System.Drawing.Size(140, 30);
            this.buttonRestart.TabIndex = 10;
            this.buttonRestart.Text = "Начать заново";
            this.buttonRestart.Visible = false;
            this.buttonRestart.Click += new System.EventHandler(this.buttonRestart_Click);
            // 
            // MainForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(500, 580);
            this.Controls.Add(this.buttonRestart);
            this.Controls.Add(this.listViewResults);
            this.Controls.Add(this.checkBoxOnlyMistakes);
            this.Controls.Add(this.labelScore);
            this.Controls.Add(this.buttonNext);
            this.Controls.Add(this.radioAnswer3);
            this.Controls.Add(this.radioAnswer2);
            this.Controls.Add(this.radioAnswer1);
            this.Controls.Add(this.labelQuestion);
            this.Controls.Add(this.labelProgress);
            this.Controls.Add(this.menuStrip1);
            this.MainMenuStrip = this.menuStrip1;
            this.Name = "MainForm";
            this.Text = "Викторина";
            this.menuStrip1.ResumeLayout(false);
            this.menuStrip1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.MenuStrip menuStrip1;
        private System.Windows.Forms.ToolStripMenuItem menuItemFile;
        private System.Windows.Forms.ToolStripMenuItem menuStartNew;
        private System.Windows.Forms.ToolStripMenuItem menuItemHelp;
        private System.Windows.Forms.ToolStripMenuItem menuAbout;
        private System.Windows.Forms.Label labelProgress;
        private System.Windows.Forms.Label labelQuestion;
        private System.Windows.Forms.RadioButton radioAnswer1;
        private System.Windows.Forms.RadioButton radioAnswer2;
        private System.Windows.Forms.RadioButton radioAnswer3;
        private System.Windows.Forms.Button buttonNext;
        private System.Windows.Forms.Label labelScore;
        private System.Windows.Forms.CheckBox checkBoxOnlyMistakes;
        private System.Windows.Forms.ListView listViewResults;
        private System.Windows.Forms.ColumnHeader columnHeader1;
        private System.Windows.Forms.ColumnHeader columnHeader2;
        private System.Windows.Forms.ColumnHeader columnHeader3;
        private System.Windows.Forms.Button buttonRestart;
    }
}

