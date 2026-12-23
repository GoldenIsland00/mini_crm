using System;
using System.Text;
using System.Windows.Forms;
using TeamPanelCRM.Data;
using TeamPanelCRM.Forms;

namespace TeamPanelCRM
{
    static class Program
    {
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.CurrentCulture = new System.Globalization.CultureInfo("fa-IR");

            // ----- ۱) ساخت خودکار دیتابیس و جدول‌ها -----
            bool dbOk = false;
            try
            {
                dbOk = DatabaseInitializer.EnsureCreated();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "خطا در آماده‌سازی دیتابیس:\n\n" + ex.Message +
                    "\n\nConnection String داخل App.config را بررسی کنید.\n" +
                    "SQL Server باید نصب و در حال اجرا باشد.",
                    "خطای دیتابیس",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
                return;
            }

            if (!dbOk)
            {
                MessageBox.Show(
                    DatabaseInitializer.LastMessage +
                    "\n\nنمونه Connection String:\n" +
                    "Server=localhost;Database=TeamPanelCRM;User Id=sa;Password=رمز_شما;",
                    "خطای دیتابیس",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
                return;
            }

            // ----- ۲) باز کردن پورت فایروال (نیاز به Run as Administrator) -----
            bool fwOk = FirewallHelper.EnsureSqlPortOpen();
            var startupInfo = new StringBuilder();
            startupInfo.AppendLine(DatabaseInitializer.LastMessage);
            startupInfo.AppendLine(FirewallHelper.LastMessage);

            if (!fwOk && !FirewallHelper.IsRunningAsAdmin())
            {
                startupInfo.AppendLine();
                startupInfo.AppendLine("نکته: برای باز شدن خودکار پورت، برنامه را");
                startupInfo.AppendLine("با راست‌کلیک → Run as administrator اجرا کنید.");
            }

            // فقط در اولین اجراهای سرور مفید است؛ کوتاه نشان می‌دهیم
            // MessageBox.Show(startupInfo.ToString(), "آماده‌سازی سرور", MessageBoxButtons.OK, MessageBoxIcon.Information);

            using (var login = new LoginForm())
            {
                if (login.ShowDialog() == DialogResult.OK)
                {
                    if (login.LoggedInUser != null && login.LoggedInUser.IsAdmin)
                    {
                        // فایل IP + خلاصه وضعیت سرور
                        var msg = new StringBuilder();
                        msg.AppendLine(DatabaseInitializer.LastMessage);
                        msg.AppendLine(FirewallHelper.LastMessage);
                        if (!string.IsNullOrEmpty(login.ServerIpFilePath))
                        {
                            msg.AppendLine();
                            msg.AppendLine("فایل IP ساخته شد:");
                            msg.AppendLine(login.ServerIpFilePath);
                        }
                        MessageBox.Show(msg.ToString(), "وضعیت سرور (ادمین)", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }

                    Application.Run(new MainForm(login.LoggedInUser));
                }
            }
        }
    }
}
