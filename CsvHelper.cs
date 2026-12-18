using System;
using System.Collections.Generic;
using System.IO;
using System.Text;

namespace W_D1
{
    public static class CsvHelper
    {
        /// <summary>讀取 Big5 CSV，回傳 List of List of string</summary>
        public static List<List<string>> ReadCsvBig5(string path)
        {
            Encoding.RegisterProvider(CodePagesEncodingProvider.Instance);
            var enc = Encoding.GetEncoding(950); // Big5
            var result = new List<List<string>>();
            try
            {
                using var sr = new StreamReader(path, enc);
                string? line;
                while ((line = sr.ReadLine()) != null)
                {
                    result.Add(ParseCsvLine(line));
                }
            }
            catch { }
            return result;
        }

        private static List<string> ParseCsvLine(string line)
        {
            var fields = new List<string>();
            bool inQuotes = false;
            var current = new System.Text.StringBuilder();
            for (int i = 0; i < line.Length; i++)
            {
                char c = line[i];
                if (c == '"')
                {
                    if (inQuotes && i + 1 < line.Length && line[i + 1] == '"')
                    { current.Append('"'); i++; }
                    else inQuotes = !inQuotes;
                }
                else if (c == ',' && !inQuotes)
                {
                    fields.Add(current.ToString().Trim());
                    current.Clear();
                }
                else current.Append(c);
            }
            fields.Add(current.ToString().Trim());
            return fields;
        }
    }
}
