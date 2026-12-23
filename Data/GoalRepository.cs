using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using TeamPanelCRM.Models;

namespace TeamPanelCRM.Data
{
    public static class GoalRepository
    {
        private static readonly PersianCalendar Pc = new PersianCalendar();

        public static void GetCurrentShamsi(out int year, out int month)
        {
            var t = DateTime.Today;
            year = Pc.GetYear(t);
            month = Pc.GetMonth(t);
        }

        public static MonthlyGoal GetGoal(string userId, int year, int month)
        {
            var dt = Db.Query(@"
                SELECT Id, UserId, ShamsiYear, ShamsiMonth,
                       SalesTargetAmount, SalesTargetCount,
                       SupportTargetAmount, SupportTargetCount, CreatedAt
                FROM dbo.MonthlyGoals
                WHERE UserId=@u AND ShamsiYear=@y AND ShamsiMonth=@m",
                Db.P("@u", userId), Db.P("@y", year), Db.P("@m", month));
            if (dt.Rows.Count == 0) return null;
            return MapGoal(dt.Rows[0]);
        }

        public static MonthlyGoal GetCurrentGoal(string userId)
        {
            int y, m;
            GetCurrentShamsi(out y, out m);
            return GetGoal(userId, y, m);
        }

        public static void SaveGoal(MonthlyGoal g)
        {
            var existing = GetGoal(g.UserId, g.ShamsiYear, g.ShamsiMonth);
            if (existing == null)
            {
                g.Id = Db.NewId();
                g.CreatedAt = DateTime.UtcNow;
                Db.Execute(@"
                    INSERT INTO dbo.MonthlyGoals
                    (Id, UserId, ShamsiYear, ShamsiMonth, SalesTargetAmount, SalesTargetCount,
                     SupportTargetAmount, SupportTargetCount, CreatedAt)
                    VALUES
                    (@id,@u,@y,@m,@sa,@sc,@spa,@spc,@c)",
                    Db.P("@id", g.Id), Db.P("@u", g.UserId),
                    Db.P("@y", g.ShamsiYear), Db.P("@m", g.ShamsiMonth),
                    Db.P("@sa", g.SalesTargetAmount), Db.P("@sc", g.SalesTargetCount),
                    Db.P("@spa", g.SupportTargetAmount), Db.P("@spc", g.SupportTargetCount),
                    Db.P("@c", g.CreatedAt));
            }
            else
            {
                Db.Execute(@"
                    UPDATE dbo.MonthlyGoals SET
                        SalesTargetAmount=@sa, SalesTargetCount=@sc,
                        SupportTargetAmount=@spa, SupportTargetCount=@spc
                    WHERE Id=@id",
                    Db.P("@sa", g.SalesTargetAmount), Db.P("@sc", g.SalesTargetCount),
                    Db.P("@spa", g.SupportTargetAmount), Db.P("@spc", g.SupportTargetCount),
                    Db.P("@id", existing.Id));
            }
        }

        /// <summary>
        /// جمع مبلغ و تعداد فروش موفق (won) در ماه شمسی جاری برای کاربر
        /// </summary>
        public static void GetSalesProgress(string userId, int year, int month, out decimal amount, out int count)
        {
            amount = 0;
            count = 0;
            var leads = LeadRepository.GetAll();
            foreach (var l in leads)
            {
                if (l.Stage != "won") continue;
                if (l.AssignedTo != userId && l.CreatedBy != userId) continue;
                // تاریخ مرجع: UpdatedAt یا CreatedAt
                DateTime dt = l.UpdatedAt.HasValue ? l.UpdatedAt.Value : l.CreatedAt;
                if (Pc.GetYear(dt) == year && Pc.GetMonth(dt) == month)
                {
                    amount += l.ValueAmount;
                    count++;
                }
            }
        }

        public static void GetSupportProgress(string userId, int year, int month, out decimal amount, out int count)
        {
            amount = 0;
            count = 0;
            var dt = Db.Query(@"
                SELECT Amount, EntryDate FROM dbo.SupportEntries WHERE UserId=@u",
                Db.P("@u", userId));
            foreach (DataRow r in dt.Rows)
            {
                DateTime ed = Convert.ToDateTime(r["EntryDate"]);
                if (Pc.GetYear(ed) == year && Pc.GetMonth(ed) == month)
                {
                    amount += Convert.ToDecimal(r["Amount"]);
                    count++;
                }
            }
        }

        public static void AddSupportEntry(string userId, decimal amount, string title)
        {
            Db.Execute(@"
                INSERT INTO dbo.SupportEntries (Id, UserId, Amount, Title, EntryDate, CreatedAt)
                VALUES (@id,@u,@a,@t,@d,@c)",
                Db.P("@id", Db.NewId()),
                Db.P("@u", userId),
                Db.P("@a", amount),
                Db.P("@t", title ?? ""),
                Db.P("@d", DateTime.Today),
                Db.P("@c", DateTime.UtcNow));
        }

        public static List<SupportEntry> GetSupportEntries(string userId, int year, int month)
        {
            var list = new List<SupportEntry>();
            var dt = Db.Query(@"
                SELECT Id, UserId, Amount, Title, EntryDate, CreatedAt
                FROM dbo.SupportEntries WHERE UserId=@u ORDER BY EntryDate DESC, CreatedAt DESC",
                Db.P("@u", userId));
            foreach (DataRow r in dt.Rows)
            {
                DateTime ed = Convert.ToDateTime(r["EntryDate"]);
                if (Pc.GetYear(ed) != year || Pc.GetMonth(ed) != month) continue;
                list.Add(new SupportEntry
                {
                    Id = r["Id"].ToString(),
                    UserId = r["UserId"].ToString(),
                    Amount = Convert.ToDecimal(r["Amount"]),
                    Title = r["Title"] == DBNull.Value ? "" : r["Title"].ToString(),
                    EntryDate = ed,
                    CreatedAt = Convert.ToDateTime(r["CreatedAt"])
                });
            }
            return list;
        }

        private static MonthlyGoal MapGoal(DataRow r)
        {
            return new MonthlyGoal
            {
                Id = r["Id"].ToString(),
                UserId = r["UserId"].ToString(),
                ShamsiYear = Convert.ToInt32(r["ShamsiYear"]),
                ShamsiMonth = Convert.ToInt32(r["ShamsiMonth"]),
                SalesTargetAmount = Convert.ToDecimal(r["SalesTargetAmount"]),
                SalesTargetCount = Convert.ToInt32(r["SalesTargetCount"]),
                SupportTargetAmount = Convert.ToDecimal(r["SupportTargetAmount"]),
                SupportTargetCount = Convert.ToInt32(r["SupportTargetCount"]),
                CreatedAt = Convert.ToDateTime(r["CreatedAt"])
            };
        }
    }
}
