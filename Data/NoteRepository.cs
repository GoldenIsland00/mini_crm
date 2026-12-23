using System;
using System.Collections.Generic;
using System.Data;
using TeamPanelCRM.Models;

namespace TeamPanelCRM.Data
{
    public static class NoteRepository
    {
        public static List<NoteItem> GetAll()
        {
            var list = new List<NoteItem>();
            var dt = Db.Query(@"
                SELECT Id, OwnerId, Name, Phone, PackageNo, NoteText, NoteDate, IsDone, CreatedAt
                FROM dbo.Notes
                ORDER BY NoteDate, CreatedAt");
            foreach (DataRow r in dt.Rows)
                list.Add(Map(r));
            return list;
        }

        public static List<NoteItem> GetByFilter(string filter)
        {
            // filter: today | past | future | all
            var today = Db.TodayDate();
            string where = "";
            if (filter == "today") where = "WHERE NoteDate = @d";
            else if (filter == "past") where = "WHERE NoteDate < @d";
            else if (filter == "future") where = "WHERE NoteDate > @d";

            var list = new List<NoteItem>();
            var dt = Db.Query(@"
                SELECT Id, OwnerId, Name, Phone, PackageNo, NoteText, NoteDate, IsDone, CreatedAt
                FROM dbo.Notes
                " + where + @"
                ORDER BY NoteDate, CreatedAt",
                Db.P("@d", today));
            foreach (DataRow r in dt.Rows)
                list.Add(Map(r));
            return list;
        }

        public static int CountToday()
        {
            var o = Db.Scalar("SELECT COUNT(1) FROM dbo.Notes WHERE NoteDate = @d",
                Db.P("@d", Db.TodayDate()));
            return Convert.ToInt32(o);
        }

        public static void Add(NoteItem n)
        {
            n.Id = Db.NewId();
            Db.Execute(@"
                INSERT INTO dbo.Notes (Id, OwnerId, Name, Phone, PackageNo, NoteText, NoteDate, IsDone)
                VALUES (@id, @o, @n, @p, @pkg, @t, @d, @done)",
                Db.P("@id", n.Id),
                Db.P("@o", n.OwnerId),
                Db.P("@n", n.Name),
                Db.P("@p", n.Phone),
                Db.P("@pkg", n.PackageNo),
                Db.P("@t", n.NoteText),
                Db.P("@d", n.NoteDate.Date),
                Db.P("@done", n.IsDone));
        }

        public static void Update(NoteItem n)
        {
            Db.Execute(@"
                UPDATE dbo.Notes SET
                    Name = @n, Phone = @p, PackageNo = @pkg, NoteText = @t,
                    NoteDate = @d, IsDone = @done
                WHERE Id = @id",
                Db.P("@n", n.Name),
                Db.P("@p", n.Phone),
                Db.P("@pkg", n.PackageNo),
                Db.P("@t", n.NoteText),
                Db.P("@d", n.NoteDate.Date),
                Db.P("@done", n.IsDone),
                Db.P("@id", n.Id));
        }

        public static void ToggleDone(string id)
        {
            Db.Execute("UPDATE dbo.Notes SET IsDone = CASE WHEN IsDone = 1 THEN 0 ELSE 1 END WHERE Id = @id",
                Db.P("@id", id));
        }

        public static void Delete(string id)
        {
            Db.Execute("DELETE FROM dbo.Notes WHERE Id = @id", Db.P("@id", id));
        }

        private static NoteItem Map(DataRow r)
        {
            return new NoteItem
            {
                Id = r["Id"].ToString(),
                OwnerId = r["OwnerId"].ToString(),
                Name = r["Name"] == DBNull.Value ? null : r["Name"].ToString(),
                Phone = r["Phone"] == DBNull.Value ? null : r["Phone"].ToString(),
                PackageNo = r["PackageNo"] == DBNull.Value ? null : r["PackageNo"].ToString(),
                NoteText = r["NoteText"] == DBNull.Value ? null : r["NoteText"].ToString(),
                NoteDate = Convert.ToDateTime(r["NoteDate"]),
                IsDone = Convert.ToBoolean(r["IsDone"]),
                CreatedAt = Convert.ToDateTime(r["CreatedAt"])
            };
        }
    }
}
