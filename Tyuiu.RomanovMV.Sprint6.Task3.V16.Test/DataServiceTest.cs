
using Tyuiu.RomanovMV.Sprint6.Task3.V16.Lib;

namespace Tyuiu.RomanovMV.Sprint6.Task3.V16.Test
{
    [TestClass]
    public sealed class DataServiceTest
    {
        [TestMethod]
        public void ValidCalculate()
        {
            DataService ds = new DataService();

            int[,] matrix =
            { { 14, 1, -3, 1, 10 },
            { 7, -3, 5, -4, 0 },
            { -10, -19, -18, -9, 19 },
            { -2, -2, -16, 2, -17 },
            { -16, 9, 5, -10, 16 } };

            int[,] expected =
            { { 14, 1, -3, 1, 10 },
            { 7, -3, 5, -4, 0 },
            { 0, -19, 0, -9, 19 },
            { -2, -2, -16, 2, -17 },
            { -16, 9, 5, -10, 16 } };

            int[,] actual = ds.Calculate(matrix);

            for (int i = 0; i < 5; i++)
            {
                for (int j = 0; j < 5; j++)
                {
                    Assert.AreEqual(expected[i, j], actual[i, j]);
                }
            }
        }
    }
}
