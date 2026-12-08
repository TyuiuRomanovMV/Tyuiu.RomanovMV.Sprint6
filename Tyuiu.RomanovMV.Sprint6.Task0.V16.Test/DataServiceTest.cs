

using Tyuiu.RomanovMV.Sprint6.Task0.V16.Lib;

namespace Tyuiu.RomanovMV.Sprint6.Task0.V16.Test
{
    [TestClass]
    public sealed class DataServiceTest
    {
        [TestMethod]
        public void TestMethod1()
        {
            DataService ds = new DataService();
            int x = 3;
            double res = ds.Calculate(x);
            double wait = 3.111;
            Assert.AreEqual(res, wait);
        }
    }
}
