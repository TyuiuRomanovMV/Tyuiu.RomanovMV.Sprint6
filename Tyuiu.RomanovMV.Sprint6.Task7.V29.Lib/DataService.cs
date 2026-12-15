
using System.Globalization;
using System.IO;
using System.Text;
using System.Text.RegularExpressions;
using tyuiu.cources.programming.interfaces.Sprint6;

namespace Tyuiu.RomanovMV.Sprint6.Task7.V29.Lib
{
    public class DataService : ISprint6Task7V29
    {

        public int[,] GetMatrix(string path)
        {
            int[,] matrix = ReadMatrix(path);
            return Calculate(matrix);
        }

        public int[,] ReadMatrix(string path)
        {
            string[] lines = File.ReadAllLines(path, Encoding.UTF8);

            List<string> nonEmptyLines = new List<string>();

            foreach (string line in lines)
            {
                if (!string.IsNullOrWhiteSpace(line))
                {
                    nonEmptyLines.Add(line.Trim());
                }
            }

            if (nonEmptyLines.Count == 0)
            {
                throw new InvalidDataException("Файл не содержит данных.");
            }

            char separator = FindSeparator(nonEmptyLines[0]);
            string[] firstRow = SplitLine(nonEmptyLines[0], separator);

            int rows = nonEmptyLines.Count;
            int columns = firstRow.Length;

            int[,] matrix = new int[rows, columns];

            for (int i = 0; i < rows; i++)
            {
                string[] values = SplitLine(nonEmptyLines[i], separator);

                if (values.Length != columns)
                {
                    throw new InvalidDataException("Количество столбцов в строках не совпадает.");
                }

                for (int j = 0; j < columns; j++)
                {
                    if (!int.TryParse(values[j].Trim(), NumberStyles.Integer, CultureInfo.InvariantCulture, out int number))
                    {
                        throw new InvalidDataException($"Некорректное число в строке {i + 1}, столбце {j + 1}.");
                    }

                    matrix[i, j] = number;
                }
            }

            return matrix;
        }

        public int[,] Calculate(int[,] matrix)
        {
            if (matrix == null)
            {
                throw new ArgumentNullException(nameof(matrix));
            }

            if (matrix.GetLength(0) < 5)
            {
                throw new ArgumentException("В матрице должно быть минимум пять строк.");
            }

            int[,] result = (int[,])matrix.Clone();

            for (int j = 0; j < result.GetLength(1); j++)
            {
                if (result[4, j] >= -5 && result[4, j] <= 10)
                {
                    result[4, j] = 99;
                }
            }

            return result;
        }

        public void SaveMatrix(string path, int[,] matrix)
        {
            using StreamWriter writer = new StreamWriter(path, false, Encoding.UTF8);

            for (int i = 0; i < matrix.GetLength(0); i++)
            {
                string[] values = new string[matrix.GetLength(1)];

                for (int j = 0; j < matrix.GetLength(1); j++)
                {
                    values[j] = matrix[i, j].ToString(CultureInfo.InvariantCulture);
                }

                writer.WriteLine(string.Join(",", values));
            }
        }

        private static char FindSeparator(string line)
        {
            if (line.Contains(';'))
            {
                return ';';
            }

            if (line.Contains(','))
            {
                return ',';
            }

            if (line.Contains('\t'))
            {
                return '\t';
            }

            return ' ';
        }

        private static string[] SplitLine(string line, char separator)
        {
            if (separator == ' ')
            {
                return Regex.Split(line.Trim(), @"\s+");
            }

            string[] values = line.Split(separator);

            for (int i = 0; i < values.Length; i++)
            {
                values[i] = values[i].Trim();
            }

            return values;
        }
    }
}