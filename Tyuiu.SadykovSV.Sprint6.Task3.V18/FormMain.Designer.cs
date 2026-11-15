namespace Tyuiu.SadykovSV.Sprint6.Task3.V18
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
            this.dataGridViewMatrix_SSV = new System.Windows.Forms.DataGridView();
            this.textBoxCondition_SSV = new System.Windows.Forms.TextBox();
            this.groupBoxOutput_SSV = new System.Windows.Forms.GroupBox();
            this.dataGridViewResult_SSV = new System.Windows.Forms.DataGridView();
            this.labelResult_SSV = new System.Windows.Forms.Label();
            this.buttonHelp_SSV = new System.Windows.Forms.Button();
            this.buttonDone_SSV = new System.Windows.Forms.Button();
            this.groupBoxCondition_SSV.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewMatrix_SSV)).BeginInit();
            this.groupBoxOutput_SSV.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewResult_SSV)).BeginInit();
            this.SuspendLayout();
            this.groupBoxCondition_SSV.Controls.Add(this.dataGridViewMatrix_SSV);
            this.groupBoxCondition_SSV.Controls.Add(this.textBoxCondition_SSV);
            this.groupBoxCondition_SSV.Location = new System.Drawing.Point(12, 12);
            this.groupBoxCondition_SSV.Name = "groupBoxCondition_SSV";
            this.groupBoxCondition_SSV.Size = new System.Drawing.Size(440, 290);
            this.groupBoxCondition_SSV.TabIndex = 0;
            this.groupBoxCondition_SSV.TabStop = false;
            this.groupBoxCondition_SSV.Text = "Условие";
            this.textBoxCondition_SSV.Location = new System.Drawing.Point(12, 25);
            this.textBoxCondition_SSV.Multiline = true;
            this.textBoxCondition_SSV.Name = "textBoxCondition_SSV";
            this.textBoxCondition_SSV.ReadOnly = true;
            this.textBoxCondition_SSV.Size = new System.Drawing.Size(205, 250);
            this.textBoxCondition_SSV.TabIndex = 0;
            this.textBoxCondition_SSV.Text = "Дан массив 5 на 5 элементов:\r\n-19  -19   1   18    7\r\n  5    3  -4   -6  -12\r\n-15    6   2    2  -14\r\n -9  -10  15   -5   -6\r\n-13  -15  -9    7    1\r\n\r\nЗаменить четные значения в четвертой строке на 0.";
            this.dataGridViewMatrix_SSV.AllowUserToAddRows = false;
            this.dataGridViewMatrix_SSV.AllowUserToDeleteRows = false;
            this.dataGridViewMatrix_SSV.ColumnHeadersVisible = false;
            this.dataGridViewMatrix_SSV.Location = new System.Drawing.Point(225, 25);
            this.dataGridViewMatrix_SSV.Name = "dataGridViewMatrix_SSV";
            this.dataGridViewMatrix_SSV.ReadOnly = true;
            this.dataGridViewMatrix_SSV.RowHeadersVisible = false;
            this.dataGridViewMatrix_SSV.Size = new System.Drawing.Size(200, 250);
            this.dataGridViewMatrix_SSV.TabIndex = 1;
            this.groupBoxOutput_SSV.Controls.Add(this.dataGridViewResult_SSV);
            this.groupBoxOutput_SSV.Controls.Add(this.labelResult_SSV);
            this.groupBoxOutput_SSV.Location = new System.Drawing.Point(460, 12);
            this.groupBoxOutput_SSV.Name = "groupBoxOutput_SSV";
            this.groupBoxOutput_SSV.Size = new System.Drawing.Size(225, 240);
            this.groupBoxOutput_SSV.TabIndex = 1;
            this.groupBoxOutput_SSV.TabStop = false;
            this.groupBoxOutput_SSV.Text = "Вывод данных";
            this.labelResult_SSV.AutoSize = true;
            this.labelResult_SSV.Location = new System.Drawing.Point(10, 20);
            this.labelResult_SSV.Name = "labelResult_SSV";
            this.labelResult_SSV.Size = new System.Drawing.Size(62, 15);
            this.labelResult_SSV.TabIndex = 0;
            this.labelResult_SSV.Text = "Результат:";
            this.dataGridViewResult_SSV.AllowUserToAddRows = false;
            this.dataGridViewResult_SSV.AllowUserToDeleteRows = false;
            this.dataGridViewResult_SSV.ColumnHeadersVisible = false;
            this.dataGridViewResult_SSV.Location = new System.Drawing.Point(12, 42);
            this.dataGridViewResult_SSV.Name = "dataGridViewResult_SSV";
            this.dataGridViewResult_SSV.ReadOnly = true;
            this.dataGridViewResult_SSV.RowHeadersVisible = false;
            this.dataGridViewResult_SSV.Size = new System.Drawing.Size(200, 185);
            this.dataGridViewResult_SSV.TabIndex = 1;
            this.buttonHelp_SSV.Location = new System.Drawing.Point(460, 265);
            this.buttonHelp_SSV.Name = "buttonHelp_SSV";
            this.buttonHelp_SSV.Size = new System.Drawing.Size(45, 37);
            this.buttonHelp_SSV.TabIndex = 2;
            this.buttonHelp_SSV.Text = "?";
            this.buttonHelp_SSV.UseVisualStyleBackColor = true;
            this.buttonHelp_SSV.Click += new System.EventHandler(this.buttonHelp_SSV_Click);
            this.buttonDone_SSV.Location = new System.Drawing.Point(515, 265);
            this.buttonDone_SSV.Name = "buttonDone_SSV";
            this.buttonDone_SSV.Size = new System.Drawing.Size(170, 37);
            this.buttonDone_SSV.TabIndex = 3;
            this.buttonDone_SSV.Text = "Выполнить";
            this.buttonDone_SSV.UseVisualStyleBackColor = true;
            this.buttonDone_SSV.Click += new System.EventHandler(this.buttonDone_SSV_Click);
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(697, 315);
            this.Controls.Add(this.buttonDone_SSV);
            this.Controls.Add(this.buttonHelp_SSV);
            this.Controls.Add(this.groupBoxOutput_SSV);
            this.Controls.Add(this.groupBoxCondition_SSV);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "FormMain";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Спринт 6 | Таск 3 | Вариант 18 | Садыков С. В.";
            this.Load += new System.EventHandler(this.FormMain_Load);
            this.groupBoxCondition_SSV.ResumeLayout(false);
            this.groupBoxCondition_SSV.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewMatrix_SSV)).EndInit();
            this.groupBoxOutput_SSV.ResumeLayout(false);
            this.groupBoxOutput_SSV.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewResult_SSV)).EndInit();
            this.ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.GroupBox groupBoxCondition_SSV;
        private System.Windows.Forms.DataGridView dataGridViewMatrix_SSV;
        private System.Windows.Forms.TextBox textBoxCondition_SSV;
        private System.Windows.Forms.GroupBox groupBoxOutput_SSV;
        private System.Windows.Forms.DataGridView dataGridViewResult_SSV;
        private System.Windows.Forms.Label labelResult_SSV;
        private System.Windows.Forms.Button buttonHelp_SSV;
        private System.Windows.Forms.Button buttonDone_SSV;
    }
}