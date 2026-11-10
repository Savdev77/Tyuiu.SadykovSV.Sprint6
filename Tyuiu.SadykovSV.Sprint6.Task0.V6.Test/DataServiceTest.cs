using Tyuiu.SadykovSV.Sprint6.Task0.V6.Lib;
namespace Tyuiu.SadykovSV.Sprint6.Task0.V6.Test
{
    [TestClass]
    public sealed class DataServiceTest
    {
        [TestMethod]
        public void ValidCalc()
        {
            DataService ds = new DataService();
            int x = 3;
            double expected = 0.866;

            double res = ds.Calculate(x);

            Assert.AreEqual(expected, res);
        }
    }
}
