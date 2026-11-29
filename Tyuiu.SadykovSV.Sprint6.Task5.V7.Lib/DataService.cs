using tyuiu.cources.programming.interfaces.Sprint6;

namespace Tyuiu.SadykovSV.Sprint6.Task5.V7.Lib
{
    public class DataService : ISprint6Task5V7
    {
        public int len = 0;

        public double[] LoadFromDataFile(string path)
        {
            len = 0;
            using (StreamReader reader = new StreamReader(path))
            {
                string line;
                while ((line = reader.ReadLine()) != null)
                {
                    len++;
                }
            }

            double[] numsArray = new double[len];
            int index = 0;

            using (StreamReader reader = new StreamReader(path))
            {
                string line;
                while ((line = reader.ReadLine()) != null)
                {
                    numsArray[index] = Math.Round(Convert.ToDouble(line), 3);
                    index++;
                }
            }

            numsArray = numsArray.Where(val => val > 5).ToArray();

            return numsArray;
        }
    }
}