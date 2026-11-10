namespace Tyuiu.SadykovSV.Sprint6.Task0.V6
{
    partial class FormMain
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            groupBoxCondition_SSV = new GroupBox();
            TextBoxTask_SSV = new TextBox();
            pictureBoxFormula_SSV = new PictureBox();
            groupBoxInput_SSV = new GroupBox();
            textBoxVarX_SSV = new TextBox();
            labelVarX_SSV = new Label();
            groupBoxOutput_SSV = new GroupBox();
            textBoxResult_SSV = new TextBox();
            labelResultText_SSV = new Label();
            buttonExecute_SSV = new Button();
            buttonHelp_SSV = new Button();
            groupBoxCondition_SSV.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBoxFormula_SSV).BeginInit();
            groupBoxInput_SSV.SuspendLayout();
            groupBoxOutput_SSV.SuspendLayout();
            SuspendLayout();
            // 
            // groupBoxCondition_SSV
            // 
            groupBoxCondition_SSV.Controls.Add(TextBoxTask_SSV);
            groupBoxCondition_SSV.Controls.Add(pictureBoxFormula_SSV);
            groupBoxCondition_SSV.Location = new Point(12, 27);
            groupBoxCondition_SSV.Name = "groupBoxCondition_SSV";
            groupBoxCondition_SSV.Size = new Size(562, 206);
            groupBoxCondition_SSV.TabIndex = 0;
            groupBoxCondition_SSV.TabStop = false;
            groupBoxCondition_SSV.Text = "Условие";
            // 
            // TextBoxTask_SSV
            // 
            TextBoxTask_SSV.Location = new Point(6, 26);
            TextBoxTask_SSV.Multiline = true;
            TextBoxTask_SSV.Name = "TextBoxTask_SSV";
            TextBoxTask_SSV.ReadOnly = true;
            TextBoxTask_SSV.Size = new Size(411, 174);
            TextBoxTask_SSV.TabIndex = 1;
            TextBoxTask_SSV.Text = "Дано выражение вычислить его значение при x = 3, результат вывести в TextBox. Округлить до трёх знаков после запятой.\r\n";
            // 
            // pictureBoxFormula_SSV
            // 
            pictureBoxFormula_SSV.Image = Properties.Resources.загрузка;
            pictureBoxFormula_SSV.Location = new Point(423, 26);
            pictureBoxFormula_SSV.Name = "pictureBoxFormula_SSV";
            pictureBoxFormula_SSV.Size = new Size(133, 55);
            pictureBoxFormula_SSV.SizeMode = PictureBoxSizeMode.AutoSize;
            pictureBoxFormula_SSV.TabIndex = 0;
            pictureBoxFormula_SSV.TabStop = false;
            // 
            // groupBoxInput_SSV
            // 
            groupBoxInput_SSV.Controls.Add(textBoxVarX_SSV);
            groupBoxInput_SSV.Controls.Add(labelVarX_SSV);
            groupBoxInput_SSV.Location = new Point(10, 239);
            groupBoxInput_SSV.Name = "groupBoxInput_SSV";
            groupBoxInput_SSV.Size = new Size(304, 125);
            groupBoxInput_SSV.TabIndex = 1;
            groupBoxInput_SSV.TabStop = false;
            groupBoxInput_SSV.Text = "Ввод данных";
            // 
            // textBoxVarX_SSV
            // 
            textBoxVarX_SSV.Location = new Point(77, 66);
            textBoxVarX_SSV.Name = "textBoxVarX_SSV";
            textBoxVarX_SSV.Size = new Size(137, 27);
            textBoxVarX_SSV.TabIndex = 1;
            textBoxVarX_SSV.KeyPress += textBoxVarX_SSV_KeyPress;
            // 
            // labelVarX_SSV
            // 
            labelVarX_SSV.AutoSize = true;
            labelVarX_SSV.Location = new Point(88, 43);
            labelVarX_SSV.Name = "labelVarX_SSV";
            labelVarX_SSV.Size = new Size(111, 20);
            labelVarX_SSV.TabIndex = 0;
            labelVarX_SSV.Text = "Переменная X";
            // 
            // groupBoxOutput_SSV
            // 
            groupBoxOutput_SSV.Controls.Add(textBoxResult_SSV);
            groupBoxOutput_SSV.Controls.Add(labelResultText_SSV);
            groupBoxOutput_SSV.Location = new Point(320, 239);
            groupBoxOutput_SSV.Name = "groupBoxOutput_SSV";
            groupBoxOutput_SSV.Size = new Size(254, 125);
            groupBoxOutput_SSV.TabIndex = 2;
            groupBoxOutput_SSV.TabStop = false;
            groupBoxOutput_SSV.Text = "Вывод данных";
            // 
            // textBoxResult_SSV
            // 
            textBoxResult_SSV.Location = new Point(59, 66);
            textBoxResult_SSV.Name = "textBoxResult_SSV";
            textBoxResult_SSV.ReadOnly = true;
            textBoxResult_SSV.Size = new Size(138, 27);
            textBoxResult_SSV.TabIndex = 1;
            // 
            // labelResultText_SSV
            // 
            labelResultText_SSV.AutoSize = true;
            labelResultText_SSV.Location = new Point(90, 43);
            labelResultText_SSV.Name = "labelResultText_SSV";
            labelResultText_SSV.Size = new Size(75, 20);
            labelResultText_SSV.TabIndex = 0;
            labelResultText_SSV.Text = "Результат";
            // 
            // buttonExecute_SSV
            // 
            buttonExecute_SSV.FlatStyle = FlatStyle.System;
            buttonExecute_SSV.Location = new Point(379, 381);
            buttonExecute_SSV.Name = "buttonExecute_SSV";
            buttonExecute_SSV.Size = new Size(195, 52);
            buttonExecute_SSV.TabIndex = 3;
            buttonExecute_SSV.Text = "Выполнить";
            buttonExecute_SSV.UseVisualStyleBackColor = true;
            buttonExecute_SSV.Click += buttonExecute_SSV_Click;
            // 
            // buttonHelp_SSV
            // 
            buttonHelp_SSV.FlatStyle = FlatStyle.Flat;
            buttonHelp_SSV.Location = new Point(320, 381);
            buttonHelp_SSV.Name = "buttonHelp_SSV";
            buttonHelp_SSV.Size = new Size(53, 52);
            buttonHelp_SSV.TabIndex = 4;
            buttonHelp_SSV.Text = "?";
            buttonHelp_SSV.UseVisualStyleBackColor = true;
            buttonHelp_SSV.Click += buttonHelp_SSV_Click;
            // 
            // FormMain
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(584, 443);
            Controls.Add(buttonHelp_SSV);
            Controls.Add(buttonExecute_SSV);
            Controls.Add(groupBoxOutput_SSV);
            Controls.Add(groupBoxInput_SSV);
            Controls.Add(groupBoxCondition_SSV);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "FormMain";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Спринт 6 | Таск 0 | Вариант 6 | Садыков С. В.";
            groupBoxCondition_SSV.ResumeLayout(false);
            groupBoxCondition_SSV.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBoxFormula_SSV).EndInit();
            groupBoxInput_SSV.ResumeLayout(false);
            groupBoxInput_SSV.PerformLayout();
            groupBoxOutput_SSV.ResumeLayout(false);
            groupBoxOutput_SSV.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private GroupBox groupBoxCondition_SSV;
        private PictureBox pictureBoxFormula_SSV;
        private GroupBox groupBoxInput_SSV;
        private TextBox textBoxVarX_SSV;
        private Label labelVarX_SSV;
        private GroupBox groupBoxOutput_SSV;
        private Label labelResultText_SSV;
        private TextBox textBoxResult_SSV;
        private Button buttonExecute_SSV;
        private Button buttonHelp_SSV;
        private TextBox TextBoxTask_SSV;
    }
}
