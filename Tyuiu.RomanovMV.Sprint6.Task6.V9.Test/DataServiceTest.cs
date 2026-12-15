using System.IO;
using System.Text;
using Tyuiu.RomanovMV.Sprint6.Task6.V9.Lib;

namespace Tyuiu.RomanovMV.Sprint6.Task6.V9.Test
{
    [TestClass]
    public sealed class DataServiceTest
    {
        [TestMethod]
        public void ValidCollectTextFromFile()
        {
            DataService ds = new DataService();

            string path = Path.GetTempFileName();

            try
            {
                string[] lines =
                {
                    "sotJJI dKOPBC WshlXoIXuhTf DvbkNN",
                    "NUbr IqjpIlKAaSCBuaQUU swbR MPO",
                    "JPPzrPC GPeEqZo GEzUiEPbamDblZ",
                    "jVXMLe FPsrQHsImzbTBckw jKVWBlKg",
                    "HWaEFh NgAfitECn QzObVnRejHHXCeP"
                };

                File.WriteAllLines(path, lines, Encoding.UTF8);

                string expected = "DvbkNN MPO GEzUiEPbamDblZ jKVWBlKg QzObVnRejHHXCeP";

                string actual = ds.CollectTextFromFile(path);

                Assert.AreEqual(expected, actual);
            }
            finally
            {
                File.Delete(path);
            }
        }
    }
}