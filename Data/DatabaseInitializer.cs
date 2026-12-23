using System;
using System.Data.SqlClient;
using System.Text;

namespace TeamPanelCRM.Data
{
    /// <summary>
    /// در اولین اجرا: دیتابیس، جدول‌ها و کاربران پیش‌فرض را می‌سازد.
    /// </summary>
    public static class DatabaseInitializer
    {
        public static string LastMessage { get; private set; }

        /// <summary>
        /// Connection string فعلی را می‌گیرد، به master وصل می‌شود،
        /// دیتابیس TeamPanelCRM و اشیاء لازم را در صورت نبود می‌سازد.
        /// </summary>
        public static bool EnsureCreated()
        {
            try
            {
                var csb = new SqlConnectionStringBuilder(Db.ConnectionString);
                string databaseName = string.IsNullOrWhiteSpace(csb.InitialCatalog)
                    ? "TeamPanelCRM"
                    : csb.InitialCatalog;

                // اتصال به master برای ساخت دیتابیس
                var masterCsb = new SqlConnectionStringBuilder(csb.ConnectionString);
                masterCsb.InitialCatalog = "master";

                using (var conn = new SqlConnection(masterCsb.ConnectionString))
                {
                    conn.Open();

                    // ساخت دیتابیس اگر نبود
                    using (var cmd = conn.CreateCommand())
                    {
                        cmd.CommandText = @"
IF DB_ID(@db) IS NULL
BEGIN
    DECLARE @sql nvarchar(500) = N'CREATE DATABASE [' + REPLACE(@db, N']', N']]') + N']';
    EXEC(@sql);
END";
                        cmd.Parameters.AddWithValue("@db", databaseName);
                        cmd.ExecuteNonQuery();
                    }
                }

                // اتصال به دیتابیس هدف و ساخت جدول‌ها
                csb.InitialCatalog = databaseName;
                using (var conn = new SqlConnection(csb.ConnectionString))
                {
                    conn.Open();
                    using (var cmd = conn.CreateCommand())
                    {
                        cmd.CommandText = GetSchemaScript();
                        cmd.CommandTimeout = 120;
                        cmd.ExecuteNonQuery();
                    }
                }

                LastMessage = "دیتابیس آماده است: " + databaseName;
                return true;
            }
            catch (Exception ex)
            {
                LastMessage = "خطا در ساخت دیتابیس: " + ex.Message;
                return false;
            }
        }

