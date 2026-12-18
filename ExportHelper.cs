Vtes
using System;
using System.Data;
using System.IO;
using System.Text;
using System.Windows.Forms;
using W_D1;

namespace W_D1
{
    public static class ExportHelper
    {
        /// <summary>
        /// 將 DataTable 匯出為 Big5 CSV，並彈出「另存新檔」對話框
        /// </summary>
        public static bool ExportToCsv(DataTable dt, string defaultFileName)
        {
            using var dlg = new SaveFileDialog
            {
                Title = "匯出 CSV",
                Filter = "CSV 檔案 (*.csv)|*.csv|所有檔案 (*.*)|*.*",
                FileName = defaultFileName,
                DefaultExt = "csv"
            };

            if (dlg.ShowDialog() != DialogResult.OK) return false;

            try
            {
                Encoding.RegisterProvider(CodePagesEncodingProvider.Instance);
                var enc = Encoding.GetEncoding(950); // Big5

                using var sw = new StreamWriter(dlg.FileName, false, enc);

                // 標題列
                var headers = new string[dt.Columns.Count];
                for (int i = 0; i < dt.Columns.Count; i++)
                    headers[i] = QuoteCsvField(dt.Columns[i].ColumnName);
                sw.WriteLine(string.Join(",", headers));

                // 資料列
                foreach (DataRow row in dt.Rows)
                {
                    var fields = new string[dt.Columns.Count];
                    for (int i = 0; i < dt.Columns.Count; i++)
                        fields[i] = QuoteCsvField(row[i]?.ToString() ?? "");
                    sw.WriteLine(string.Join(",", fields));
                }

                MessageBox.Show($"匯出完成！\n共 {dt.Rows.Count} 筆資料\n\n儲存至：{dlg.FileName}",
                    "匯出成功", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return true;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"匯出失敗：{ex.Message}", "錯誤", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }

        /// <summary>
        /// 匯出出廠 LOG（T_DISPATCH_LOG），支援日期區間篩選
        /// </summary>
        public static void ExportDispatchLog(DateTime? from = null, DateTime? to = null)
        {
            var dt = DatabaseHelper.GetTableData("T_DISPATCH_LOG");

            // 日期篩選
            if (from.HasValue || to.HasValue)
            {
                var filtered = dt.Clone();
                foreach (DataRow row in dt.Rows)
                {
                    if (!DateTime.TryParse(row["LOG_TIME"]?.ToString(), out DateTime logTime)) continue;
                    if (from.HasValue && logTime.Date < from.Value.Date) continue;
                    if (to.HasValue && logTime.Date > to.Value.Date) continue;
                    filtered.ImportRow(row);
                }
                dt = filtered;
            }

            string fname = $"出廠LOG_{DateTime.Now:yyyyMMdd_HHmm}.csv";
            ExportToCsv(dt, fname);
        }

        private static string QuoteCsvField(string s)
        {
            if (s.Contains(',') || s.Contains('"') || s.Contains('\n'))
                return $"\"{s.Replace("\"", "\"\"")}\"";
            return s;
        }
    }
}
