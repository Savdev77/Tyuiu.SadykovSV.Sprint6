using Tyuiu.SadykovSV.Sprint6.Task5.V7.Lib;

namespace Tyuiu.SadykovSV.Sprint6.Task5.V7.Test
{
    [TestClass]
    public class DataServiceTest
    {
        [TestMethod]
        public void CheckedExistsFile()
        {
            string path = $@"{Directory.GetCurrentDirectory()}\InPutDataFileTask5V7.txt";
            FileInfo fileInfo = new FileInfo(path);
            bool fileExists = fileInfo.Exists;
            Assert.AreEqual(true, fileExists);
        }

        [TestMethod]
        public void ValidLoadFromDataFile()
        {
            DataService ds = new DataService();
            string tempPath = Path.Combine(Path.GetTempPath(), "TestInPutDataFileTask5V7.txt");

            string[] testLines = { "-3,5", "0", "5", "5,1234", "12,9876", "4,999", "8" };
            File.WriteAllLines(tempPath, testLines);

            double[] res = ds.LoadFromDataFile(tempPath);
            double[] wait = { 5.123, 12.988, 8 };

            File.Delete(tempPath);

            CollectionAssert.AreEqual(wait, res);
        }
    }
}