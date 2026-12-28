using System.Data;
using ClosedXML.Excel;
using ModbusAcquisitionSystem.Models;

namespace ModbusAcquisitionSystem.Services
{
    public sealed record ReportData(DataTable Detail, DataTable Statistics);

    /// <summary>由同一份历史快照生成明细与统计，UI 与 Excel 共用，保证口径一致。</summary>
    public static class ReportBuilder
    {
        public static ReportData Build(IReadOnlyCollection<HistoryRecord> history)
        {
            var snapshot = history.ToList();
            var tagKeys = snapshot.GroupBy(x => x.TagId).Select(g => g.First()).ToList();

            var dt = new DataTable();
            dt.Columns.Add("序号", typeof(int));
            dt.Columns.Add("采集时间", typeof(DateTime));
            dt.Columns.Add("设备");
            dt.Columns.Add("点位");
            dt.Columns.Add("数值", typeof(double));
            dt.Columns.Add("单位");
            dt.Columns.Add("状态");

            int index = 1;
            foreach (var rec in snapshot.OrderBy(x => x.Timestamp))
            {
                var row = dt.NewRow();
                row["序号"] = index++;
                row["采集时间"] = rec.Timestamp;
                row["设备"] = rec.DeviceName;
                row["点位"] = rec.TagName;
                if (rec.Value != null)
                    row["数值"] = Math.Round(rec.Value.Value, Math.Clamp(rec.Decimals, 0, 15));
                row["单位"] = rec.Unit ?? "";
                row["状态"] = rec.IsError ? "读取失败" : "正常";
                dt.Rows.Add(row);
            }

            var stat = new DataTable();
            stat.Columns.Add("设备");
            stat.Columns.Add("点位");
            stat.Columns.Add("单位");
            stat.Columns.Add("成功次数", typeof(int));
            stat.Columns.Add("失败次数", typeof(int));
            stat.Columns.Add("最小值", typeof(double));
            stat.Columns.Add("最大值", typeof(double));
            stat.Columns.Add("平均值", typeof(double));

            foreach (var group in snapshot.GroupBy(x => x.TagId))
            {
                var first = group.First();
                var success = group.Where(x => !x.IsError && x.Value.HasValue).ToList();
                var values = success.Select(x => x.Value!.Value).ToList();
                var r = stat.NewRow();
                r["设备"] = first.DeviceName;
                r["点位"] = first.TagName;
                r["单位"] = first.Unit ?? "";
                r["成功次数"] = success.Count;
                r["失败次数"] = group.Count(x => x.IsError);
                if (values.Count > 0)
                {
                    int dec = Math.Clamp(first.Decimals, 0, 15);
                    r["最小值"] = Math.Round(values.Min(), dec);
                    r["最大值"] = Math.Round(values.Max(), dec);
                    r["平均值"] = Math.Round(values.Average(), dec);
                }
                stat.Rows.Add(r);
            }
            return new ReportData(dt, stat);
        }

        public static void SaveExcel(ReportData report, string fullPath)
        {
            using var workbook = new XLWorkbook();
            WriteTable(workbook.Worksheets.Add("采集数据"), report.Detail, "yyyy-MM-dd HH:mm:ss.fff");
            WriteTable(workbook.Worksheets.Add("点位统计"), report.Statistics, null);
            workbook.SaveAs(fullPath);
        }

        private static void WriteTable(IXLWorksheet ws, DataTable table, string? dateFormat)
        {
            for (int c = 0; c < table.Columns.Count; c++)
            {
                ws.Cell(1, c + 1).Value = table.Columns[c].ColumnName;
                ws.Cell(1, c + 1).Style.Font.Bold = true;
            }
            for (int r = 0; r < table.Rows.Count; r++)
            {
                for (int c = 0; c < table.Columns.Count; c++)
                {
                    var value = table.Rows[r][c];
                    var cell = ws.Cell(r + 2, c + 1);
                    if (value == DBNull.Value || value == null) continue;
                    switch (value)
                    {
                        case DateTime dt:
                            cell.Value = dt;
                            if (dateFormat != null) cell.Style.DateFormat.Format = dateFormat;
                            break;
                        case int i: cell.Value = i; break;
                        case double d: cell.Value = d; break;
                        case decimal m: cell.Value = (double)m; break;
                        default: cell.Value = value.ToString(); break;
                    }
                }
            }
            ws.Columns().AdjustToContents();
        }
    }
}
