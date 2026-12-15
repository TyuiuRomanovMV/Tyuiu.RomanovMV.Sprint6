using System.IO;
using System.Text;
using Tyuiu.RomanovMV.Sprint6.Task7.V29.Lib;

namespace Tyuiu.RomanovMV.Sprint6.Task7.V29.Test
{
    [TestClass]
    public sealed class DataServiceTest
    {
        [TestMethod]
        public void ValidGetMatrix()
        {
            DataService ds = new DataService();

            string path = Path.GetTempFileName();

            try
            {
                string[] lines =
                {
                    "5,-10,2,-4,13,-8,-7,20,2,-20",
                    "-3,-12,5,14,14,9,-5,-3,-12,11",
                    "-15,-6,2,18,-4,13,-14,6,-20,12",
                    "1,-9,-9,-10,-6,-4,-11,9,0,1",
                    "-3,-19,20,17,-12,0,-9,19,-5,-15",
                    "-15,-1,3,-18,7,-12,4,-1,-8,-1",
                    "-10,-4,-8,19,18,0,-1,15,-10,-15",
                    "7,-17,-1,3,-10,-8,4,16,-8,8",
                    "18,17,-20,1,2,9,13,-9,7,-7",
                    "15,13,-17,20,-6,-18,15,14,8,-5"
                };

                File.WriteAllLines(path, lines, Encoding.UTF8);

                int[,] expected =
                {
                    { 5, -10, 2, -4, 13, -8, -7, 20, 2, -20 },
                    { -3, -12, 5, 14, 14, 9, -5, -3, -12, 11 },
                    { -15, -6, 2, 18, -4, 13, -14, 6, -20, 12 },
                    { 1, -9, -9, -10, -6, -4, -11, 9, 0, 1 },
                    { 99, -19, 20, 17, -12, 99, -9, 19, 99, -15 },
                    { -15, -1, 3, -18, 7, -12, 4, -1, -8, -1 },
                    { -10, -4, -8, 19, 18, 0, -1, 15, -10, -15 },
                    { 7, -17, -1, 3, -10, -8, 4, 16, -8, 8 },
                    { 18, 17, -20, 1, 2, 9, 13, -9, 7, -7 },
                    { 15, 13, -17, 20, -6, -18, 15, 14, 8, -5 }
                };

                int[,] actual = ds.GetMatrix(path);

                Assert.AreEqual(expected.GetLength(0), actual.GetLength(0));
                Assert.AreEqual(expected.GetLength(1), actual.GetLength(1));

                for (int i = 0; i < 10; i++)
                {
                    for (int j = 0; j < 10; j++)
                    {
                        Assert.AreEqual(expected[i, j], actual[i, j]);
                    }
                }
            }
            finally
            {
                File.Delete(path);
            }
        }
    }
}