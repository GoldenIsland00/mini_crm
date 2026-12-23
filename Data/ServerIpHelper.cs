using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.NetworkInformation;
using System.Net.Sockets;
using System.Text;

namespace TeamPanelCRM.Data
{
    /// <summary>
    /// هنگام ورود ادمین، فایل IP سرور را کنار برنامه می‌سازد
    /// تا بقیه کلاینت‌ها آدرس را بدانند.
    /// </summary>
    public static class ServerIpHelper
    {
        public const string FileName = "server-ip.txt";

        /// <summary>
        /// مسیر فایل کنار فایل exe
        /// </summary>
        public static string FilePath
        {
            get
            {
                var dir = AppDomain.CurrentDomain.BaseDirectory;
                return Path.Combine(dir, FileName);
            }
        }

        /// <summary>
        /// آدرس‌های IPv4 محلی ماشین فعلی (غیر loopback)
        /// </summary>
        public static List<string> GetLocalIPv4Addresses()
        {
            var list = new List<string>();
            try
            {
                foreach (var ni in NetworkInterface.GetAllNetworkInterfaces())
                {
                    if (ni.OperationalStatus != OperationalStatus.Up)
                        continue;
                    if (ni.NetworkInterfaceType == NetworkInterfaceType.Loopback)
                        continue;

                    var props = ni.GetIPProperties();
                    foreach (var addr in props.UnicastAddresses)
                    {
                        if (addr.Address.AddressFamily != AddressFamily.InterNetwork)
                            continue;
                        var ip = addr.Address.ToString();
                        if (ip.StartsWith("127.")) continue;
                        if (!list.Contains(ip))
                            list.Add(ip);
                    }
                }
            }
            catch
            {
                // نادیده
            }

            // روش جایگزین
            if (list.Count == 0)
            {
                try
                {
                    var host = Dns.GetHostEntry(Dns.GetHostName());
                    foreach (var a in host.AddressList)
                    {
                        if (a.AddressFamily == AddressFamily.InterNetwork && !IPAddress.IsLoopback(a))
                        {
                            var ip = a.ToString();
                            if (!list.Contains(ip)) list.Add(ip);
                        }
                    }
                }
                catch { }
            }

            return list;
        }

        /// <summary>
        /// نوشتن فایل server-ip.txt کنار exe
        /// </summary>
        public static string WriteServerIpFile(string adminName)
        {
            var ips = GetLocalIPv4Addresses();
            var primary = ips.FirstOrDefault() ?? "نامشخص";

            var sb = new StringBuilder();
            sb.AppendLine("========================================");
            sb.AppendLine("  آدرس IP سرور - پنل مدیریت تیم");
            sb.AppendLine("========================================");
            sb.AppendLine();
            sb.AppendLine("تاریخ ثبت: " + DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss"));
            sb.AppendLine("ثبت‌کننده (ادمین): " + (adminName ?? ""));
            sb.AppendLine();
            sb.AppendLine("IP اصلی (برای Connection String):");
            sb.AppendLine(primary);
            sb.AppendLine();
            if (ips.Count > 1)
            {
                sb.AppendLine("سایر آدرس‌های این ماشین:");
                foreach (var ip in ips)
                    sb.AppendLine("  - " + ip);
                sb.AppendLine();
            }
            sb.AppendLine("نمونه Connection String برای کلاینت‌ها:");
            sb.AppendLine("Server=" + primary + ";Database=TeamPanelCRM;User Id=sa;Password=رمز_شما;TrustServerCertificate=True;");
            sb.AppendLine();
            sb.AppendLine("پورت پیش‌فرض SQL Server: 1433");
            sb.AppendLine("========================================");

            var path = FilePath;
            File.WriteAllText(path, sb.ToString(), Encoding.UTF8);
            return path;
        }
    }
}
