using Tyuiu.SadykovSV.Sprint6.Task3.V18.Lib;

namespace Tyuiu.SadykovSV.Sprint6.Task3.V18
{
    public partial class FormMain : Form
    {
        public FormMain()
        {
            InitializeComponent();
        }

        DataService ds = new DataService();

        int[,] mtrx = new int[5, 5] {
            { -19, -19,   1,  18,   7 },
            {   5,   3,  -4,  -6, -12 },
            { -15,   6,   2,   2, -14 },
            {  -9, -10,  15,  -5,  -6 },
            { -13, -15,  -9,   7,   1 }
        };

        private void FormMain_Load(object sender, EventArgs e)
        {
            int rows = mtrx.GetUpperBound(0) + 1;
            int columns = mtrx.Length / rows;

            dataGridViewMatrix_SSV.ColumnCount = columns;
            dataGridViewMatrix_SSV.RowCount = rows;

            dataGridViewResult_SSV.ColumnCount = columns;
            dataGridViewResult_SSV.RowCount = rows;

            for (int i = 0; i < columns; i++)
            {
                dataGridViewMatrix_SSV.Columns[i].Width = 38;
                dataGridViewResult_SSV.Columns[i].Width = 38;
            }

            for (int i = 0; i < rows; i++)
            {
                for (int j = 0; j < columns; j++)
                {
                    dataGridViewMatrix_SSV.Rows[i].Cells[j].Value = Convert.ToString(mtrx[i, j]);
                }
            }
        }

        private void buttonDone_SSV_Click(object sender, EventArgs e)
        {
            int[,] resMatrix = ds.Calculate(mtrx);

            int rows = resMatrix.GetUpperBound(0) + 1;
            int columns = resMatrix.Length / rows;

            for (int i = 0; i < rows; i++)
            {
                for (int j = 0; j < columns; j++)
                {
                    dataGridViewResult_SSV.Rows[i].Cells[j].Value = Convert.ToString(resMatrix[i, j]);
                }
            }
        }

        private void buttonHelp_SSV_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Таск 3 выполнил студент группы ПИНб-26-1 Садыков Савелий Вадимович", "Сообщение", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
}