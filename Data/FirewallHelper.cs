using System;
using System.Diagnostics;
using System.Security.Principal;

namespace TeamPanelCRM.Data
{
    /// <summary>
    /// تلاش برای باز کردن پورت SQL Server (1433) در فایروال ویندوز.
    /// برای موفقیت معمولاً برنامه باید «Run as Administrator» اجرا شود.
    /// </summary>
    public static class FirewallHelper
    {
        public const int SqlPort = 1433;
        public static string LastMessage { get; private set; }

        public static bool IsRunningAsAdmin()
        {
            try
            {
                var id = WindowsIdentity.GetCurrent();
                var principal = new WindowsPrincipal(id);
                return principal.IsInRole(WindowsBuiltInRole.Administrator);
            }
            catch
            {
                return false;
            }
        }

        /// <summary>
        /// پورت TCP 1433 را در Windows Firewall باز می‌کند (Inbound).
        /// </summary>
        public static bool EnsureSqlPortOpen()
        {
            try
            {
                // روش ۱: netsh (روی بیشتر ویندوزها کار می‌کند)
                string ruleName = "TeamPanelCRM SQL 1433";

                // اگر قانون از قبل هست، حذف و دوباره می‌سازیم تا مطمئن شویم فعال است
                RunHidden("netsh", "advfirewall firewall delete rule name=\"" + ruleName + "\"");

                int exit = RunHidden("netsh",
                    "advfirewall firewall add rule name=\"" + ruleName + "\" " +
                    "dir=in action=allow protocol=TCP localport=" + SqlPort + " " +
                    "profile=any enable=yes");

                if (exit == 0)
                {
                    LastMessage = "پورت " + SqlPort + " در فایروال باز شد.";
                    return true;
                }

                // روش ۲: PowerShell (ویندوز ۸ به بعد)
                exit = RunHidden("powershell",
                    "-NoProfile -ExecutionPolicy Bypass -Command \"" +
                    "New-NetFirewallRule -DisplayName '" + ruleName + "' " +
                    "-Direction Inbound -Protocol TCP -LocalPort " + SqlPort + " " +
                    "-Action Allow -Profile Any -ErrorAction SilentlyContinue | Out-Null; " +
                    "if (-not $?) { exit 1 } else { exit 0 }\"");

                if (exit == 0)
                {
                    LastMessage = "پورت " + SqlPort + " با PowerShell باز شد.";
                    return true;
                }

                if (!IsRunningAsAdmin())
                {
                    LastMessage = "برای باز کردن پورت فایروال، برنامه را با حق Administrator اجرا کنید.";
                }
                else
                {
                    LastMessage = "باز کردن پورت فایروال ناموفق بود (کد خروج: " + exit + ").";
                }
                return false;
            }
            catch (Exception ex)
            {
                LastMessage = "خطای فایروال: " + ex.Message;
                return false;
            }
        }

        private static int RunHidden(string fileName, string arguments)
        {
            var psi = new ProcessStartInfo
            {
                FileName = fileName,
                Arguments = arguments,
                UseShellExecute = false,
                CreateNoWindow = true,
                RedirectStandardOutput = true,
                RedirectStandardError = true,
                WindowStyle = ProcessWindowStyle.Hidden
            };
            using (var p = Process.Start(psi))
            {
                if (p == null) return -1;
                p.WaitForExit(15000);
                return p.ExitCode;
            }
        }
    }
}
