using System;
using System.Collections.Generic;
using System.Data;
using TeamPanelCRM.Models;

namespace TeamPanelCRM.Data
{
    public static class TaskRepository
    {
        public static List<TaskItem> GetByOwner(string ownerId)
        {
            var list = new List<TaskItem>();
            var dt = Db.Query(@"
                SELECT Id, OwnerId, Title, CountValue, DayDate, CreatedAt
                FROM dbo.Tasks
                WHERE OwnerId = @o
                ORDER BY CreatedAt",
                Db.P("@o", ownerId));
            foreach (DataRow r in dt.Rows)
                list.Add(Map(r));
            return list;
        }

        public static void Add(string ownerId, string title)
        {
            var id = Db.NewId();
            Db.Execute(@"
                INSERT INTO dbo.Tasks (Id, OwnerId, Title, CountValue, DayDate)
                VALUES (@id, @o, @t, 0, @d)",
                Db.P("@id", id),
                Db.P("@o", ownerId),
                Db.P("@t", title),
                Db.P("@d", Db.TodayDate()));
        }

        public static void Increment(string id)
        {
            RolloverIfNeeded(id);
            Db.Execute(@"
                UPDATE dbo.Tasks
                SET CountValue = CountValue + 1, DayDate = @d
                WHERE Id = @id",
                Db.P("@d", Db.TodayDate()), Db.P("@id", id));
        }

        public static void Decrement(string id)
        {
            Db.Execute(@"
                UPDATE dbo.Tasks
                SET CountValue = CASE WHEN CountValue > 0 THEN CountValue - 1 ELSE 0 END,
                    DayDate = @d
                WHERE Id = @id",
                Db.P("@d", Db.TodayDate()), Db.P("@id", id));
        }

        public static void UpdateTitle(string id, string title)
        {
            Db.Execute("UPDATE dbo.Tasks SET Title = @t WHERE Id = @id",
                Db.P("@t", title), Db.P("@id", id));
        }

        public static void Delete(string id)
        {
            Db.Execute("DELETE FROM dbo.Tasks WHERE Id = @id", Db.P("@id", id));
        }

        public static int GetTodayTotal(string ownerId)
        {
            var o = Db.Scalar(@"
                SELECT ISNULL(SUM(CountValue), 0)
                FROM dbo.Tasks
                WHERE OwnerId = @o AND DayDate = @d",
                Db.P("@o", ownerId), Db.P("@d", Db.TodayDate()));
            return Convert.ToInt32(o);
        }

        /// <summary>
        /// اگر وظیفه مربوط به روز قبل باشد، در History ذخیره و شمارنده صفر می‌شود.
        /// </summary>
        public static void RolloverAll()
        {
            var today = Db.TodayDate();
            var dt = Db.Query(@"
                SELECT Id, OwnerId, Title, CountValue, DayDate
                FROM dbo.Tasks
                WHERE DayDate < @d AND CountValue > 0",
                Db.P("@d", today));

            foreach (DataRow r in dt.Rows)
            {
                var ownerId = r["OwnerId"].ToString();
                var day = Convert.ToDateTime(r["DayDate"]).Date;
                var histId = ownerId + "_" + day.ToString("yyyy-MM-dd");
                var title = r["Title"].ToString();
                var count = Convert.ToInt32(r["CountValue"]);

                // اگر رکورد history وجود ندارد بساز
                var exists = Db.Scalar("SELECT COUNT(1) FROM dbo.History WHERE Id = @id", Db.P("@id", histId));
                if (Convert.ToInt32(exists) == 0)
                {
                    var itemsJson = "[{\"t\":\"" + title.Replace("\"", "\\\"") + "\",\"c\":" + count + "}]";
                    Db.Execute(@"
                        INSERT INTO dbo.History (Id, OwnerId, DayDate, Total, ItemsJson)
                        VALUES (@id, @o, @d, @t, @j)",
                        Db.P("@id", histId),
                        Db.P("@o", ownerId),
                        Db.P("@d", day),
                        Db.P("@t", count),
                        Db.P("@j", itemsJson));
                }
            }

            // صفر کردن شمارنده‌های روزهای قبل
            Db.Execute("UPDATE dbo.Tasks SET CountValue = 0, DayDate = @d WHERE DayDate < @d",
                Db.P("@d", today));
        }

        private static void RolloverIfNeeded(string taskId)
        {
            var dt = Db.Query("SELECT DayDate, CountValue, OwnerId, Title FROM dbo.Tasks WHERE Id = @id",
                Db.P("@id", taskId));
            if (dt.Rows.Count == 0) return;
            var day = Convert.ToDateTime(dt.Rows[0]["DayDate"]).Date;
            if (day >= Db.TodayDate()) return;
            RolloverAll();
        }

        private static TaskItem Map(DataRow r)
        {
            return new TaskItem
            {
                Id = r["Id"].ToString(),
                OwnerId = r["OwnerId"].ToString(),
                Title = r["Title"].ToString(),
                CountValue = Convert.ToInt32(r["CountValue"]),
                DayDate = Convert.ToDateTime(r["DayDate"]),
                CreatedAt = Convert.ToDateTime(r["CreatedAt"])
            };
        }
    }
}
