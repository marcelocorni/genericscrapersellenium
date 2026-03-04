using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;

namespace GenericScraperWinForms
{
    public static class CsvExporter
    {
        public static void Export(string path, List<Dictionary<string, string>> rows, string delimiter)
        {
            if (rows == null || rows.Count == 0)
            {
                File.WriteAllText(path, "", Encoding.UTF8);
                return;
            }

            delimiter = string.IsNullOrWhiteSpace(delimiter) ? ";" : delimiter;

            // Cabeçalho = união de todas as chaves (ordem estável pela primeira linha + resto)
            var header = new List<string>(rows[0].Keys);
            foreach (var r in rows.Skip(1))
            {
                foreach (var k in r.Keys)
                    if (!header.Contains(k)) header.Add(k);
            }

            var sb = new StringBuilder();

            sb.AppendLine(string.Join(delimiter, header.Select(Escape)));

            foreach (var r in rows)
            {
                var line = header.Select(h => r.TryGetValue(h, out var v) ? v : "");
                sb.AppendLine(string.Join(delimiter, line.Select(Escape)));
            }

            File.WriteAllText(path, sb.ToString(), new UTF8Encoding(encoderShouldEmitUTF8Identifier: true));
        }

        public static string ResolveFileName(string template)
        {
            // Ex: resultado_{yyyyMMdd_HHmmss}.csv
            var now = DateTime.Now;
            var start = template.IndexOf('{');
            var end = template.IndexOf('}');

            if (start >= 0 && end > start)
            {
                var fmt = template.Substring(start + 1, end - start - 1);
                var dt = now.ToString(fmt);
                return template.Substring(0, start) + dt + template.Substring(end + 1);
            }

            return template;
        }

        private static string Escape(string s)
        {
            s ??= "";
            if (s.Contains('"') || s.Contains('\n') || s.Contains('\r') || s.Contains(';') || s.Contains(','))
                return "\"" + s.Replace("\"", "\"\"") + "\"";
            return s;
        }
    }
}