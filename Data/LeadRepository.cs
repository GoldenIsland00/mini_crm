using System;
using System.Collections.Generic;
using System.Data;
using TeamPanelCRM.Models;

namespace TeamPanelCRM.Data
{
    public static class LeadRepository
    {
        public static List<Lead> GetAll()
        {
            var list = new List<Lead>();
            var dt = Db.Query(@"
                SELECT Id, Name, Company, Phone, Email, Source, Stage, ValueAmount,
                       FollowupDate, AssignedTo, CreatedBy, Notes, CreatedAt, UpdatedAt, UpdatedBy
                FROM dbo.Leads
                ORDER BY CreatedAt DESC");
            foreach (DataRow r in dt.Rows)
                list.Add(Map(r));
            return list;
        }

        public static void Add(Lead l)
        {
            l.Id = Db.NewId();
            l.CreatedAt = DateTime.UtcNow;
            Db.Execute(@"
                INSERT INTO dbo.Leads
                (Id, Name, Company, Phone, Email, Source, Stage, ValueAmount,
                 FollowupDate, AssignedTo, CreatedBy, Notes, CreatedAt)
                VALUES
                (@id, @name, @co, @ph, @em, @src, @st, @val,
                 @fu, @asg, @cb, @notes, @ca)",
                Db.P("@id", l.Id),
                Db.P("@name", l.Name),
                Db.P("@co", l.Company),
                Db.P("@ph", l.Phone),
                Db.P("@em", l.Email),
                Db.P("@src", l.Source),
                Db.P("@st", l.Stage ?? "new"),
                Db.P("@val", l.ValueAmount),
                Db.P("@fu", l.FollowupDate.HasValue ? (object)l.FollowupDate.Value.Date : DBNull.Value),
                Db.P("@asg", l.AssignedTo),
                Db.P("@cb", l.CreatedBy),
                Db.P("@notes", l.Notes),
                Db.P("@ca", l.CreatedAt));
        }

        public static void Update(Lead l)
        {
            l.UpdatedAt = DateTime.UtcNow;
            Db.Execute(@"
                UPDATE dbo.Leads SET
                    Name = @name, Company = @co, Phone = @ph, Email = @em,
                    Source = @src, Stage = @st, ValueAmount = @val,
                    FollowupDate = @fu, AssignedTo = @asg, Notes = @notes,
                    UpdatedAt = @ua, UpdatedBy = @ub
                WHERE Id = @id",
                Db.P("@name", l.Name),
                Db.P("@co", l.Company),
                Db.P("@ph", l.Phone),
                Db.P("@em", l.Email),
                Db.P("@src", l.Source),
                Db.P("@st", l.Stage),
                Db.P("@val", l.ValueAmount),
                Db.P("@fu", l.FollowupDate.HasValue ? (object)l.FollowupDate.Value.Date : DBNull.Value),
                Db.P("@asg", l.AssignedTo),
                Db.P("@notes", l.Notes),
                Db.P("@ua", l.UpdatedAt),
                Db.P("@ub", l.UpdatedBy),
                Db.P("@id", l.Id));
        }

        public static void UpdateStage(string id, string stage, string updatedBy)
        {
            Db.Execute(@"
                UPDATE dbo.Leads SET Stage = @st, UpdatedAt = @ua, UpdatedBy = @ub
                WHERE Id = @id",
                Db.P("@st", stage),
                Db.P("@ua", DateTime.UtcNow),
                Db.P("@ub", updatedBy),
                Db.P("@id", id));
        }

        public static void Delete(string id)
        {
            Db.Execute("DELETE FROM dbo.Leads WHERE Id = @id", Db.P("@id", id));
        }

        private static Lead Map(DataRow r)
        {
            return new Lead
            {
                Id = r["Id"].ToString(),
                Name = r["Name"].ToString(),
                Company = r["Company"] == DBNull.Value ? null : r["Company"].ToString(),
                Phone = r["Phone"] == DBNull.Value ? null : r["Phone"].ToString(),
                Email = r["Email"] == DBNull.Value ? null : r["Email"].ToString(),
                Source = r["Source"] == DBNull.Value ? null : r["Source"].ToString(),
                Stage = r["Stage"].ToString(),
                ValueAmount = Convert.ToDecimal(r["ValueAmount"]),
                FollowupDate = r["FollowupDate"] == DBNull.Value ? (DateTime?)null : Convert.ToDateTime(r["FollowupDate"]),
                AssignedTo = r["AssignedTo"] == DBNull.Value ? null : r["AssignedTo"].ToString(),
                CreatedBy = r["CreatedBy"].ToString(),
                Notes = r["Notes"] == DBNull.Value ? null : r["Notes"].ToString(),
                CreatedAt = Convert.ToDateTime(r["CreatedAt"]),
                UpdatedAt = r["UpdatedAt"] == DBNull.Value ? (DateTime?)null : Convert.ToDateTime(r["UpdatedAt"]),
                UpdatedBy = r["UpdatedBy"] == DBNull.Value ? null : r["UpdatedBy"].ToString()
            };
        }
    }
}
