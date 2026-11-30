using Tyuiu.SadykovSV.Sprint6.Task7.V8.Lib;

namespace Tyuiu.SadykovSV.Sprint6.Task7.V8
{
    public partial class FormMain : Form
    {
        public FormMain()
        {
            InitializeComponent();
            openFileDialogTask_SSV.Filter = "Значения, разделённые запятыми(*.csv)|*.csv|Все файлы(*.*)|*.*";
            saveFileDialogMatrix_SSV.Filter = "Значения, разделённые запятыми(*.csv)|*.csv|Все файлы(*.*)|*.*";
        }

        static int rows;
        static int columns;
        static string openFilePath;
        DataService ds = new DataService();

        public static int[,] LoadFromFileData(string filePath)
        {
            string fileData = File.ReadAllText(filePath);
            fileData = fileData.Replace('\n', '\r');
            string[] lines = fileData.Split(new char[] { '\r' }, StringSplitOptions.RemoveEmptyEntries);

            rows = lines.Length;
            columns = lines[0].Split(';').Length;

            int[,] arrayValues = new int[rows, columns];

            for (int r = 0; r < rows; r++)
            {
                string[] line_r = lines[r].Split(';');
                for (int c = 0; c < columns; c++)
                {
                    arrayValues[r, c] = Convert.ToInt32(line_r[c]);
                }
            }

            return arrayValues;
        }

        private void buttonOpenFile_SSV_Click(object sender, EventArgs e)
        {
            try
            {
                if (openFileDialogTask_SSV.ShowDialog() == DialogResult.OK)
                {
                    openFilePath = openFileDialogTask_SSV.FileName;
                    int[,] arrayValues = LoadFromFileData(openFilePath);

                    dataGridViewIn_SSV.ColumnCount = columns;
                    dataGridViewIn_SSV.RowCount = rows;
                    dataGridViewOut_SSV.ColumnCount = columns;
                    dataGridViewOut_SSV.RowCount = rows;

                    for (int i = 0; i < columns; i++)
                    {
                        dataGridViewIn_SSV.Columns[i].Width = 35;
                        dataGridViewOut_SSV.Columns[i].Width = 35;
                    }

                    for (int r = 0; r < rows; r++)
                    {
                        for (int c = 0; c < columns; c++)
                        {
                            dataGridViewIn_SSV.Rows[r].Cells[c].Value = arrayValues[r, c];
                        }
                    }

                    groupBoxIn_SSV.Text = "Ввод данных: " + Path.GetFileName(openFilePath);
                    toolTipButton_SSV.SetToolTip(groupBoxIn_SSV, openFilePath);
                    buttonDone_SSV.Enabled = true;
                }
            }
            catch
            {
                MessageBox.Show("Ошибка при открытии файла CSV.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void buttonDone_SSV_Click(object sender, EventArgs e)
        {
            try
            {
                int[,] arrayValues = ds.GetMatrix(openFilePath);

                for (int r = 0; r < rows; r++)
                {
                    for (int c = 0; c < columns; c++)
                    {
                        dataGridViewOut_SSV.Rows[r].Cells[c].Value = arrayValues[r, c];
                    }
                }

                buttonSaveFile_SSV.Enabled = true;
            }
            catch
            {
                MessageBox.Show("Ошибка при обработке матрицы.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void buttonSaveFile_SSV_Click(object sender, EventArgs e)
        {
            try
            {
                saveFileDialogMatrix_SSV.FileName = "OutPutFileTask7.csv";
                saveFileDialogMatrix_SSV.InitialDirectory = Directory.GetCurrentDirectory();

                if (saveFileDialogMatrix_SSV.ShowDialog() == DialogResult.OK)
                {
                    string path = saveFileDialogMatrix_SSV.FileName;

                    if (File.Exists(path))
                    {
                        File.Delete(path);
                    }

                    int rowCount = dataGridViewOut_SSV.RowCount;
                    int colCount = dataGridViewOut_SSV.ColumnCount;
                    string str = "";

                    for (int i = 0; i < rowCount; i++)
                    {
                        for (int j = 0; j < colCount; j++)
                        {
                            if (j != colCount - 1)
                            {
                                str += dataGridViewOut_SSV.Rows[i].Cells[j].Value + ";";
                            }
                            else
                            {
                                str += dataGridViewOut_SSV.Rows[i].Cells[j].Value;
                            }
                        }
                        File.AppendAllText(path, str + Environment.NewLine);
                        str = "";
                    }

                    MessageBox.Show("Файл успешно сохранён: " + path, "Сообщение", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch
            {
                MessageBox.Show("Сбой при сохранении файла.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void buttonHelp_SSV_Click(object sender, EventArgs e)
        {
            FormAbout formAbout = new FormAbout();
            formAbout.ShowDialog();
        }

        private void buttonOpenFile_SSV_MouseEnter(object sender, EventArgs e)
        {
            toolTipButton_SSV.ToolTipTitle = "Открыть файл";
        }

        private void buttonDone_SSV_MouseEnter(object sender, EventArgs e)
        {
            toolTipButton_SSV.ToolTipTitle = "Выполнить";
        }

        private void buttonSaveFile_SSV_MouseEnter(object sender, EventArgs e)
        {
            toolTipButton_SSV.ToolTipTitle = "Сохранить в файл";
        }

        private void buttonHelp_SSV_MouseEnter(object sender, EventArgs e)
        {
            toolTipButton_SSV.ToolTipTitle = "Справка";
        }
    }
}