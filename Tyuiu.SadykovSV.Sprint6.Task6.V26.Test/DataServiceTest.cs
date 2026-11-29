using Tyuiu.SadykovSV.Sprint6.Task6.V26.Lib;

namespace Tyuiu.SadykovSV.Sprint6.Task6.V26.Test
{
    [TestClass]
    public class DataServiceTest
    {
        [TestMethod]
        public void ValidCollectTextFromFile()
        {
            DataService ds = new DataService();
            string tempPath = Path.Combine(Path.GetTempPath(), "TestInPutFileTask6V26.txt");

            string[] testLines =
            {
                "Hello world from CSharp",
                "Tyuiu Sprint6 Task6",
                "   ",
                "Variant 26 done"
            };
            File.WriteAllLines(tempPath, testLines);

            string res = ds.CollectTextFromFile(tempPath);
            string wait = "CSharp Task6 done";

            File.Delete(tempPath);

            Assert.AreEqual(wait, res);
        }
    }
}