using System.IO;
using System.Collections.Generic;
using System.Text;
using System.Text.RegularExpressions;
using tyuiu.cources.programming.interfaces.Sprint6;

namespace Tyuiu.RomanovMV.Sprint6.Task6.V9.Lib
{
    public class DataService : ISprint6Task6V9
    {
        public string CollectTextFromFile(string path)
        {
            string[] lines = File.ReadAllLines(path, Encoding.UTF8);

            List<string> result = new List<string>();

            foreach (string line in lines)
            {
                string text = line.Trim();

                if (text.Length == 0)
                {
                    continue;
                }

                string[] words = Regex.Split(text, @"\s+");

                result.Add(words[words.Length - 1]);
            }

            return string.Join(" ", result);
        }
    }
}