using System.Diagnostics;
using Tyuiu.SadykovSV.Sprint6.Task5.V7.Lib;

namespace Tyuiu.SadykovSV.Sprint6.Task5.V7
{
    public partial class FormMain : Form
    {
        public FormMain()
        {
            InitializeComponent();
        }

        DataService ds = new DataService();
        string path = $@"{Directory.GetCurrentDirectory()}\InPutDataFileTask5V7.txt";
        private List<double> chartValues = new List<double>();

        private void buttonDone_SSV_Click(object sender, EventArgs e)
        {
            try
            {
                dataGridViewNums_SSV.ColumnCount = 2;
                dataGridViewNums_SSV.Columns[0].Width = 35;
                dataGridViewNums_SSV.Columns[1].Width = 80;
                dataGridViewNums_SSV.Columns[0].HeaderText = "№";
                dataGridViewNums_SSV.Columns[1].HeaderText = "Значение";

                dataGridViewNums_SSV.Rows.Clear();
                chartValues.Clear();

                double[] numsMass = ds.LoadFromDataFile(path);

                for (int i = 0; i < numsMass.Length; i++)
                {
                    dataGridViewNums_SSV.Rows.Add(Convert.ToString(i), Convert.ToString(numsMass[i]));
                    chartValues.Add(numsMass[i]);
                }

                chartDiag_SSV.Invalidate();
            }
            catch
            {
                MessageBox.Show("Ошибка при чтении файла. Проверьте наличие InPutDataFileTask5V7.txt.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void buttonOpenFile_SSV_Click(object sender, EventArgs e)
        {
            try
            {
                Process txt = new Process();
                txt.StartInfo.FileName = "notepad.exe";
                txt.StartInfo.Arguments = path;
                txt.Start();
            }
            catch
            {
                MessageBox.Show("Не удалось открыть файл в Блокноте.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void buttonHelp_SSV_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Таск 5 выполнил студент группы ПИНб-26-1 Садыков Савелий Вадимович", "Сообщение", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void chartDiag_SSV_Paint(object sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
            g.Clear(Color.White);

            int w = chartDiag_SSV.Width;
            int h = chartDiag_SSV.Height;

            using (Font titleFont = new Font("Segoe UI", 10f, FontStyle.Bold))
            using (Font axisFont = new Font("Segoe UI", 8.5f))
            using (Font tickFont = new Font("Segoe UI", 7.5f))
            using (Pen gridPen = new Pen(Color.LightGray, 1f))
            using (Pen axisPen = new Pen(Color.Black, 1.5f))
            using (Brush barBrush = new SolidBrush(Color.RoyalBlue))
            {
                string title = "Диаграмма значений (> 5)";
                SizeF titleSize = g.MeasureString(title, titleFont);
                g.DrawString(title, titleFont, Brushes.Black, (w - titleSize.Width) / 2, 8);

                int left = 52, right = w - 20, top = 36, bottom = h - 42;
                int plotW = right - left;
                int plotH = bottom - top;

                if (plotW <= 10 || plotH <= 10)
                {
                    return;
                }

                g.DrawRectangle(Pens.Gray, left, top, plotW, plotH);
                g.DrawString("Ось X (индекс)", axisFont, Brushes.Black, left + plotW / 2 - 40, bottom + 20);
                g.DrawString("Ось Y", axisFont, Brushes.Black, 4, top + plotH / 2 - 8);

                if (chartValues.Count == 0)
                {
                    return;
                }

                double maxY = 0;
                foreach (double val in chartValues)
                {
                    if (val > maxY) maxY = val;
                }
                if (maxY <= 0) maxY = 10;
                maxY = Math.Ceiling(maxY / 5.0) * 5.0;

                int ySteps = 5;
                for (int i = 0; i <= ySteps; i++)
                {
                    double valY = maxY * i / ySteps;
                    float py = bottom - (float)(valY / maxY) * plotH;
                    g.DrawLine(gridPen, left, py, right, py);
                    g.DrawString(valY.ToString("0.##"), tickFont, Brushes.Black, 10, py - 7);
                }

                g.DrawLine(axisPen, left, bottom, right, bottom);
                g.DrawLine(axisPen, left, top, left, bottom);

                float stepX = (float)plotW / chartValues.Count;
                float barW = Math.Max(8f, stepX * 0.6f);

                for (int i = 0; i < chartValues.Count; i++)
                {
                    float barH = (float)(chartValues[i] / maxY) * plotH;
                    float bx = left + i * stepX + (stepX - barW) / 2f;
                    float by = bottom - barH;

                    g.FillRectangle(barBrush, bx, by, barW, barH);
                    g.DrawRectangle(Pens.Navy, bx, by, barW, barH);
                    g.DrawString(i.ToString(), tickFont, Brushes.Black, bx + barW / 2f - 4, bottom + 4);
                }
            }
        }
    }
}