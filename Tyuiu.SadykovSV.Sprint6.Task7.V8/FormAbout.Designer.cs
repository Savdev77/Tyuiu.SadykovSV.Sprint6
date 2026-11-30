namespace Tyuiu.SadykovSV.Sprint6.Task7.V8
{
    partial class FormAbout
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
            pictureBoxAvatar_SSV = new PictureBox();
            labelInfo_SSV = new Label();
            buttonOK_SSV = new Button();
            ((System.ComponentModel.ISupportInitialize)pictureBoxAvatar_SSV).BeginInit();
            SuspendLayout();
            // 
            // pictureBoxAvatar_SSV
            // 
            pictureBoxAvatar_SSV.BorderStyle = BorderStyle.FixedSingle;
            pictureBoxAvatar_SSV.Image = Properties.Resources._97110_50709;
            pictureBoxAvatar_SSV.Location = new Point(18, 21);
            pictureBoxAvatar_SSV.Margin = new Padding(3, 4, 3, 4);
            pictureBoxAvatar_SSV.Name = "pictureBoxAvatar_SSV";
            pictureBoxAvatar_SSV.Size = new Size(125, 159);
            pictureBoxAvatar_SSV.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBoxAvatar_SSV.TabIndex = 0;
            pictureBoxAvatar_SSV.TabStop = false;
            // 
            // labelInfo_SSV
            // 
            labelInfo_SSV.AutoSize = true;
            labelInfo_SSV.Location = new System.Drawing.Point(160, 16);
            labelInfo_SSV.Name = "labelInfo_SSV";
            labelInfo_SSV.TabIndex = 1;
            labelInfo_SSV.Text = "Разработчик: Садыков Савелий Вадимович\r\nГруппа: ПИНб-26-1\r\nСпринт 6 | Таск 7 | Вариант 8\r\n\r\nОбработка матриц из CSV-файлов в WinForms.";
            // 
            // buttonOK_SSV
            // 
            buttonOK_SSV.Cursor = Cursors.Hand;
            buttonOK_SSV.Location = new System.Drawing.Point(415, 145);
            buttonOK_SSV.Margin = new Padding(3, 4, 3, 4);
            buttonOK_SSV.Name = "buttonOK_SSV";
            buttonOK_SSV.Size = new Size(97, 37);
            buttonOK_SSV.TabIndex = 2;
            buttonOK_SSV.Text = "ОК";
            buttonOK_SSV.UseVisualStyleBackColor = true;
            buttonOK_SSV.Click += buttonOK_SSV_Click;
            // 
            // FormAbout
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new System.Drawing.Size(520, 190);
            Controls.Add(buttonOK_SSV);
            Controls.Add(labelInfo_SSV);
            Controls.Add(pictureBoxAvatar_SSV);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            Margin = new Padding(3, 4, 3, 4);
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "FormAbout";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "О программе";
            ((System.ComponentModel.ISupportInitialize)pictureBoxAvatar_SSV).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.PictureBox pictureBoxAvatar_SSV;
        private System.Windows.Forms.Label labelInfo_SSV;
        private System.Windows.Forms.Button buttonOK_SSV;
    }
}