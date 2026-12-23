using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Windows.Forms;
using TeamPanelCRM.Models;

namespace TeamPanelCRM.Data
{
    /// <summary>
    /// خروجی اکسل (CSV با BOM یونیکد — در Excel به‌درستی باز می‌شود)
    /// </summary>
    public static class ExcelExporter
    {
        public static bool ExportLeads(IEnumerable<Lead> leads, string defaultFileName = null)
        {
            using (var sfd = new SaveFileDialog())
            {
                sfd.Filter = "Excel CSV (*.csv)|*.csv|همه فایل‌ها (*.*)|*.*";
                sfd.Title = "ذخیره خروجی سرنخ‌ها";
                sfd.FileName = defaultFileName ?? ("Leads_" + DateTime.Now.ToString("yyyyMMdd_HHmm") + ".csv");
                if (sfd.ShowDialog() != DialogResult.OK) return false;

                var sb = new StringBuilder();
                sb.AppendLine("نام,شرکت,تلفن,ایمیل,منبع,مرحله,ارزش,مسئول,پیگیری,توضیحات,تاریخ ایجاد");

                foreach (var l in leads)
                {
                    sb.AppendLine(string.Join(",",
                        Csv(l.Name),
                        Csv(l.Company),
                        Csv(l.Phone),
                        Csv(l.Email),
                        Csv(l.Source),
                        Csv(LeadStages.GetLabel(l.Stage)),
                        l.ValueAmount.ToString("0"),
                        Csv(l.AssignedTo),
                        l.FollowupDate.HasValue ? l.FollowupDate.Value.ToString("yyyy/MM/dd") : "",
                        Csv(l.Notes),
                        l.CreatedAt.ToLocalTime().ToString("yyyy/MM/dd HH:mm")
                    ));
                }

                // BOM for Excel UTF-8
                var bytes = Encoding.UTF8.GetPreamble();
                var content = Encoding.UTF8.GetBytes(sb.ToString());
                using (var fs = new FileStream(sfd.FileName, FileMode.Create, FileAccess.Write))
                {
                    fs.Write(bytes, 0, bytes.Length);
                    fs.Write(content, 0, content.Length);
                }
                return true;
            }
        }

        public static bool ExportTable(string title, string[] headers, IEnumerable<string[]> rows, string defaultFileName = null)
        {
            using (var sfd = new SaveFileDialog())
            {
                sfd.Filter = "Excel CSV (*.csv)|*.csv|همه فایل‌ها (*.*)|*.*";
                sfd.Title = "ذخیره خروجی " + title;
                sfd.FileName = defaultFileName ?? (title + "_" + DateTime.Now.ToString("yyyyMMdd_HHmm") + ".csv");
                if (sfd.ShowDialog() != DialogResult.OK) return false;

                var sb = new StringBuilder();
                sb.AppendLine(string.Join(",", Array.ConvertAll(headers, Csv)));

                foreach (var row in rows)
                {
                    var cells = new string[row.Length];
                    for (int i = 0; i < row.Length; i++)
                        cells[i] = Csv(row[i]);
                    sb.AppendLine(string.Join(",", cells));
                }

                var bytes = Encoding.UTF8.GetPreamble();
                var content = Encoding.UTF8.GetBytes(sb.ToString());
                using (var fs = new FileStream(sfd.FileName, FileMode.Create, FileAccess.Write))
                {
                    fs.Write(bytes, 0, bytes.Length);
                    fs.Write(content, 0, content.Length);
                }
                return true;
            }
        }

        private static string Csv(string s)
        {
            if (s == null) return "\"\"";
            s = s.Replace("\"", "\"\"");
            if (s.Contains(",") || s.Contains("\"") || s.Contains("\n") || s.Contains("\r"))
                return "\"" + s + "\"";
            return s;
        }
    }
}
