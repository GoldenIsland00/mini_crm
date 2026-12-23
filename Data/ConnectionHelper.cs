using System;
using System.Configuration;
using System.Data.SqlClient;
using System.IO;
using System.Text;
using System.Xml;

namespace TeamPanelCRM.Data
{
    /// <summary>
    /// مدیریت Connection String برای کلاینت‌ها — تست، ذخیره و خواندن IP سرور
    /// </summary>
    public static class ConnectionHelper
    {
        public static string GetServerFromConfig()
        {
            try
            {
                var csb = new SqlConnectionStringBuilder(Db.ConnectionString);
                return csb.DataSource ?? "";
            }
            catch
            {
                return "";
            }
        }

        public static string GetPasswordFromConfig()
        {
            try
            {
                var csb = new SqlConnectionStringBuilder(Db.ConnectionString);
                return csb.Password ?? "";
            }
            catch
            {
                return "";
            }
        }

        public static string GetUserIdFromConfig()
        {
            try
            {
                var csb = new SqlConnectionStringBuilder(Db.ConnectionString);
                return string.IsNullOrEmpty(csb.UserID) ? "sa" : csb.UserID;
            }
            catch
            {
                return "sa";
            }
        }

        /// <summary>
        /// تست اتصال به سرور
        /// </summary>
        public static bool TestConnection(string server, string userId, string password, out string message)
        {
            message = "";
            if (string.IsNullOrWhiteSpace(server))
            {
                message = "آدرس سرور خالی است.";
                return false;
            }

            try
            {
                var csb = new SqlConnectionStringBuilder();
                csb.DataSource = server.Trim();
                csb.InitialCatalog = "master";
                csb.UserID = string.IsNullOrWhiteSpace(userId) ? "sa" : userId.Trim();
                csb.Password = password ?? "";
                csb.ConnectTimeout = 8;
                csb.TrustServerCertificate = true;

                using (var conn = new SqlConnection(csb.ConnectionString))
                {
                    conn.Open();
                    message = "اتصال موفق به سرور: " + server;
                    return true;
                }
            }
            catch (Exception ex)
            {
                message = "خطای اتصال: " + ex.Message;
                return false;
            }
        }

        /// <summary>
        /// ذخیره Connection String جدید در App.config کنار exe
        /// </summary>
        public static bool SaveConnectionString(string server, string userId, string password, out string message)
        {
            message = "";
            try
            {
                var configPath = AppDomain.CurrentDomain.SetupInformation.ConfigurationFile;
                if (!File.Exists(configPath))
                {
                    message = "فایل App.config پیدا نشد: " + configPath;
                    return false;
                }

                var csb = new SqlConnectionStringBuilder();
                csb.DataSource = server.Trim();
                csb.InitialCatalog = "TeamPanelCRM";
                csb.UserID = string.IsNullOrWhiteSpace(userId) ? "sa" : userId.Trim();
                csb.Password = password ?? "";
                csb.TrustServerCertificate = true;

                var doc = new XmlDocument();
                doc.Load(configPath);

                var nodes = doc.SelectNodes("//connectionStrings/add[@name='TeamPanelDb']");
                if (nodes == null || nodes.Count == 0)
                {
                    message = "کلید TeamPanelDb در App.config پیدا نشد.";
                    return false;
                }

                foreach (XmlNode n in nodes)
                {
                    if (n.Attributes != null && n.Attributes["connectionString"] != null)
                        n.Attributes["connectionString"].Value = csb.ConnectionString;
                }

                doc.Save(configPath);

                // رفرش ConfigurationManager
                ConfigurationManager.RefreshSection("connectionStrings");

                message = "تنظیمات سرور ذخیره شد.\nسرور: " + server;
                return true;
            }
            catch (Exception ex)
            {
                message = "خطا در ذخیره: " + ex.Message;
                return false;
            }
        }

        /// <summary>
        /// خواندن IP از فایل server-ip.txt کنار exe (اگر ادمین ساخته باشد)
        /// </summary>
        public static string TryReadServerIpFile()
        {
            try
            {
                var path = ServerIpHelper.FilePath;
                if (!File.Exists(path)) return null;
                var lines = File.ReadAllLines(path, Encoding.UTF8);
                // خط بعد از "IP اصلی"
                for (int i = 0; i < lines.Length - 1; i++)
                {
                    if (lines[i].Contains("IP اصلی") || lines[i].Contains("Connection String"))
                    {
                        var next = lines[i + 1].Trim();
                        if (next.StartsWith("Server=", StringComparison.OrdinalIgnoreCase))
                        {
                            // استخراج از connection string
                            var parts = next.Split(';');
                            foreach (var p in parts)
                            {
                                if (p.Trim().StartsWith("Server=", StringComparison.OrdinalIgnoreCase))
                                    return p.Trim().Substring(7).Trim();
                            }
                        }
                        else if (next.Length > 0 && !next.StartsWith("=") && !next.StartsWith("-"))
                            return next;
                    }
                }
            }
            catch { }
            return null;
        }
    }
}
