using System;
using System.Collections.Generic;
using System.Data;
using TeamPanelCRM.Models;

namespace TeamPanelCRM.Data
{
    public static class UserRepository
    {
        public static List<User> GetActiveUsers()
        {
            var list = new List<User>();
            var dt = Db.Query(@"
                SELECT Id, Name, Password, IsAdmin, IsRemoved, IsAdded
                FROM dbo.Users
                WHERE IsRemoved = 0
                ORDER BY CASE WHEN IsAdded = 0 THEN 0 ELSE 1 END, CreatedAt");
            foreach (DataRow r in dt.Rows)
            {
                list.Add(Map(r));
            }
            return list;
        }

        public static User GetById(string id)
        {
            var dt = Db.Query("SELECT Id, Name, Password, IsAdmin, IsRemoved, IsAdded FROM dbo.Users WHERE Id = @id",
                Db.P("@id", id));
            if (dt.Rows.Count == 0) return null;
            return Map(dt.Rows[0]);
        }

        public static bool ValidateLogin(string id, string password)
        {
            var u = GetById(id);
            if (u == null || u.IsRemoved) return false;
            return string.Equals(u.Password, password, StringComparison.Ordinal);
        }

        public static void ChangePassword(string id, string newPassword)
        {
            Db.Execute("UPDATE dbo.Users SET Password = @p WHERE Id = @id",
                Db.P("@p", newPassword), Db.P("@id", id));
        }

        public static void AddUser(string name)
        {
            var id = "x" + DateTime.Now.Ticks.ToString("x");
            Db.Execute(@"
                INSERT INTO dbo.Users (Id, Name, Password, IsAdmin, IsRemoved, IsAdded)
                VALUES (@id, @name, N'110', 0, 0, 1)",
                Db.P("@id", id), Db.P("@name", name));
        }

        public static void ResetPassword(string id)
        {
            Db.Execute("UPDATE dbo.Users SET Password = N'110' WHERE Id = @id", Db.P("@id", id));
        }

        public static void RemoveUser(string id)
        {
            // اگر کاربر پیش‌فرض باشد فقط علامت حذف می‌زنیم
            Db.Execute("UPDATE dbo.Users SET IsRemoved = 1 WHERE Id = @id", Db.P("@id", id));
            // وظایف و یادداشت‌های او را پاک می‌کنیم
            Db.Execute("DELETE FROM dbo.Tasks WHERE OwnerId = @id", Db.P("@id", id));
            Db.Execute("DELETE FROM dbo.Notes WHERE OwnerId = @id", Db.P("@id", id));
        }

        private static User Map(DataRow r)
        {
            return new User
            {
                Id = r["Id"].ToString(),
                Name = r["Name"].ToString(),
                Password = r["Password"].ToString(),
                IsAdmin = Convert.ToBoolean(r["IsAdmin"]),
                IsRemoved = Convert.ToBoolean(r["IsRemoved"]),
                IsAdded = Convert.ToBoolean(r["IsAdded"])
            };
        }
    }
}
