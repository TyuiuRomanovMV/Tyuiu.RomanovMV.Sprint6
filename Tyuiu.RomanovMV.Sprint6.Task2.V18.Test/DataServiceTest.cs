

using Tyuiu.RomanovMV.Sprint6.Task2.V18.Lib;

namespace Tyuiu.RomanovMV.Sprint6.Task2.V18.Test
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

            Array[0] = 23.92;
            Array[1] = 18.88;
            Array[2] = 13.10;
            Array[3] = 7.24;
            Array[4] = 1.80;
            Array[5] = -8.00;
            Array[6] = -5.70;
            Array[7] = -11.26;
            Array[8] = -17.12;
            Array[9] = -22.88;
            Array[10] = -27.92;

            double[] res = new double[len];
            res = ds.GetMassFunction(s1, s2);

            CollectionAssert.AreEqual(res, Array);

        }
    }
}
