namespace Tyuiu.SadykovSV.Sprint6.Task7.V8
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

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.panelTop_SSV = new System.Windows.Forms.Panel();
            this.buttonHelp_SSV = new System.Windows.Forms.Button();
            this.buttonSaveFile_SSV = new System.Windows.Forms.Button();
            this.buttonDone_SSV = new System.Windows.Forms.Button();
            this.buttonOpenFile_SSV = new System.Windows.Forms.Button();
            this.groupBoxCondition_SSV = new System.Windows.Forms.GroupBox();
            this.labelConditionText_SSV = new System.Windows.Forms.Label();
            this.panelLeft_SSV = new System.Windows.Forms.Panel();
            this.groupBoxIn_SSV = new System.Windows.Forms.GroupBox();
            this.dataGridViewIn_SSV = new System.Windows.Forms.DataGridView();
            this.splitterCenter_SSV = new System.Windows.Forms.Splitter();
            this.panelRight_SSV = new System.Windows.Forms.Panel();
            this.groupBoxOut_SSV = new System.Windows.Forms.GroupBox();
            this.dataGridViewOut_SSV = new System.Windows.Forms.DataGridView();
            this.openFileDialogTask_SSV = new System.Windows.Forms.OpenFileDialog();
            this.saveFileDialogMatrix_SSV = new System.Windows.Forms.SaveFileDialog();
            this.toolTipButton_SSV = new System.Windows.Forms.ToolTip(this.components);
            this.panelTop_SSV.SuspendLayout();
            this.groupBoxCondition_SSV.SuspendLayout();
            this.panelLeft_SSV.SuspendLayout();
            this.groupBoxIn_SSV.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewIn_SSV)).BeginInit();
            this.panelRight_SSV.SuspendLayout();
            this.groupBoxOut_SSV.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewOut_SSV)).BeginInit();
            this.SuspendLayout();
            // 
            // panelTop_SSV
            // 
            this.panelTop_SSV.Controls.Add(this.buttonHelp_SSV);
            this.panelTop_SSV.Controls.Add(this.buttonSaveFile_SSV);
            this.panelTop_SSV.Controls.Add(this.buttonDone_SSV);
            this.panelTop_SSV.Controls.Add(this.buttonOpenFile_SSV);
            this.panelTop_SSV.Controls.Add(this.groupBoxCondition_SSV);
            this.panelTop_SSV.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelTop_SSV.Location = new System.Drawing.Point(0, 0);
            this.panelTop_SSV.Name = "panelTop_SSV";
            this.panelTop_SSV.Padding = new System.Windows.Forms.Padding(5);
            this.panelTop_SSV.Size = new System.Drawing.Size(984, 95);
            this.panelTop_SSV.TabIndex = 0;
            // 
            // groupBoxCondition_SSV
            // 
            this.groupBoxCondition_SSV.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.groupBoxCondition_SSV.Controls.Add(this.labelConditionText_SSV);
            this.groupBoxCondition_SSV.Location = new System.Drawing.Point(8, 5);
            this.groupBoxCondition_SSV.Name = "groupBoxCondition_SSV";
            this.groupBoxCondition_SSV.Size = new System.Drawing.Size(610, 82);
            this.groupBoxCondition_SSV.TabIndex = 0;
            this.groupBoxCondition_SSV.TabStop = false;
            this.groupBoxCondition_SSV.Text = "Условие:";
            // 
            // labelConditionText_SSV
            // 
            this.labelConditionText_SSV.Dock = System.Windows.Forms.DockStyle.Fill;
            this.labelConditionText_SSV.Location = new System.Drawing.Point(3, 19);
            this.labelConditionText_SSV.Name = "labelConditionText_SSV";
            this.labelConditionText_SSV.Padding = new System.Windows.Forms.Padding(5);
            this.labelConditionText_SSV.Size = new System.Drawing.Size(604, 60);
            this.labelConditionText_SSV.TabIndex = 0;
            this.labelConditionText_SSV.Text = "Загрузить файл InPutFileTask7V8.csv в dataGridViewIn. Изменить в восьмом столбце значения, не равные 5, на -1. Вывести результат в dataGridViewOut и сохранить в OutPutFileTask7.csv.";
            // 
            // buttonOpenFile_SSV
            // 
            this.buttonOpenFile_SSV.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.buttonOpenFile_SSV.BackColor = System.Drawing.Color.DeepSkyBlue;
            this.buttonOpenFile_SSV.Cursor = System.Windows.Forms.Cursors.Hand;
            this.buttonOpenFile_SSV.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.buttonOpenFile_SSV.Location = new System.Drawing.Point(628, 20);
            this.buttonOpenFile_SSV.Name = "buttonOpenFile_SSV";
            this.buttonOpenFile_SSV.Size = new System.Drawing.Size(85, 52);
            this.buttonOpenFile_SSV.TabIndex = 1;
            this.buttonOpenFile_SSV.Text = "Открыть файл";
            this.toolTipButton_SSV.SetToolTip(this.buttonOpenFile_SSV, "Загрузить матрицу из CSV-файла");
            this.buttonOpenFile_SSV.UseVisualStyleBackColor = false;
            this.buttonOpenFile_SSV.Click += new System.EventHandler(this.buttonOpenFile_SSV_Click);
            this.buttonOpenFile_SSV.MouseEnter += new System.EventHandler(this.buttonOpenFile_SSV_MouseEnter);
            // 
            // buttonDone_SSV
            // 
            this.buttonDone_SSV.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.buttonDone_SSV.BackColor = System.Drawing.Color.Green;
            this.buttonDone_SSV.Cursor = System.Windows.Forms.Cursors.Hand;
            this.buttonDone_SSV.Enabled = false;
            this.buttonDone_SSV.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.buttonDone_SSV.ForeColor = System.Drawing.Color.White;
            this.buttonDone_SSV.Location = new System.Drawing.Point(719, 20);
            this.buttonDone_SSV.Name = "buttonDone_SSV";
            this.buttonDone_SSV.Size = new System.Drawing.Size(82, 52);
            this.buttonDone_SSV.TabIndex = 2;
            this.buttonDone_SSV.Text = "Выполнить";
            this.toolTipButton_SSV.SetToolTip(this.buttonDone_SSV, "Изменить значения в 8-м столбце");
            this.buttonDone_SSV.UseVisualStyleBackColor = false;
            this.buttonDone_SSV.Click += new System.EventHandler(this.buttonDone_SSV_Click);
            this.buttonDone_SSV.MouseEnter += new System.EventHandler(this.buttonDone_SSV_MouseEnter);
            // 
            // buttonSaveFile_SSV
            // 
            this.buttonSaveFile_SSV.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.buttonSaveFile_SSV.BackColor = System.Drawing.Color.MediumSeaGreen;
            this.buttonSaveFile_SSV.Cursor = System.Windows.Forms.Cursors.Hand;
            this.buttonSaveFile_SSV.Enabled = false;
            this.buttonSaveFile_SSV.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.buttonSaveFile_SSV.ForeColor = System.Drawing.Color.White;
            this.buttonSaveFile_SSV.Location = new System.Drawing.Point(807, 20);
            this.buttonSaveFile_SSV.Name = "buttonSaveFile_SSV";
            this.buttonSaveFile_SSV.Size = new System.Drawing.Size(85, 52);
            this.buttonSaveFile_SSV.TabIndex = 3;
            this.buttonSaveFile_SSV.Text = "Сохранить";
            this.toolTipButton_SSV.SetToolTip(this.buttonSaveFile_SSV, "Сохранить результат в OutPutFileTask7.csv");
            this.buttonSaveFile_SSV.UseVisualStyleBackColor = false;
            this.buttonSaveFile_SSV.Click += new System.EventHandler(this.buttonSaveFile_SSV_Click);
            this.buttonSaveFile_SSV.MouseEnter += new System.EventHandler(this.buttonSaveFile_SSV_MouseEnter);
            // 
            // buttonHelp_SSV
            // 
            this.buttonHelp_SSV.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.buttonHelp_SSV.BackColor = System.Drawing.Color.LightSkyBlue;
            this.buttonHelp_SSV.Cursor = System.Windows.Forms.Cursors.Hand;
            this.buttonHelp_SSV.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.buttonHelp_SSV.Location = new System.Drawing.Point(898, 20);
            this.buttonHelp_SSV.Name = "buttonHelp_SSV";
            this.buttonHelp_SSV.Size = new System.Drawing.Size(78, 52);
            this.buttonHelp_SSV.TabIndex = 4;
            this.buttonHelp_SSV.Text = "Справка";
            this.toolTipButton_SSV.SetToolTip(this.buttonHelp_SSV, "Информация о программе и авторе");
            this.buttonHelp_SSV.UseVisualStyleBackColor = false;
            this.buttonHelp_SSV.Click += new System.EventHandler(this.buttonHelp_SSV_Click);
            this.buttonHelp_SSV.MouseEnter += new System.EventHandler(this.buttonHelp_SSV_MouseEnter);
            // 
            // panelLeft_SSV
            // 
            this.panelLeft_SSV.Controls.Add(this.groupBoxIn_SSV);
            this.panelLeft_SSV.Dock = System.Windows.Forms.DockStyle.Left;
            this.panelLeft_SSV.Location = new System.Drawing.Point(0, 95);
            this.panelLeft_SSV.Name = "panelLeft_SSV";
            this.panelLeft_SSV.Padding = new System.Windows.Forms.Padding(5);
            this.panelLeft_SSV.Size = new System.Drawing.Size(490, 446);
            this.panelLeft_SSV.TabIndex = 1;
            // 
            // groupBoxIn_SSV
            // 
            this.groupBoxIn_SSV.Controls.Add(this.dataGridViewIn_SSV);
            this.groupBoxIn_SSV.Dock = System.Windows.Forms.DockStyle.Fill;
            this.groupBoxIn_SSV.Location = new System.Drawing.Point(5, 5);
            this.groupBoxIn_SSV.Name = "groupBoxIn_SSV";
            this.groupBoxIn_SSV.Padding = new System.Windows.Forms.Padding(5);
            this.groupBoxIn_SSV.Size = new System.Drawing.Size(480, 436);
            this.groupBoxIn_SSV.TabIndex = 0;
            this.groupBoxIn_SSV.TabStop = false;
            this.groupBoxIn_SSV.Text = "Ввод данных:";
            // 
            // dataGridViewIn_SSV
            // 
            this.dataGridViewIn_SSV.AllowUserToAddRows = false;
            this.dataGridViewIn_SSV.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridViewIn_SSV.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dataGridViewIn_SSV.Location = new System.Drawing.Point(5, 22);
            this.dataGridViewIn_SSV.Name = "dataGridViewIn_SSV";
            this.dataGridViewIn_SSV.ReadOnly = true;
            this.dataGridViewIn_SSV.RowHeadersVisible = false;
            this.dataGridViewIn_SSV.Size = new System.Drawing.Size(470, 409);
            this.dataGridViewIn_SSV.TabIndex = 0;
            // 
            // splitterCenter_SSV
            // 
            this.splitterCenter_SSV.Location = new System.Drawing.Point(490, 95);
            this.splitterCenter_SSV.Name = "splitterCenter_SSV";
            this.splitterCenter_SSV.Size = new System.Drawing.Size(4, 446);
            this.splitterCenter_SSV.TabIndex = 2;
            this.splitterCenter_SSV.TabStop = false;
            // 
            // panelRight_SSV
            // 
            this.panelRight_SSV.Controls.Add(this.groupBoxOut_SSV);
            this.panelRight_SSV.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelRight_SSV.Location = new System.Drawing.Point(494, 95);
            this.panelRight_SSV.Name = "panelRight_SSV";
            this.panelRight_SSV.Padding = new System.Windows.Forms.Padding(5);
            this.panelRight_SSV.Size = new System.Drawing.Size(490, 446);
            this.panelRight_SSV.TabIndex = 3;
            // 
            // groupBoxOut_SSV
            // 
            this.groupBoxOut_SSV.Controls.Add(this.dataGridViewOut_SSV);
            this.groupBoxOut_SSV.Dock = System.Windows.Forms.DockStyle.Fill;
            this.groupBoxOut_SSV.Location = new System.Drawing.Point(5, 5);
            this.groupBoxOut_SSV.Name = "groupBoxOut_SSV";
            this.groupBoxOut_SSV.Padding = new System.Windows.Forms.Padding(5);
            this.groupBoxOut_SSV.Size = new System.Drawing.Size(480, 436);
            this.groupBoxOut_SSV.TabIndex = 0;
            this.groupBoxOut_SSV.TabStop = false;
            this.groupBoxOut_SSV.Text = "Вывод данных:";
            // 
            // dataGridViewOut_SSV
            // 
            this.dataGridViewOut_SSV.AllowUserToAddRows = false;
            this.dataGridViewOut_SSV.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridViewOut_SSV.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dataGridViewOut_SSV.Location = new System.Drawing.Point(5, 22);
            this.dataGridViewOut_SSV.Name = "dataGridViewOut_SSV";
            this.dataGridViewOut_SSV.ReadOnly = true;
            this.dataGridViewOut_SSV.RowHeadersVisible = false;
            this.dataGridViewOut_SSV.Size = new System.Drawing.Size(470, 409);
            this.dataGridViewOut_SSV.TabIndex = 0;
            // 
            // toolTipButton_SSV
            // 
            this.toolTipButton_SSV.IsBalloon = true;
            this.toolTipButton_SSV.ToolTipIcon = System.Windows.Forms.ToolTipIcon.Info;
            this.toolTipButton_SSV.ToolTipTitle = "Подсказка";
            // 
            // FormMain
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(984, 541);
            this.Controls.Add(this.panelRight_SSV);
            this.Controls.Add(this.splitterCenter_SSV);
            this.Controls.Add(this.panelLeft_SSV);
            this.Controls.Add(this.panelTop_SSV);
            this.MinimumSize = new System.Drawing.Size(900, 500);
            this.Name = "FormMain";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Спринт 6 | Таск 7 | Вариант 8 | Садыков С. В.";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.panelTop_SSV.ResumeLayout(false);
            this.groupBoxCondition_SSV.ResumeLayout(false);
            this.panelLeft_SSV.ResumeLayout(false);
            this.groupBoxIn_SSV.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewIn_SSV)).EndInit();
            this.panelRight_SSV.ResumeLayout(false);
            this.groupBoxOut_SSV.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewOut_SSV)).EndInit();
            this.ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.Panel panelTop_SSV;
        private System.Windows.Forms.GroupBox groupBoxCondition_SSV;
        private System.Windows.Forms.Label labelConditionText_SSV;
        private System.Windows.Forms.Button buttonOpenFile_SSV;
        private System.Windows.Forms.Button buttonDone_SSV;
        private System.Windows.Forms.Button buttonSaveFile_SSV;
        private System.Windows.Forms.Button buttonHelp_SSV;
        private System.Windows.Forms.Panel panelLeft_SSV;
        private System.Windows.Forms.GroupBox groupBoxIn_SSV;
        private System.Windows.Forms.DataGridView dataGridViewIn_SSV;
        private System.Windows.Forms.Splitter splitterCenter_SSV;
        private System.Windows.Forms.Panel panelRight_SSV;
        private System.Windows.Forms.GroupBox groupBoxOut_SSV;
        private System.Windows.Forms.DataGridView dataGridViewOut_SSV;
        private System.Windows.Forms.OpenFileDialog openFileDialogTask_SSV;
        private System.Windows.Forms.SaveFileDialog saveFileDialogMatrix_SSV;
        private System.Windows.Forms.ToolTip toolTipButton_SSV;
    }
}