

using Tyuiu.RomanovMV.Sprint6.Task1.V3.Lib;


namespace Tyuiu.RomanovMV.Sprint6.Task1.V3.Test
{
    [TestClass]
    public sealed class DataServiceTest
    {
        [TestMethod]
        public void ValidGetMassFunction()
        {
            DataService ds = new DataService();
            int s1 = -5; int s2 = 5;
            int len = s2 - s1 + 1;
            double[] Array = new double[len];

            Array[0] = 19.81;
            Array[1] = 16.79;
            Array[2] = 13.87;
            Array[3] = 10.98;
            Array[4] = 7.94;
            Array[5] = 3.00;
            Array[6] = 3.23;
            Array[7] = -0.45;
            Array[8] = -3.79;
            Array[9] = -6.97;
            Array[10] = -10.00;

            double[] res = new double[len];
            res = ds.GetMassFunction(s1, s2);

            CollectionAssert.AreEqual(res, Array);

        }
    }
}
