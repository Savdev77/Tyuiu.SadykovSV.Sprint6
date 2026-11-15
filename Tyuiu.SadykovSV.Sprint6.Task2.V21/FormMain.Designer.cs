namespace Tyuiu.SadykovSV.Sprint6.Task2.V21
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
            this.groupBoxCondition_SSV = new System.Windows.Forms.GroupBox();
            this.labelConditionText_SSV = new System.Windows.Forms.Label();
            this.groupBoxInput_SSV = new System.Windows.Forms.GroupBox();
            this.textBoxStopStep_SSV = new System.Windows.Forms.TextBox();
            this.labelStopStep_SSV = new System.Windows.Forms.Label();
            this.textBoxStartStep_SSV = new System.Windows.Forms.TextBox();
            this.labelStartStep_SSV = new System.Windows.Forms.Label();
            this.groupBoxOutput_SSV = new System.Windows.Forms.GroupBox();
            this.labelResult_SSV = new System.Windows.Forms.Label();
            this.dataGridViewFunction_SSV = new System.Windows.Forms.DataGridView();
            this.columnX_SSV = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.columnY_SSV = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.buttonHelp_SSV = new System.Windows.Forms.Button();
            this.buttonDone_SSV = new System.Windows.Forms.Button();
            this.chartFunction_SSV = new System.Windows.Forms.PictureBox();
            this.groupBoxCondition_SSV.SuspendLayout();
            this.groupBoxInput_SSV.SuspendLayout();
            this.groupBoxOutput_SSV.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewFunction_SSV)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.chartFunction_SSV)).BeginInit();
            this.SuspendLayout();
            // 
            // groupBoxCondition_SSV
            // 
            this.groupBoxCondition_SSV.Controls.Add(this.labelConditionText_SSV);
            this.groupBoxCondition_SSV.Location = new System.Drawing.Point(12, 12);
            this.groupBoxCondition_SSV.Name = "groupBoxCondition_SSV";
            this.groupBoxCondition_SSV.Size = new System.Drawing.Size(375, 210);
            this.groupBoxCondition_SSV.TabIndex = 0;
            this.groupBoxCondition_SSV.TabStop = false;
            this.groupBoxCondition_SSV.Text = "Условие:";
            // 
            // labelConditionText_SSV
            // 
            this.labelConditionText_SSV.AutoSize = false;
            this.labelConditionText_SSV.Location = new System.Drawing.Point(10, 22);
            this.labelConditionText_SSV.Name = "labelConditionText_SSV";
            this.labelConditionText_SSV.Size = new System.Drawing.Size(355, 175);
            this.labelConditionText_SSV.TabIndex = 0;
            this.labelConditionText_SSV.Text = "Протабулировать функцию F(x) = cos(x) + cos(x)/(x + 2) - 3x на заданном диапазоне [-5; 5] с шагом 1. Произвести проверку деления на ноль (при делении на ноль вернуть значение 0). Результат вывести в таблицу DataGridView и построить график функции. Значения округлить до двух знаков после запятой.";
            this.labelConditionText_SSV.Click += new System.EventHandler(this.labelConditionText_SSV_Click);
            // 
            // groupBoxInput_SSV
            // 
            this.groupBoxInput_SSV.Controls.Add(this.textBoxStopStep_SSV);
            this.groupBoxInput_SSV.Controls.Add(this.labelStopStep_SSV);
            this.groupBoxInput_SSV.Controls.Add(this.textBoxStartStep_SSV);
            this.groupBoxInput_SSV.Controls.Add(this.labelStartStep_SSV);
            this.groupBoxInput_SSV.Location = new System.Drawing.Point(12, 228);
            this.groupBoxInput_SSV.Name = "groupBoxInput_SSV";
            this.groupBoxInput_SSV.Size = new System.Drawing.Size(220, 75);
            this.groupBoxInput_SSV.TabIndex = 1;
            this.groupBoxInput_SSV.TabStop = false;
            this.groupBoxInput_SSV.Text = "Ввод данных:";
            // 
            // labelStartStep_SSV
            // 
            this.labelStartStep_SSV.AutoSize = true;
            this.labelStartStep_SSV.Location = new System.Drawing.Point(10, 22);
            this.labelStartStep_SSV.Name = "labelStartStep_SSV";
            this.labelStartStep_SSV.Size = new System.Drawing.Size(70, 15);
            this.labelStartStep_SSV.TabIndex = 0;
            this.labelStartStep_SSV.Text = "Старт шага:";
            // 
            // textBoxStartStep_SSV
            // 
            this.textBoxStartStep_SSV.Location = new System.Drawing.Point(12, 42);
            this.textBoxStartStep_SSV.Name = "textBoxStartStep_SSV";
            this.textBoxStartStep_SSV.Size = new System.Drawing.Size(85, 23);
            this.textBoxStartStep_SSV.TabIndex = 1;
            this.textBoxStartStep_SSV.Text = "-5";
            this.textBoxStartStep_SSV.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.textBoxSteps_SSV_KeyPress);
            // 
            // labelStopStep_SSV
            // 
            this.labelStopStep_SSV.AutoSize = true;
            this.labelStopStep_SSV.Location = new System.Drawing.Point(115, 22);
            this.labelStopStep_SSV.Name = "labelStopStep_SSV";
            this.labelStopStep_SSV.Size = new System.Drawing.Size(74, 15);
            this.labelStopStep_SSV.TabIndex = 2;
            this.labelStopStep_SSV.Text = "Конец шага:";
            // 
            // textBoxStopStep_SSV
            // 
            this.textBoxStopStep_SSV.Location = new System.Drawing.Point(118, 42);
            this.textBoxStopStep_SSV.Name = "textBoxStopStep_SSV";
            this.textBoxStopStep_SSV.Size = new System.Drawing.Size(85, 23);
            this.textBoxStopStep_SSV.TabIndex = 3;
            this.textBoxStopStep_SSV.Text = "5";
            this.textBoxStopStep_SSV.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.textBoxSteps_SSV_KeyPress);
            // 
            // buttonHelp_SSV
            // 
            this.buttonHelp_SSV.BackColor = System.Drawing.Color.DeepSkyBlue;
            this.buttonHelp_SSV.Location = new System.Drawing.Point(240, 250);
            this.buttonHelp_SSV.Name = "buttonHelp_SSV";
            this.buttonHelp_SSV.Size = new System.Drawing.Size(68, 45);
            this.buttonHelp_SSV.TabIndex = 3;
            this.buttonHelp_SSV.Text = "Справка";
            this.buttonHelp_SSV.UseVisualStyleBackColor = false;
            this.buttonHelp_SSV.Click += new System.EventHandler(this.buttonHelp_SSV_Click);
            // 
            // buttonDone_SSV
            // 
            this.buttonDone_SSV.BackColor = System.Drawing.Color.Green;
            this.buttonDone_SSV.Location = new System.Drawing.Point(314, 250);
            this.buttonDone_SSV.Name = "buttonDone_SSV";
            this.buttonDone_SSV.Size = new System.Drawing.Size(73, 45);
            this.buttonDone_SSV.TabIndex = 4;
            this.buttonDone_SSV.Text = "Выполнить";
            this.buttonDone_SSV.UseVisualStyleBackColor = false;
            this.buttonDone_SSV.Click += new System.EventHandler(this.buttonDone_SSV_Click);
            this.buttonDone_SSV.MouseDown += new System.Windows.Forms.MouseEventHandler(this.buttonDone_SSV_MouseDown);
            this.buttonDone_SSV.MouseEnter += new System.EventHandler(this.buttonDone_SSV_MouseEnter);
            this.buttonDone_SSV.MouseLeave += new System.EventHandler(this.buttonDone_SSV_MouseLeave);
            // 
            // groupBoxOutput_SSV
            // 
            this.groupBoxOutput_SSV.Controls.Add(this.dataGridViewFunction_SSV);
            this.groupBoxOutput_SSV.Controls.Add(this.labelResult_SSV);
            this.groupBoxOutput_SSV.Location = new System.Drawing.Point(395, 12);
            this.groupBoxOutput_SSV.Name = "groupBoxOutput_SSV";
            this.groupBoxOutput_SSV.Size = new System.Drawing.Size(145, 291);
            this.groupBoxOutput_SSV.TabIndex = 2;
            this.groupBoxOutput_SSV.TabStop = false;
            this.groupBoxOutput_SSV.Text = "Вывод данных:";
            // 
            // labelResult_SSV
            // 
            this.labelResult_SSV.AutoSize = true;
            this.labelResult_SSV.Location = new System.Drawing.Point(10, 20);
            this.labelResult_SSV.Name = "labelResult_SSV";
            this.labelResult_SSV.Size = new System.Drawing.Size(65, 15);
            this.labelResult_SSV.TabIndex = 0;
            this.labelResult_SSV.Text = "Результат:";
            // 
            // dataGridViewFunction_SSV
            // 
            this.dataGridViewFunction_SSV.AllowUserToAddRows = false;
            this.dataGridViewFunction_SSV.AllowUserToDeleteRows = false;
            this.dataGridViewFunction_SSV.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridViewFunction_SSV.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.columnX_SSV,
            this.columnY_SSV});
            this.dataGridViewFunction_SSV.Location = new System.Drawing.Point(10, 40);
            this.dataGridViewFunction_SSV.Name = "dataGridViewFunction_SSV";
            this.dataGridViewFunction_SSV.ReadOnly = true;
            this.dataGridViewFunction_SSV.RowHeadersVisible = false;
            this.dataGridViewFunction_SSV.Size = new System.Drawing.Size(125, 240);
            this.dataGridViewFunction_SSV.TabIndex = 1;
            // 
            // columnX_SSV
            // 
            this.columnX_SSV.HeaderText = "X";
            this.columnX_SSV.Name = "columnX_SSV";
            this.columnX_SSV.ReadOnly = true;
            this.columnX_SSV.Width = 50;
            // 
            // columnY_SSV
            // 
            this.columnY_SSV.HeaderText = "f(x)";
            this.columnY_SSV.Name = "columnY_SSV";
            this.columnY_SSV.ReadOnly = true;
            this.columnY_SSV.Width = 50;
            // 
            // chartFunction_SSV
            // 
            this.chartFunction_SSV.BackColor = System.Drawing.Color.White;
            this.chartFunction_SSV.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.chartFunction_SSV.Location = new System.Drawing.Point(548, 18);
            this.chartFunction_SSV.Name = "chartFunction_SSV";
            this.chartFunction_SSV.Size = new System.Drawing.Size(295, 285);
            this.chartFunction_SSV.TabIndex = 5;
            this.chartFunction_SSV.TabStop = false;
            this.chartFunction_SSV.Paint += new System.Windows.Forms.PaintEventHandler(this.chartFunction_SSV_Paint);
            // 
            // FormMain
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(855, 315);
            this.Controls.Add(this.chartFunction_SSV);
            this.Controls.Add(this.buttonDone_SSV);
            this.Controls.Add(this.buttonHelp_SSV);
            this.Controls.Add(this.groupBoxOutput_SSV);
            this.Controls.Add(this.groupBoxInput_SSV);
            this.Controls.Add(this.groupBoxCondition_SSV);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "FormMain";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Спринт 6 | Таск 2 | Вариант 21 | Садыков С. В.";
            this.groupBoxCondition_SSV.ResumeLayout(false);
            this.groupBoxInput_SSV.ResumeLayout(false);
            this.groupBoxInput_SSV.PerformLayout();
            this.groupBoxOutput_SSV.ResumeLayout(false);
            this.groupBoxOutput_SSV.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewFunction_SSV)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.chartFunction_SSV)).EndInit();
            this.ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.GroupBox groupBoxCondition_SSV;
        private System.Windows.Forms.Label labelConditionText_SSV;
        private System.Windows.Forms.GroupBox groupBoxInput_SSV;
        private System.Windows.Forms.TextBox textBoxStopStep_SSV;
        private System.Windows.Forms.Label labelStopStep_SSV;
        private System.Windows.Forms.TextBox textBoxStartStep_SSV;
        private System.Windows.Forms.Label labelStartStep_SSV;
        private System.Windows.Forms.GroupBox groupBoxOutput_SSV;
        private System.Windows.Forms.Label labelResult_SSV;
        private System.Windows.Forms.DataGridView dataGridViewFunction_SSV;
        private System.Windows.Forms.DataGridViewTextBoxColumn columnX_SSV;
        private System.Windows.Forms.DataGridViewTextBoxColumn columnY_SSV;
        private System.Windows.Forms.Button buttonHelp_SSV;
        private System.Windows.Forms.Button buttonDone_SSV;
        private System.Windows.Forms.PictureBox chartFunction_SSV;
    }
}