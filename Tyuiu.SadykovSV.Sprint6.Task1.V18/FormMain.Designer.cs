namespace Tyuiu.SadykovSV.Sprint6.Task1.V18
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
            groupBoxCondition_SSV = new GroupBox();
            labelConditionText_SSV = new Label();
            groupBoxInput_SSV = new GroupBox();
            textBoxStopStep_SSV = new TextBox();
            labelStopStep_SSV = new Label();
            textBoxStartStep_SSV = new TextBox();
            labelStartStep_SSV = new Label();
            groupBoxOutput_SSV = new GroupBox();
            textBoxResult_SSV = new TextBox();
            labelResult_SSV = new Label();
            buttonHelp_SSV = new Button();
            buttonExecute_SSV = new Button();
            groupBoxCondition_SSV.SuspendLayout();
            groupBoxInput_SSV.SuspendLayout();
            groupBoxOutput_SSV.SuspendLayout();
            SuspendLayout();
            // 
            // groupBoxCondition_SSV
            // 
            groupBoxCondition_SSV.Controls.Add(labelConditionText_SSV);
            groupBoxCondition_SSV.Location = new Point(14, 16);
            groupBoxCondition_SSV.Margin = new Padding(3, 4, 3, 4);
            groupBoxCondition_SSV.Name = "groupBoxCondition_SSV";
            groupBoxCondition_SSV.Padding = new Padding(3, 4, 3, 4);
            groupBoxCondition_SSV.Size = new Size(411, 160);
            groupBoxCondition_SSV.TabIndex = 0;
            groupBoxCondition_SSV.TabStop = false;
            groupBoxCondition_SSV.Text = "Условие:";
            // 
            // labelConditionText_SSV
            // 
            labelConditionText_SSV.Location = new Point(17, 32);
            labelConditionText_SSV.Name = "labelConditionText_SSV";
            labelConditionText_SSV.Size = new Size(388, 124);
            labelConditionText_SSV.TabIndex = 0;
            labelConditionText_SSV.Text = "Написать программу, которая выводит таблицу значений функции F(x) = (2sin(x)) / (3x + 1,2) +cos(x) - 7x * 2 на заданном диапазоне[-5; 5] с шагом 1.";
            // 
            // groupBoxInput_SSV
            // 
            groupBoxInput_SSV.Controls.Add(textBoxStopStep_SSV);
            groupBoxInput_SSV.Controls.Add(labelStopStep_SSV);
            groupBoxInput_SSV.Controls.Add(textBoxStartStep_SSV);
            groupBoxInput_SSV.Controls.Add(labelStartStep_SSV);
            groupBoxInput_SSV.Location = new Point(14, 187);
            groupBoxInput_SSV.Margin = new Padding(3, 4, 3, 4);
            groupBoxInput_SSV.Name = "groupBoxInput_SSV";
            groupBoxInput_SSV.Padding = new Padding(3, 4, 3, 4);
            groupBoxInput_SSV.Size = new Size(411, 133);
            groupBoxInput_SSV.TabIndex = 1;
            groupBoxInput_SSV.TabStop = false;
            groupBoxInput_SSV.Text = "Ввод данных:";
            // 
            // textBoxStopStep_SSV
            // 
            textBoxStopStep_SSV.Location = new Point(226, 60);
            textBoxStopStep_SSV.Margin = new Padding(3, 4, 3, 4);
            textBoxStopStep_SSV.Name = "textBoxStopStep_SSV";
            textBoxStopStep_SSV.Size = new Size(137, 27);
            textBoxStopStep_SSV.TabIndex = 3;
            textBoxStopStep_SSV.Text = "5";
            textBoxStopStep_SSV.KeyPress += textBoxSteps_SSV_KeyPress;
            // 
            // labelStopStep_SSV
            // 
            labelStopStep_SSV.AutoSize = true;
            labelStopStep_SSV.Location = new Point(223, 33);
            labelStopStep_SSV.Name = "labelStopStep_SSV";
            labelStopStep_SSV.Size = new Size(94, 20);
            labelStopStep_SSV.TabIndex = 2;
            labelStopStep_SSV.Text = "Конец шага:";
            // 
            // textBoxStartStep_SSV
            // 
            textBoxStartStep_SSV.Location = new Point(21, 60);
            textBoxStartStep_SSV.Margin = new Padding(3, 4, 3, 4);
            textBoxStartStep_SSV.Name = "textBoxStartStep_SSV";
            textBoxStartStep_SSV.Size = new Size(137, 27);
            textBoxStartStep_SSV.TabIndex = 1;
            textBoxStartStep_SSV.Text = "-5";
            textBoxStartStep_SSV.KeyPress += textBoxSteps_SSV_KeyPress;
            // 
            // labelStartStep_SSV
            // 
            labelStartStep_SSV.AutoSize = true;
            labelStartStep_SSV.Location = new Point(17, 33);
            labelStartStep_SSV.Name = "labelStartStep_SSV";
            labelStartStep_SSV.Size = new Size(88, 20);
            labelStartStep_SSV.TabIndex = 0;
            labelStartStep_SSV.Text = "Старт шага:";
            // 
            // groupBoxOutput_SSV
            // 
            groupBoxOutput_SSV.Controls.Add(textBoxResult_SSV);
            groupBoxOutput_SSV.Controls.Add(labelResult_SSV);
            groupBoxOutput_SSV.Location = new Point(446, 16);
            groupBoxOutput_SSV.Margin = new Padding(3, 4, 3, 4);
            groupBoxOutput_SSV.Name = "groupBoxOutput_SSV";
            groupBoxOutput_SSV.Padding = new Padding(3, 4, 3, 4);
            groupBoxOutput_SSV.Size = new Size(297, 387);
            groupBoxOutput_SSV.TabIndex = 2;
            groupBoxOutput_SSV.TabStop = false;
            groupBoxOutput_SSV.Text = "Вывод данных:";
            // 
            // textBoxResult_SSV
            // 
            textBoxResult_SSV.Font = new Font("Consolas", 9.75F);
            textBoxResult_SSV.Location = new Point(17, 67);
            textBoxResult_SSV.Margin = new Padding(3, 4, 3, 4);
            textBoxResult_SSV.Multiline = true;
            textBoxResult_SSV.Name = "textBoxResult_SSV";
            textBoxResult_SSV.ReadOnly = true;
            textBoxResult_SSV.ScrollBars = ScrollBars.Vertical;
            textBoxResult_SSV.Size = new Size(262, 312);
            textBoxResult_SSV.TabIndex = 1;
            // 
            // labelResult_SSV
            // 
            labelResult_SSV.AutoSize = true;
            labelResult_SSV.Location = new Point(17, 29);
            labelResult_SSV.Name = "labelResult_SSV";
            labelResult_SSV.Size = new Size(78, 20);
            labelResult_SSV.TabIndex = 0;
            labelResult_SSV.Text = "Результат:";
            // 
            // buttonHelp_SSV
            // 
            buttonHelp_SSV.BackColor = Color.DeepSkyBlue;
            buttonHelp_SSV.Location = new Point(14, 340);
            buttonHelp_SSV.Margin = new Padding(3, 4, 3, 4);
            buttonHelp_SSV.Name = "buttonHelp_SSV";
            buttonHelp_SSV.Size = new Size(137, 60);
            buttonHelp_SSV.TabIndex = 3;
            buttonHelp_SSV.Text = "Справка";
            buttonHelp_SSV.UseVisualStyleBackColor = false;
            buttonHelp_SSV.Click += buttonHelp_SSV_Click;
            // 
            // buttonExecute_SSV
            // 
            buttonExecute_SSV.BackColor = Color.LightGreen;
            buttonExecute_SSV.Location = new Point(240, 340);
            buttonExecute_SSV.Margin = new Padding(3, 4, 3, 4);
            buttonExecute_SSV.Name = "buttonExecute_SSV";
            buttonExecute_SSV.Size = new Size(185, 60);
            buttonExecute_SSV.TabIndex = 4;
            buttonExecute_SSV.Text = "Выполнить";
            buttonExecute_SSV.UseVisualStyleBackColor = false;
            buttonExecute_SSV.Click += buttonExecute_SSV_Click;
            // 
            // FormMain
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(760, 420);
            Controls.Add(buttonExecute_SSV);
            Controls.Add(buttonHelp_SSV);
            Controls.Add(groupBoxOutput_SSV);
            Controls.Add(groupBoxInput_SSV);
            Controls.Add(groupBoxCondition_SSV);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            Margin = new Padding(3, 4, 3, 4);
            MaximizeBox = false;
            Name = "FormMain";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Спринт 6 | Таск 1 | Вариант 18 | Садыков С. В.";
            groupBoxCondition_SSV.ResumeLayout(false);
            groupBoxInput_SSV.ResumeLayout(false);
            groupBoxInput_SSV.PerformLayout();
            groupBoxOutput_SSV.ResumeLayout(false);
            groupBoxOutput_SSV.PerformLayout();
            ResumeLayout(false);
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
        private System.Windows.Forms.TextBox textBoxResult_SSV;
        private System.Windows.Forms.Label labelResult_SSV;
        private System.Windows.Forms.Button buttonHelp_SSV;
        private System.Windows.Forms.Button buttonExecute_SSV;
    }
}