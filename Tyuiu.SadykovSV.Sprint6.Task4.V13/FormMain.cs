using System.Diagnostics;
using Tyuiu.SadykovSV.Sprint6.Task4.V13.Lib;

namespace Tyuiu.SadykovSV.Sprint6.Task4.V13
{
    public partial class FormMain : Form
    {
        public FormMain()
        {
            InitializeComponent();
        }

        DataService ds = new DataService();
        private List<PointF> chartPoints = new List<PointF>();

        private void buttonDone_SSV_Click(object sender, EventArgs e)
        {
            try
            {
                int startStep = Convert.ToInt32(textBoxStartStep_SSV.Text);
                int stopStep = Convert.ToInt32(textBoxStopStep_SSV.Text);

                int len = ds.GetMassFunction(startStep, stopStep).Length;
                double[] valueArray = new double[len];
                valueArray = ds.GetMassFunction(startStep, stopStep);

                textBoxResult_SSV.Text = "";
                chartPoints.Clear();

                for (int i = 0; i <= len - 1; i++)
                {
                    chartPoints.Add(new PointF(startStep, (float)valueArray[i]));
                    textBoxResult_SSV.AppendText(valueArray[i] + Environment.NewLine);
                    startStep++;
                }

                chartFunction_SSV.Invalidate();
            }
            catch
            {
                MessageBox.Show("Введены неверные данные", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void buttonSave_SSV_Click(object sender, EventArgs e)
        {
            try
            {
                string path = $@"{Directory.GetCurrentDirectory()}\OutPutFileTask4V13.txt";
                File.WriteAllText(path, textBoxResult_SSV.Text);

                DialogResult dialogResult = MessageBox.Show("Файл " + path + " сохранен успешно!\nОткрыть его в блокноте?", "Сообщение", MessageBoxButtons.YesNo, MessageBoxIcon.Information);

                if (dialogResult == DialogResult.Yes)
                {
                    Process txt = new Process();
                    txt.StartInfo.FileName = "notepad.exe";
                    txt.StartInfo.Arguments = path;
                    txt.Start();
                }
            }
            catch
            {
                MessageBox.Show("Сбой при сохранении файла", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void buttonHelp_SSV_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Таск 4 выполнил студент группы ПИНб-26-1 Садыков Савелий Вадимович", "Сообщение", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void textBoxSteps_SSV_KeyPress(object sender, KeyPressEventArgs e)
        {
            if ((e.KeyChar <= 47 || e.KeyChar >= 58) && (e.KeyChar != ',') && (e.KeyChar != 8) && (e.KeyChar != '-'))
            {
                e.Handled = true;
            }
        }

        private void chartFunction_SSV_Paint(object sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
            g.Clear(Color.White);

            int w = chartFunction_SSV.Width;
            int h = chartFunction_SSV.Height;

            using (Font titleFont = new Font("Segoe UI", 10f, FontStyle.Bold))
            using (Font axisFont = new Font("Segoe UI", 8.5f))
            using (Font tickFont = new Font("Segoe UI", 7.5f))
            using (Pen gridPen = new Pen(Color.LightGray, 1f))
            using (Pen axisPen = new Pen(Color.Black, 1.5f))
            using (Pen linePen = new Pen(Color.RoyalBlue, 2.2f))
            {
                string title = "График функции F(x)";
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

                g.DrawString("Ось X", axisFont, Brushes.Black, left + plotW / 2 - 20, bottom + 20);
                g.DrawString("Ось Y", axisFont, Brushes.Black, 4, top + plotH / 2 - 8);

                if (chartPoints.Count == 0)
                {
                    return;
                }

                float minX = chartPoints[0].X;
                float maxX = chartPoints[chartPoints.Count - 1].X;
                if (Math.Abs(maxX - minX) < 0.001f) maxX = minX + 1;

                float minY = -300f;
                float maxY = 300f;
                foreach (var pt in chartPoints)
                {
                    if (pt.Y < minY) minY = (float)Math.Floor(pt.Y / 50.0) * 50f;
                    if (pt.Y > maxY) maxY = (float)Math.Ceiling(pt.Y / 50.0) * 50f;
                }
                if (Math.Abs(maxY - minY) < 0.001f) maxY = minY + 1;

                int ySteps = 6;
                for (int i = 0; i <= ySteps; i++)
                {
                    float valY = minY + (maxY - minY) * i / ySteps;
                    float py = bottom - (valY - minY) / (maxY - minY) * plotH;
                    g.DrawLine(gridPen, left, py, right, py);
                    g.DrawString(valY.ToString("0"), tickFont, Brushes.Black, 10, py - 7);
                }

                PointF[] screenPts = new PointF[chartPoints.Count];
                for (int i = 0; i < chartPoints.Count; i++)
                {
                    float px = left + (chartPoints[i].X - minX) / (maxX - minX) * plotW;
                    float py = bottom - (chartPoints[i].Y - minY) / (maxY - minY) * plotH;
                    screenPts[i] = new PointF(px, py);

                    g.DrawLine(gridPen, px, top, px, bottom);
                    g.DrawString(chartPoints[i].X.ToString("0"), tickFont, Brushes.Black, px - 6, bottom + 4);
                }

                if (minY <= 0 && maxY >= 0)
                {
                    float zeroY = bottom - (0 - minY) / (maxY - minY) * plotH;
                    g.DrawLine(axisPen, left, zeroY, right, zeroY);
                }
                if (minX <= 0 && maxX >= 0)
                {
                    float zeroX = left + (0 - minX) / (maxX - minX) * plotW;
                    g.DrawLine(axisPen, zeroX, top, zeroX, bottom);
                }

                if (screenPts.Length > 1)
                {
                    g.DrawLines(linePen, screenPts);
                }
                foreach (var sp in screenPts)
                {
                    g.FillEllipse(Brushes.RoyalBlue, sp.X - 3, sp.Y - 3, 6, 6);
                }
            }
        }
    }
}