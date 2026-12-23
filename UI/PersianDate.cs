using System;
using System.Globalization;

namespace TeamPanelCRM.UI
{
    /// <summary>
    /// تبدیل تاریخ میلادی به شمسی – سازگار با .NET 4.5.2
    /// </summary>
    public static class PersianDate
    {
        private static readonly PersianCalendar Pc = new PersianCalendar();
        private static readonly string[] MonthNames = new string[]
        {
            "فروردین", "اردیبهشت", "خرداد", "تیر", "مرداد", "شهریور",
            "مهر", "آبان", "آذر", "دی", "بهمن", "اسفند"
        };
        private static readonly string[] WeekDays = new string[]
        {
            "یکشنبه", "دوشنبه", "سه‌شنبه", "چهارشنبه", "پنجشنبه", "جمعه", "شنبه"
        };

        public static string ToShamsi(DateTime dt)
        {
            int y = Pc.GetYear(dt);
            int m = Pc.GetMonth(dt);
            int d = Pc.GetDayOfMonth(dt);
            return string.Format("{0:0000}/{1:00}/{2:00}", y, m, d);
        }

        public static string ToShamsiLong(DateTime dt)
        {
            int y = Pc.GetYear(dt);
            int m = Pc.GetMonth(dt);
            int d = Pc.GetDayOfMonth(dt);
            string wd = WeekDays[(int)dt.DayOfWeek];
            return string.Format("{0} {1} {2} {3}", wd, d, MonthNames[m - 1], y);
        }

        public static string TodayLong()
        {
            return ToShamsiLong(DateTime.Today);
        }
    }
}
