
using tyuiu.cources.programming.interfaces.Sprint6;
using System.Globalization;
using System.IO;
using System.Text;


namespace Tyuiu.RomanovMV.Sprint6.Task5.V7.Lib
{
    public class DataService : ISprint6Task5V7
    {
        public double[] LoadFromDataFile(string path)
        {
            string[] lines = File.ReadAllLines(path, Encoding.UTF8);

            List<double> result = new List<double>();

            CultureInfo culture = CultureInfo.GetCultureInfo("ru-RU");

            foreach (string line in lines)
            {
                if (string.IsNullOrWhiteSpace(line))
                {
                    continue;
                }

                if (!double.TryParse(line.Trim(), NumberStyles.Float, culture, out double value))
                {
                    throw new FormatException("Некорректное значение в файле: " + line);
                }

                if (value > 5)
                {
                    result.Add(Math.Round(value, 3));
                }
            }

            return result.ToArray();
        }
    }
}
