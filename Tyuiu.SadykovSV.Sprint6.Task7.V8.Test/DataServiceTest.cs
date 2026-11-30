using Tyuiu.SadykovSV.Sprint6.Task7.V8.Lib;

namespace Tyuiu.SadykovSV.Sprint6.Task7.V8.Test
{
    [TestClass]
    public class DataServiceTest
    {
        [TestMethod]
        public void ValidGetMatrix()
        {
            DataService ds = new DataService();
            string tempPath = Path.Combine(Path.GetTempPath(), "TestInPutFileTask7V8.csv");

            string[] testLines =
            {
                "1;2;3;4;5;6;7;5;9",
                "1;2;3;4;5;6;7;8;9"
            };
            File.WriteAllLines(tempPath, testLines);

            int[,] res = ds.GetMatrix(tempPath);
            int[,] wait =
            {
                { 1, 2, 3, 4, 5, 6, 7, 5, 9 },
                { 1, 2, 3, 4, 5, 6, 7, -1, 9 }
            };

            File.Delete(tempPath);

            CollectionAssert.AreEqual(wait, res);
        }
    }
}