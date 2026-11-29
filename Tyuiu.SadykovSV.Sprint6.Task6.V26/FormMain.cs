using Tyuiu.SadykovSV.Sprint6.Task6.V26.Lib;

namespace Tyuiu.SadykovSV.Sprint6.Task6.V26
{
    public partial class FormMain : Form
    {
        public FormMain()
        {
            InitializeComponent();
        }

        string openFilePath;
        DataService ds = new DataService();

        private void buttonOpenFile_SSV_Click(object sender, EventArgs e)
        {
            try
            {
                if (openFileDialogTask_SSV.ShowDialog() == DialogResult.OK)
                {
                    openFilePath = openFileDialogTask_SSV.FileName;
                    textBoxIn_SSV.Lines = File.ReadAllLines(openFilePath);
                    groupBoxIn_SSV.Text = "Ввод данных: " + Path.GetFileName(openFilePath);
                    toolTipButton_SSV.SetToolTip(groupBoxIn_SSV, openFilePath);
                    buttonDone_SSV.Enabled = true;
                }
            }
            catch
            {
                MessageBox.Show("Ошибка при открытии файла", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void buttonDone_SSV_Click(object sender, EventArgs e)
        {
            try
            {
                textBoxOut_SSV.Text = ds.CollectTextFromFile(openFilePath);
            }
            catch
            {
                MessageBox.Show("Ошибка при обработке файла", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void buttonHelp_SSV_Click(object sender, EventArgs e)
        {
            FormAbout formAbout = new FormAbout();
            formAbout.ShowDialog();
        }

        private void textBoxIn_SSV_TextChanged(object sender, EventArgs e)
        {

        }
    }
}