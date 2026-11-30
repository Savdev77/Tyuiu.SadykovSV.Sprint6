using tyuiu.cources.programming.interfaces.Sprint6;

namespace Tyuiu.SadykovSV.Sprint6.Task7.V8.Lib
{
    public class DataService : ISprint6Task7V8
    {
        public int[,] GetMatrix(string path)
        {
            string fileData = File.ReadAllText(path);
            fileData = fileData.Replace('\n', '\r');
            string[] lines = fileData.Split(new char[] { '\r' }, StringSplitOptions.RemoveEmptyEntries);

            int rows = lines.Length;
            int columns = lines[0].Split(';').Length;

            int[,] matrix = new int[rows, columns];

            for (int r = 0; r < rows; r++)
            {
                string[] lineValues = lines[r].Split(';');
                for (int c = 0; c < columns; c++)
                {
                    matrix[r, c] = Convert.ToInt32(lineValues[c]);
                }
            }

            int xCol = 7;
            if (xCol < columns)
            {
                for (int r = 0; r < rows; r++)
                {
                    if (matrix[r, xCol] != 5)
                    {
                        matrix[r, xCol] = -1;
                    }
                }
            }

            return matrix;
        }
    }
}