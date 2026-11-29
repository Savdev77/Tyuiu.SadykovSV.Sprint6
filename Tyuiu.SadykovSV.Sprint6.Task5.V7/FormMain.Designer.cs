namespace Tyuiu.SadykovSV.Sprint6.Task5.V7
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
            panelTop_SSV = new Panel();
            buttonHelp_SSV = new Button();
            buttonOpenFile_SSV = new Button();
            buttonDone_SSV = new Button();
            groupBoxCondition_SSV = new GroupBox();
            labelConditionText_SSV = new Label();
            panelLeft_SSV = new Panel();
            groupBoxOutput_SSV = new GroupBox();
            dataGridViewNums_SSV = new DataGridView();
            splitterCenter_SSV = new Splitter();
            panelCenter_SSV = new Panel();
            groupBoxChart_SSV = new GroupBox();
            chartDiag_SSV = new PictureBox();
            panelTop_SSV.SuspendLayout();
            groupBoxCondition_SSV.SuspendLayout();
            panelLeft_SSV.SuspendLayout();
            groupBoxOutput_SSV.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridViewNums_SSV).BeginInit();
            panelCenter_SSV.SuspendLayout();
            groupBoxChart_SSV.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)chartDiag_SSV).BeginInit();
            SuspendLayout();
            // 
            // panelTop_SSV
            // 
            panelTop_SSV.Controls.Add(buttonHelp_SSV);
            panelTop_SSV.Controls.Add(buttonOpenFile_SSV);
            panelTop_SSV.Controls.Add(buttonDone_SSV);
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
            buttonHelp_SSV.Location = new Point(815, 27);
            buttonHelp_SSV.Margin = new Padding(3, 4, 3, 4);
            buttonHelp_SSV.Name = "buttonHelp_SSV";
            buttonHelp_SSV.Size = new Size(72, 69);
            buttonHelp_SSV.TabIndex = 3;
            buttonHelp_SSV.Text = "Справка";
            buttonHelp_SSV.UseVisualStyleBackColor = false;
            buttonHelp_SSV.Click += buttonHelp_SSV_Click;
            // 
            // buttonOpenFile_SSV
            // 
            buttonOpenFile_SSV.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            buttonOpenFile_SSV.BackColor = Color.DeepSkyBlue;
            buttonOpenFile_SSV.Cursor = Cursors.Hand;
            buttonOpenFile_SSV.Location = new Point(711, 27);
            buttonOpenFile_SSV.Margin = new Padding(3, 4, 3, 4);
            buttonOpenFile_SSV.Name = "buttonOpenFile_SSV";
            buttonOpenFile_SSV.Size = new Size(97, 69);
            buttonOpenFile_SSV.TabIndex = 2;
            buttonOpenFile_SSV.Text = "Открыть файл";
            buttonOpenFile_SSV.UseVisualStyleBackColor = false;
            buttonOpenFile_SSV.Click += buttonOpenFile_SSV_Click;
            // 
            // buttonDone_SSV
            // 
            buttonDone_SSV.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            buttonDone_SSV.BackColor = Color.Green;
            buttonDone_SSV.Cursor = Cursors.Hand;
            buttonDone_SSV.ForeColor = Color.White;
            buttonDone_SSV.Location = new Point(615, 27);
            buttonDone_SSV.Margin = new Padding(3, 4, 3, 4);
            buttonDone_SSV.Name = "buttonDone_SSV";
            buttonDone_SSV.Size = new Size(89, 69);
            buttonDone_SSV.TabIndex = 1;
            buttonDone_SSV.Text = "Выполнить";
            buttonDone_SSV.UseVisualStyleBackColor = false;
            buttonDone_SSV.Click += buttonDone_SSV_Click;
            // 
            // groupBoxCondition_SSV
            // 
            groupBoxCondition_SSV.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            groupBoxCondition_SSV.Controls.Add(labelConditionText_SSV);
            groupBoxCondition_SSV.Location = new Point(9, 7);
            groupBoxCondition_SSV.Margin = new Padding(3, 4, 3, 4);
            groupBoxCondition_SSV.Name = "groupBoxCondition_SSV";
            groupBoxCondition_SSV.Padding = new Padding(3, 4, 3, 4);
            groupBoxCondition_SSV.Size = new Size(594, 109);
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
            labelConditionText_SSV.Size = new Size(588, 81);
            labelConditionText_SSV.TabIndex = 0;
            labelConditionText_SSV.Text = "Прочитать данные из файла InPutDataFileTask5V7.txt. Вывести в DataGridView все числа больше 5 (вещественные округлить до 3 знаков после запятой) и построить по ним диаграмму.";
            // 
            // panelLeft_SSV
            // 
            panelLeft_SSV.Controls.Add(groupBoxOutput_SSV);
            panelLeft_SSV.Dock = DockStyle.Left;
            panelLeft_SSV.Location = new Point(0, 127);
            panelLeft_SSV.Margin = new Padding(3, 4, 3, 4);
            panelLeft_SSV.Name = "panelLeft_SSV";
            panelLeft_SSV.Padding = new Padding(6, 7, 6, 7);
            panelLeft_SSV.Size = new Size(240, 461);
            panelLeft_SSV.TabIndex = 1;
            // 
            // groupBoxOutput_SSV
            // 
            groupBoxOutput_SSV.Controls.Add(dataGridViewNums_SSV);
            groupBoxOutput_SSV.Dock = DockStyle.Fill;
            groupBoxOutput_SSV.Location = new Point(6, 7);
            groupBoxOutput_SSV.Margin = new Padding(3, 4, 3, 4);
            groupBoxOutput_SSV.Name = "groupBoxOutput_SSV";
            groupBoxOutput_SSV.Padding = new Padding(6, 7, 6, 7);
            groupBoxOutput_SSV.Size = new Size(228, 447);
            groupBoxOutput_SSV.TabIndex = 0;
            groupBoxOutput_SSV.TabStop = false;
            groupBoxOutput_SSV.Text = "Вывод данных:";
            // 
            // dataGridViewNums_SSV
            // 
            dataGridViewNums_SSV.AllowUserToAddRows = false;
            dataGridViewNums_SSV.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewNums_SSV.Dock = DockStyle.Fill;
            dataGridViewNums_SSV.Location = new Point(6, 27);
            dataGridViewNums_SSV.Margin = new Padding(3, 4, 3, 4);
            dataGridViewNums_SSV.Name = "dataGridViewNums_SSV";
            dataGridViewNums_SSV.ReadOnly = true;
            dataGridViewNums_SSV.RowHeadersVisible = false;
            dataGridViewNums_SSV.RowHeadersWidth = 51;
            dataGridViewNums_SSV.Size = new Size(216, 413);
            dataGridViewNums_SSV.TabIndex = 0;
            // 
            // splitterCenter_SSV
            // 
            splitterCenter_SSV.Location = new Point(240, 127);
            splitterCenter_SSV.Margin = new Padding(3, 4, 3, 4);
            splitterCenter_SSV.Name = "splitterCenter_SSV";
            splitterCenter_SSV.Size = new Size(5, 461);
            splitterCenter_SSV.TabIndex = 2;
            splitterCenter_SSV.TabStop = false;
            // 
            // panelCenter_SSV
            // 
            panelCenter_SSV.Controls.Add(groupBoxChart_SSV);
            panelCenter_SSV.Dock = DockStyle.Fill;
            panelCenter_SSV.Location = new Point(245, 127);
            panelCenter_SSV.Margin = new Padding(3, 4, 3, 4);
            panelCenter_SSV.Name = "panelCenter_SSV";
            panelCenter_SSV.Padding = new Padding(6, 7, 6, 7);
            panelCenter_SSV.Size = new Size(651, 461);
            panelCenter_SSV.TabIndex = 3;
            // 
            // groupBoxChart_SSV
            // 
            groupBoxChart_SSV.Controls.Add(chartDiag_SSV);
            groupBoxChart_SSV.Dock = DockStyle.Fill;
            groupBoxChart_SSV.Location = new Point(6, 7);
            groupBoxChart_SSV.Margin = new Padding(3, 4, 3, 4);
            groupBoxChart_SSV.Name = "groupBoxChart_SSV";
            groupBoxChart_SSV.Padding = new Padding(6, 7, 6, 7);
            groupBoxChart_SSV.Size = new Size(639, 447);
            groupBoxChart_SSV.TabIndex = 0;
            groupBoxChart_SSV.TabStop = false;
            groupBoxChart_SSV.Text = "Диаграмма:";
            // 
            // chartDiag_SSV
            // 
            chartDiag_SSV.BackColor = Color.White;
            chartDiag_SSV.BorderStyle = BorderStyle.FixedSingle;
            chartDiag_SSV.Dock = DockStyle.Fill;
            chartDiag_SSV.Location = new Point(6, 27);
            chartDiag_SSV.Margin = new Padding(3, 4, 3, 4);
            chartDiag_SSV.Name = "chartDiag_SSV";
            chartDiag_SSV.Size = new Size(627, 413);
            chartDiag_SSV.TabIndex = 0;
            chartDiag_SSV.TabStop = false;
            chartDiag_SSV.Paint += chartDiag_SSV_Paint;
            // 
            // FormMain
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(896, 588);
            Controls.Add(panelCenter_SSV);
            Controls.Add(splitterCenter_SSV);
            Controls.Add(panelLeft_SSV);
            Controls.Add(panelTop_SSV);
            Margin = new Padding(3, 4, 3, 4);
            MinimumSize = new Size(912, 624);
            Name = "FormMain";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Спринт 6 | Таск 5 | Вариант 7 | Садыков С. В.";
            panelTop_SSV.ResumeLayout(false);
            groupBoxCondition_SSV.ResumeLayout(false);
            panelLeft_SSV.ResumeLayout(false);
            groupBoxOutput_SSV.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dataGridViewNums_SSV).EndInit();
            panelCenter_SSV.ResumeLayout(false);
            groupBoxChart_SSV.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)chartDiag_SSV).EndInit();
            ResumeLayout(false);
        }

        private System.Windows.Forms.Panel panelTop_SSV;
        private System.Windows.Forms.GroupBox groupBoxCondition_SSV;
        private System.Windows.Forms.Label labelConditionText_SSV;
        private System.Windows.Forms.Button buttonDone_SSV;
        private System.Windows.Forms.Button buttonOpenFile_SSV;
        private System.Windows.Forms.Button buttonHelp_SSV;
        private System.Windows.Forms.Panel panelLeft_SSV;
        private System.Windows.Forms.GroupBox groupBoxOutput_SSV;
        private System.Windows.Forms.DataGridView dataGridViewNums_SSV;
        private System.Windows.Forms.Splitter splitterCenter_SSV;
        private System.Windows.Forms.Panel panelCenter_SSV;
        private System.Windows.Forms.GroupBox groupBoxChart_SSV;
        private System.Windows.Forms.PictureBox chartDiag_SSV;
    }
}