        private static string GetSchemaScript()
        {
            var sb = new StringBuilder();

            // Users
            sb.Append(@"
IF OBJECT_ID(N'dbo.Users', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.Users (
        Id          NVARCHAR(20)  NOT NULL PRIMARY KEY,
        Name        NVARCHAR(100) NOT NULL,
        Password    NVARCHAR(100) NOT NULL DEFAULT N'110',
        IsAdmin     BIT           NOT NULL DEFAULT 0,
        IsRemoved   BIT           NOT NULL DEFAULT 0,
        IsAdded     BIT           NOT NULL DEFAULT 0,
        CreatedAt   DATETIME2     NOT NULL DEFAULT SYSUTCDATETIME()
    );
END
");

            // Tasks
            sb.Append(@"
IF OBJECT_ID(N'dbo.Tasks', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.Tasks (
        Id          NVARCHAR(40)  NOT NULL PRIMARY KEY,
        OwnerId     NVARCHAR(20)  NOT NULL,
        Title       NVARCHAR(300) NOT NULL,
        CountValue  INT           NOT NULL DEFAULT 0,
        DayDate     DATE          NOT NULL,
        CreatedAt   DATETIME2     NOT NULL DEFAULT SYSUTCDATETIME()
    );
END
");

            // History
            sb.Append(@"
IF OBJECT_ID(N'dbo.History', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.History (
        Id          NVARCHAR(60)  NOT NULL PRIMARY KEY,
        OwnerId     NVARCHAR(20)  NOT NULL,
        DayDate     DATE          NOT NULL,
        Total       INT           NOT NULL DEFAULT 0,
        ItemsJson   NVARCHAR(MAX) NULL
    );
END
");

            // Notes
            sb.Append(@"
IF OBJECT_ID(N'dbo.Notes', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.Notes (
        Id          NVARCHAR(40)  NOT NULL PRIMARY KEY,
        OwnerId     NVARCHAR(20)  NOT NULL,
        Name        NVARCHAR(150) NULL,
        Phone       NVARCHAR(50)  NULL,
        PackageNo   NVARCHAR(50)  NULL,
        NoteText    NVARCHAR(MAX) NULL,
        NoteDate    DATE          NOT NULL,
        IsDone      BIT           NOT NULL DEFAULT 0,
        CreatedAt   DATETIME2     NOT NULL DEFAULT SYSUTCDATETIME()
    );
END
");

            // Leads
            sb.Append(@"
IF OBJECT_ID(N'dbo.Leads', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.Leads (
        Id            NVARCHAR(40)  NOT NULL PRIMARY KEY,
        Name          NVARCHAR(150) NOT NULL,
        Company       NVARCHAR(150) NULL,
        Phone         NVARCHAR(50)  NULL,
        Email         NVARCHAR(150) NULL,
        Source        NVARCHAR(50)  NULL,
        Stage         NVARCHAR(30)  NOT NULL DEFAULT N'new',
        ValueAmount   DECIMAL(18,2) NOT NULL DEFAULT 0,
        FollowupDate  DATE          NULL,
        AssignedTo    NVARCHAR(20)  NULL,
        CreatedBy     NVARCHAR(20)  NOT NULL,
        Notes         NVARCHAR(MAX) NULL,
        CreatedAt     DATETIME2     NOT NULL DEFAULT SYSUTCDATETIME(),
        UpdatedAt     DATETIME2     NULL,
        UpdatedBy     NVARCHAR(20)  NULL
    );
END
");

            // Seed users (فقط اگر هیچ کاربری نبود)
            sb.Append(@"

IF OBJECT_ID(N'dbo.MonthlyGoals', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.MonthlyGoals (
        Id                   NVARCHAR(40)  NOT NULL PRIMARY KEY,
        UserId               NVARCHAR(20)  NOT NULL,
        ShamsiYear           INT           NOT NULL,
        ShamsiMonth          INT           NOT NULL,
        SalesTargetAmount    DECIMAL(18,2) NOT NULL DEFAULT 0,
        SalesTargetCount     INT           NOT NULL DEFAULT 0,
        SupportTargetAmount  DECIMAL(18,2) NOT NULL DEFAULT 0,
        SupportTargetCount   INT           NOT NULL DEFAULT 0,
        CreatedAt            DATETIME2     NOT NULL DEFAULT SYSUTCDATETIME()
    );
END

IF OBJECT_ID(N'dbo.SupportEntries', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.SupportEntries (
        Id          NVARCHAR(40)  NOT NULL PRIMARY KEY,
        UserId      NVARCHAR(20)  NOT NULL,
        Amount      DECIMAL(18,2) NOT NULL DEFAULT 0,
        Title       NVARCHAR(300) NULL,
        EntryDate   DATE          NOT NULL,
        CreatedAt   DATETIME2     NOT NULL DEFAULT SYSUTCDATETIME()
    );
END

IF NOT EXISTS (SELECT 1 FROM dbo.Users)
BEGIN
    INSERT INTO dbo.Users (Id, Name, Password, IsAdmin, IsRemoved, IsAdded) VALUES
    (N'u1', N'تقی‌زاده', N'110', 1, 0, 0),
    (N'u2', N'استاد',    N'110', 0, 0, 0),
    (N'u3', N'محمدی',    N'110', 0, 0, 0),
    (N'u4', N'حق‌پرست',  N'110', 0, 0, 0);
END
");

            return sb.ToString();
        }
    }
}
