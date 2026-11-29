namespace Tyuiu.SadykovSV.Sprint6.Task6.V26
{
    partial class FormMain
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

        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            panelTop_SSV = new Panel();
            buttonHelp_SSV = new Button();
            buttonDone_SSV = new Button();
            buttonOpenFile_SSV = new Button();
            groupBoxCondition_SSV = new GroupBox();
            labelConditionText_SSV = new Label();
            panelLeft_SSV = new Panel();
            groupBoxIn_SSV = new GroupBox();
            textBoxIn_SSV = new TextBox();
            splitterCenter_SSV = new Splitter();
            panelRight_SSV = new Panel();
            groupBoxOut_SSV = new GroupBox();
            textBoxOut_SSV = new TextBox();
            openFileDialogTask_SSV = new OpenFileDialog();
            toolTipButton_SSV = new ToolTip(components);
            panelTop_SSV.SuspendLayout();
            groupBoxCondition_SSV.SuspendLayout();
            panelLeft_SSV.SuspendLayout();
            groupBoxIn_SSV.SuspendLayout();
            panelRight_SSV.SuspendLayout();
            groupBoxOut_SSV.SuspendLayout();
            SuspendLayout();
            // 
            // panelTop_SSV
            // 
            panelTop_SSV.Controls.Add(buttonHelp_SSV);
            panelTop_SSV.Controls.Add(buttonDone_SSV);
            panelTop_SSV.Controls.Add(buttonOpenFile_SSV);
            panelTop_SSV.Controls.Add(groupBoxCondition_SSV);
            panelTop_SSV.Dock = DockStyle.Top;
            panelTop_SSV.Location = new Point(0, 0);
            panelTop_SSV.Margin = new Padding(3, 4, 3, 4);
            panelTop_SSV.Name = "panelTop_SSV";
            panelTop_SSV.Padding = new Padding(6, 7, 6, 7);
            panelTop_SSV.Size = new Size(896, 127);
            panelTop_SSV.TabIndex = 0;
            // 
            // buttonHelp_SSV
            // 
            buttonHelp_SSV.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            buttonHelp_SSV.BackColor = Color.LightSkyBlue;
            buttonHelp_SSV.Cursor = Cursors.Hand;
            buttonHelp_SSV.Location = new Point(808, 27);
            buttonHelp_SSV.Margin = new Padding(3, 4, 3, 4);
            buttonHelp_SSV.Name = "buttonHelp_SSV";
            buttonHelp_SSV.Size = new Size(79, 69);
            buttonHelp_SSV.TabIndex = 3;
            buttonHelp_SSV.Text = "Справка";
            toolTipButton_SSV.SetToolTip(buttonHelp_SSV, "Информация о программе и авторе");
            buttonHelp_SSV.UseVisualStyleBackColor = false;
            buttonHelp_SSV.Click += buttonHelp_SSV_Click;
            // 
            // buttonDone_SSV
            // 
            buttonDone_SSV.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            buttonDone_SSV.BackColor = Color.Green;
            buttonDone_SSV.Cursor = Cursors.Hand;
            buttonDone_SSV.Enabled = false;
            buttonDone_SSV.ForeColor = Color.White;
            buttonDone_SSV.Location = new Point(707, 27);
            buttonDone_SSV.Margin = new Padding(3, 4, 3, 4);
            buttonDone_SSV.Name = "buttonDone_SSV";
            buttonDone_SSV.Size = new Size(94, 69);
            buttonDone_SSV.TabIndex = 2;
            buttonDone_SSV.Text = "Выполнить";
            toolTipButton_SSV.SetToolTip(buttonDone_SSV, "Собрать последние слова каждой строки");
            buttonDone_SSV.UseVisualStyleBackColor = false;
            buttonDone_SSV.Click += buttonDone_SSV_Click;
            // 
            // buttonOpenFile_SSV
            // 
            buttonOpenFile_SSV.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            buttonOpenFile_SSV.BackColor = Color.DeepSkyBlue;
            buttonOpenFile_SSV.Cursor = Cursors.Hand;
            buttonOpenFile_SSV.Location = new Point(603, 27);
            buttonOpenFile_SSV.Margin = new Padding(3, 4, 3, 4);
            buttonOpenFile_SSV.Name = "buttonOpenFile_SSV";
            buttonOpenFile_SSV.Size = new Size(97, 69);
            buttonOpenFile_SSV.TabIndex = 1;
            buttonOpenFile_SSV.Text = "Открыть файл";
            toolTipButton_SSV.SetToolTip(buttonOpenFile_SSV, "Открыть текстовый файл с диска");
            buttonOpenFile_SSV.UseVisualStyleBackColor = false;
            buttonOpenFile_SSV.Click += buttonOpenFile_SSV_Click;
            // 
            // groupBoxCondition_SSV
            // 
            groupBoxCondition_SSV.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            groupBoxCondition_SSV.Controls.Add(labelConditionText_SSV);
            groupBoxCondition_SSV.Location = new Point(9, 7);
            groupBoxCondition_SSV.Margin = new Padding(3, 4, 3, 4);
            groupBoxCondition_SSV.Name = "groupBoxCondition_SSV";
            groupBoxCondition_SSV.Padding = new Padding(3, 4, 3, 4);
            groupBoxCondition_SSV.Size = new Size(583, 109);
            groupBoxCondition_SSV.TabIndex = 0;
            groupBoxCondition_SSV.TabStop = false;
            groupBoxCondition_SSV.Text = "Условие:";
            // 
            // labelConditionText_SSV
            // 
            labelConditionText_SSV.Dock = DockStyle.Fill;
            labelConditionText_SSV.Location = new Point(3, 24);
            labelConditionText_SSV.Name = "labelConditionText_SSV";
            labelConditionText_SSV.Padding = new Padding(6, 7, 6, 7);
            labelConditionText_SSV.Size = new Size(577, 81);
            labelConditionText_SSV.TabIndex = 0;
            labelConditionText_SSV.Text = "Загрузить файл InPutFileTask6V26.txt в textBoxIn через openFileDialog. Вывести последнее слово каждой строки в результирующую строку и отобразить её в textBoxOut.";
            // 
            // panelLeft_SSV
            // 
            panelLeft_SSV.Controls.Add(groupBoxIn_SSV);
            panelLeft_SSV.Dock = DockStyle.Left;
            panelLeft_SSV.Location = new Point(0, 127);
            panelLeft_SSV.Margin = new Padding(3, 4, 3, 4);
            panelLeft_SSV.Name = "panelLeft_SSV";
            panelLeft_SSV.Padding = new Padding(6, 7, 6, 7);
            panelLeft_SSV.Size = new Size(446, 461);
            panelLeft_SSV.TabIndex = 1;
            // 
            // groupBoxIn_SSV
            // 
            groupBoxIn_SSV.Controls.Add(textBoxIn_SSV);
            groupBoxIn_SSV.Dock = DockStyle.Fill;
            groupBoxIn_SSV.Location = new Point(6, 7);
            groupBoxIn_SSV.Margin = new Padding(3, 4, 3, 4);
            groupBoxIn_SSV.Name = "groupBoxIn_SSV";
            groupBoxIn_SSV.Padding = new Padding(6, 7, 6, 7);
            groupBoxIn_SSV.Size = new Size(434, 447);
            groupBoxIn_SSV.TabIndex = 0;
            groupBoxIn_SSV.TabStop = false;
            groupBoxIn_SSV.Text = "Ввод данных:";
            // 
            // textBoxIn_SSV
            // 
            textBoxIn_SSV.Dock = DockStyle.Fill;
            textBoxIn_SSV.Font = new Font("Consolas", 9.75F);
            textBoxIn_SSV.Location = new Point(6, 27);
            textBoxIn_SSV.Margin = new Padding(3, 4, 3, 4);
            textBoxIn_SSV.Multiline = true;
            textBoxIn_SSV.Name = "textBoxIn_SSV";
            textBoxIn_SSV.ReadOnly = true;
            textBoxIn_SSV.ScrollBars = ScrollBars.Both;
            textBoxIn_SSV.Size = new Size(422, 413);
            textBoxIn_SSV.TabIndex = 0;
            textBoxIn_SSV.TextChanged += textBoxIn_SSV_TextChanged;
            // 
            // splitterCenter_SSV
            // 
            splitterCenter_SSV.Location = new Point(446, 127);
            splitterCenter_SSV.Margin = new Padding(3, 4, 3, 4);
            splitterCenter_SSV.Name = "splitterCenter_SSV";
            splitterCenter_SSV.Size = new Size(5, 461);
            splitterCenter_SSV.TabIndex = 2;
            splitterCenter_SSV.TabStop = false;
            // 
            // panelRight_SSV
            // 
            panelRight_SSV.Controls.Add(groupBoxOut_SSV);
            panelRight_SSV.Dock = DockStyle.Fill;
            panelRight_SSV.Location = new Point(451, 127);
            panelRight_SSV.Margin = new Padding(3, 4, 3, 4);
            panelRight_SSV.Name = "panelRight_SSV";
            panelRight_SSV.Padding = new Padding(6, 7, 6, 7);
            panelRight_SSV.Size = new Size(445, 461);
            panelRight_SSV.TabIndex = 3;
            // 
            // groupBoxOut_SSV
            // 
            groupBoxOut_SSV.Controls.Add(textBoxOut_SSV);
            groupBoxOut_SSV.Dock = DockStyle.Fill;
            groupBoxOut_SSV.Location = new Point(6, 7);
            groupBoxOut_SSV.Margin = new Padding(3, 4, 3, 4);
            groupBoxOut_SSV.Name = "groupBoxOut_SSV";
            groupBoxOut_SSV.Padding = new Padding(6, 7, 6, 7);
            groupBoxOut_SSV.Size = new Size(433, 447);
            groupBoxOut_SSV.TabIndex = 0;
            groupBoxOut_SSV.TabStop = false;
            groupBoxOut_SSV.Text = "Вывод данных:";
            // 
            // textBoxOut_SSV
            // 
            textBoxOut_SSV.Dock = DockStyle.Fill;
            textBoxOut_SSV.Font = new Font("Consolas", 9.75F);
            textBoxOut_SSV.Location = new Point(6, 27);
            textBoxOut_SSV.Margin = new Padding(3, 4, 3, 4);
            textBoxOut_SSV.Multiline = true;
            textBoxOut_SSV.Name = "textBoxOut_SSV";
            textBoxOut_SSV.ReadOnly = true;
            textBoxOut_SSV.ScrollBars = ScrollBars.Vertical;
            textBoxOut_SSV.Size = new Size(421, 413);
            textBoxOut_SSV.TabIndex = 0;
            // 
            // openFileDialogTask_SSV
            // 
            openFileDialogTask_SSV.Filter = "Текстовые файлы (*.txt)|*.txt|Все файлы (*.*)|*.*";
            openFileDialogTask_SSV.Title = "Выберите файл InPutFileTask6V26.txt";
            // 
            // toolTipButton_SSV
            // 
            toolTipButton_SSV.ToolTipIcon = ToolTipIcon.Info;
            toolTipButton_SSV.ToolTipTitle = "Подсказка";
            // 
            // FormMain
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(896, 588);
            Controls.Add(panelRight_SSV);
            Controls.Add(splitterCenter_SSV);
            Controls.Add(panelLeft_SSV);
            Controls.Add(panelTop_SSV);
            Margin = new Padding(3, 4, 3, 4);
            MinimumSize = new Size(912, 624);
            Name = "FormMain";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Спринт 6 | Таск 6 | Вариант 26 | Садыков С. В.";
            panelTop_SSV.ResumeLayout(false);
            groupBoxCondition_SSV.ResumeLayout(false);
            panelLeft_SSV.ResumeLayout(false);
            groupBoxIn_SSV.ResumeLayout(false);
            groupBoxIn_SSV.PerformLayout();
            panelRight_SSV.ResumeLayout(false);
            groupBoxOut_SSV.ResumeLayout(false);
            groupBoxOut_SSV.PerformLayout();
            ResumeLayout(false);
        }

        private System.Windows.Forms.Panel panelTop_SSV;
        private System.Windows.Forms.GroupBox groupBoxCondition_SSV;
        private System.Windows.Forms.Label labelConditionText_SSV;
        private System.Windows.Forms.Button buttonOpenFile_SSV;
        private System.Windows.Forms.Button buttonDone_SSV;
        private System.Windows.Forms.Button buttonHelp_SSV;
        private System.Windows.Forms.Panel panelLeft_SSV;
        private System.Windows.Forms.GroupBox groupBoxIn_SSV;
        private System.Windows.Forms.TextBox textBoxIn_SSV;
        private System.Windows.Forms.Splitter splitterCenter_SSV;
        private System.Windows.Forms.Panel panelRight_SSV;
        private System.Windows.Forms.GroupBox groupBoxOut_SSV;
        private System.Windows.Forms.TextBox textBoxOut_SSV;
        private System.Windows.Forms.OpenFileDialog openFileDialogTask_SSV;
        private System.Windows.Forms.ToolTip toolTipButton_SSV;
    }
}