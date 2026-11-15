using System.Drawing.Drawing2D;
using Tyuiu.SadykovSV.Sprint6.Task2.V21.Lib;

namespace Tyuiu.SadykovSV.Sprint6.Task2.V21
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

                this.dataGridViewFunction_SSV.Rows.Clear();
                chartPoints.Clear();

                for (int i = 0; i <= len - 1; i++)
                {
                    this.dataGridViewFunction_SSV.Rows.Add(Convert.ToString(startStep), Convert.ToString(valueArray[i]));
                    chartPoints.Add(new PointF(startStep, (float)valueArray[i]));
                    startStep++;
                }

                chartFunction_SSV.Invalidate();
            }
            catch
            {
                MessageBox.Show("Введены неверные данные", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void buttonHelp_SSV_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Таск 2 выполнил студент группы ПИНб-26-1 Садыков Савелий Вадимович", "Сообщение", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void buttonDone_SSV_MouseEnter(object sender, EventArgs e)
        {
            buttonDone_SSV.BackColor = Color.Red;
        }

        private void buttonDone_SSV_MouseLeave(object sender, EventArgs e)
        {
            buttonDone_SSV.BackColor = Color.Green;
        }

        private void buttonDone_SSV_MouseDown(object sender, MouseEventArgs e)
        {
            buttonDone_SSV.BackColor = Color.Blue;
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
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.Clear(Color.White);

            int w = chartFunction_SSV.Width;
            int h = chartFunction_SSV.Height;

            using (Font titleFont = new Font("Segoe UI", 9.5f, FontStyle.Bold))
            using (Font axisFont = new Font("Segoe UI", 8f))
            using (Font tickFont = new Font("Segoe UI", 7.5f))
            using (Pen gridPen = new Pen(Color.LightGray, 1f))
            using (Pen axisPen = new Pen(Color.Black, 1.5f))
            using (Pen linePen = new Pen(Color.RoyalBlue, 2.2f))
            {
                string title = "График функции F(x)";
                SizeF titleSize = g.MeasureString(title, titleFont);
                g.DrawString(title, titleFont, Brushes.Black, (w - titleSize.Width) / 2, 6);

                int left = 42, right = w - 18, top = 32, bottom = h - 38;
                int plotW = right - left;
                int plotH = bottom - top;

                g.DrawRectangle(Pens.Gray, left, top, plotW, plotH);

                g.DrawString("Ось X", axisFont, Brushes.Black, left + plotW / 2 - 18, bottom + 18);
                g.DrawString("Ось Y", axisFont, Brushes.Black, 4, top + plotH / 2 - 8);

                if (chartPoints.Count == 0)
                {
                    return;
                }

                float minX = chartPoints[0].X;
                float maxX = chartPoints[chartPoints.Count - 1].X;
                if (Math.Abs(maxX - minX) < 0.001f) maxX = minX + 1;

                float minY = -20f;
                float maxY = 20f;
                foreach (var pt in chartPoints)
                {
                    if (pt.Y < minY) minY = (float)Math.Floor(pt.Y / 5.0) * 5f;
                    if (pt.Y > maxY) maxY = (float)Math.Ceiling(pt.Y / 5.0) * 5f;
                }
                if (Math.Abs(maxY - minY) < 0.001f) maxY = minY + 1;

                int ySteps = 4;
                for (int i = 0; i <= ySteps; i++)
                {
                    float valY = minY + (maxY - minY) * i / ySteps;
                    float py = bottom - (valY - minY) / (maxY - minY) * plotH;
                    g.DrawLine(gridPen, left, py, right, py);
                    g.DrawString(valY.ToString("0"), tickFont, Brushes.Black, 8, py - 7);
                }

                PointF[] screenPts = new PointF[chartPoints.Count];
                for (int i = 0; i < chartPoints.Count; i++)
                {
                    float px = left + (chartPoints[i].X - minX) / (maxX - minX) * plotW;
                    float py = bottom - (chartPoints[i].Y - minY) / (maxY - minY) * plotH;
                    screenPts[i] = new PointF(px, py);

                    g.DrawLine(gridPen, px, top, px, bottom);
                    g.DrawString(chartPoints[i].X.ToString("0"), tickFont, Brushes.Black, px - 6, bottom + 3);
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
                    g.DrawCurve(linePen, screenPts, 0.3f);
                }
                foreach (var sp in screenPts)
                {
                    g.FillEllipse(Brushes.RoyalBlue, sp.X - 3, sp.Y - 3, 6, 6);
                }
            }
        }

        private void labelConditionText_SSV_Click(object sender, EventArgs e)
        {
        }
    }
}