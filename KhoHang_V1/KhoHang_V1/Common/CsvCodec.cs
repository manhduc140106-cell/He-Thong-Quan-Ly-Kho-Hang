using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Text;

namespace KhoHang_V1.Common
{
    public static class CsvCodec
    {
        public static DataTable ReadCsvToDataTable(string filePath)
        {
            string content = File.ReadAllText(filePath, Encoding.UTF8);
            List<string[]> rows = ParseRecords(content);

            var table = new DataTable();
            table.Columns.Add("PSKU", typeof(string));
            table.Columns.Add("PName", typeof(string));
            table.Columns.Add("PCategory", typeof(string));
            table.Columns.Add("PLocation", typeof(string));
            table.Columns.Add("PStock", typeof(string));

            if (rows.Count <= 1)
            {
                return table;
            }

            string[] header = rows[0];
            int idxSku = FindColumn(header, "PSKU", 0);
            int idxName = FindColumn(header, "PName", 1);
            int idxCat = FindColumn(header, "PCategory", 2);
            int idxLoc = FindOptionalColumn(header, "PLocation");
            int idxStock = FindColumn(header, "PStock", idxLoc >= 0 ? 4 : 3);

            for (int i = 1; i < rows.Count; i++)
            {
                string[] cols = rows[i];
                if (cols.Length == 0 || (cols.Length == 1 && string.IsNullOrWhiteSpace(cols[0])))
                {
                    continue;
                }

                string sku = GetField(cols, idxSku);
                string name = GetField(cols, idxName);
                string cat = GetField(cols, idxCat);
                string loc = idxLoc >= 0 ? GetField(cols, idxLoc) : string.Empty;
                string stock = GetField(cols, idxStock);

                if (string.IsNullOrWhiteSpace(sku) && string.IsNullOrWhiteSpace(name))
                {
                    continue;
                }

                table.Rows.Add(sku, name, cat, loc, stock);
            }

            return table;
        }

        public static void WriteDataTableToCsv(string filePath, DataTable table, string[] columnOrder)
        {
            var sb = new StringBuilder();
            for (int i = 0; i < columnOrder.Length; i++)
            {
                if (i > 0) sb.Append(',');
                sb.Append(EscapeField(columnOrder[i]));
            }
            sb.AppendLine();

            foreach (DataRow row in table.Rows)
            {
                for (int i = 0; i < columnOrder.Length; i++)
                {
                    if (i > 0) sb.Append(',');
                    string col = columnOrder[i];
                    string val = table.Columns.Contains(col) && row[col] != DBNull.Value
                        ? row[col].ToString()
                        : string.Empty;
                    sb.Append(EscapeField(val));
                }
                sb.AppendLine();
            }

            File.WriteAllText(filePath, sb.ToString(), new UTF8Encoding(encoderShouldEmitUTF8Identifier: true));
        }

        public static string EscapeField(string value)
        {
            if (string.IsNullOrEmpty(value)) return string.Empty;
            bool needsQuotes = value.IndexOfAny(new[] { ',', '"', '\r', '\n' }) >= 0;
            if (!needsQuotes) return value;
            return "\"" + value.Replace("\"", "\"\"") + "\"";
        }

        public static List<string[]> ParseRecords(string content)
        {
            var records = new List<string[]>();
            if (string.IsNullOrEmpty(content)) return records;

            int index = 0;
            if (content[0] == '\uFEFF') index = 1;

            var fields = new List<string>();
            var field = new StringBuilder();
            bool inQuotes = false;

            while (index < content.Length)
            {
                char ch = content[index];
                if (inQuotes)
                {
                    if (ch == '"')
                    {
                        if (index + 1 < content.Length && content[index + 1] == '"')
                        {
                            field.Append('"');
                            index += 2;
                            continue;
                        }
                        inQuotes = false;
                        index++;
                        continue;
                    }
                    field.Append(ch);
                    index++;
                    continue;
                }

                if (ch == '"')
                {
                    inQuotes = true;
                    index++;
                    continue;
                }
                if (ch == ',')
                {
                    fields.Add(field.ToString());
                    field.Clear();
                    index++;
                    continue;
                }
                if (ch == '\r')
                {
                    fields.Add(field.ToString());
                    field.Clear();
                    records.Add(fields.ToArray());
                    fields.Clear();
                    index += (index + 1 < content.Length && content[index + 1] == '\n') ? 2 : 1;
                    continue;
                }
                if (ch == '\n')
                {
                    fields.Add(field.ToString());
                    field.Clear();
                    records.Add(fields.ToArray());
                    fields.Clear();
                    index++;
                    continue;
                }

                field.Append(ch);
                index++;
            }

            if (field.Length > 0 || fields.Count > 0)
            {
                fields.Add(field.ToString());
                records.Add(fields.ToArray());
            }

            return records;
        }

        private static int FindColumn(string[] header, string name, int fallback)
        {
            int idx = FindOptionalColumn(header, name);
            return idx >= 0 ? idx : fallback;
        }

        private static int FindOptionalColumn(string[] header, string name)
        {
            for (int i = 0; i < header.Length; i++)
            {
                if (string.Equals(header[i].Trim(), name, StringComparison.OrdinalIgnoreCase))
                {
                    return i;
                }
            }
            return -1;
        }

        private static string GetField(string[] cols, int index)
        {
            if (index < 0 || index >= cols.Length) return string.Empty;
            return cols[index].Trim();
        }
    }
}
