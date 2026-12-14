

using System.Text;
using Tyuiu.RomanovMV.Sprint6.Task5.V7.Lib;


namespace Tyuiu.RomanovMV.Sprint6.Task5.V7.Test
{
        [TestClass]
        public sealed class DataServiceTest
        {
            [TestMethod]
            public void ValidGetNumbersGreaterThanFive()
            {
                DataService ds = new DataService();

                string path = Path.GetTempFileName();

                try
                {
                    string[] lines =
                    {
                    "-13", "-19", "-9,82", "13", "11,49",
                    "-9,71", "3,36", "10", "14,52", "16",
                    "13,66", "0,48", "4,13", "-0,11", "19",
                    "-17,36", "11", "11,28", "-12", "-12,35"
                };

                    File.WriteAllLines(path, lines, Encoding.UTF8);

                    double[] expected =
                    {
                    13.000, 11.490, 10.000, 14.520, 16.000,
                    13.660, 19.000, 11.000, 11.280
                };

                    double[] actual = ds.LoadFromDataFile(path);

                    Assert.AreEqual(expected.Length, actual.Length);

                    for (int i = 0; i < expected.Length; i++)
                    {
                        Assert.AreEqual(expected[i], actual[i]);
                    }
                }
                finally
                {
                    File.Delete(path);
                }
            }
        }
}
