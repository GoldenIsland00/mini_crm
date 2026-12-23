-- =============================================
-- TeamPanel CRM - SQL Server Database Script
-- Run this on the SERVER machine in SSMS
-- =============================================

IF DB_ID(N'TeamPanelCRM') IS NULL
    CREATE DATABASE TeamPanelCRM;
GO

USE TeamPanelCRM;
GO

-- ---------- Users ----------
IF OBJECT_ID(N'dbo.Users', N'U') IS NOT NULL DROP TABLE dbo.Users;
CREATE TABLE dbo.Users (
    Id          NVARCHAR(20)  NOT NULL PRIMARY KEY,
    Name        NVARCHAR(100) NOT NULL,
    Password    NVARCHAR(100) NOT NULL DEFAULT N'110',
    IsAdmin     BIT           NOT NULL DEFAULT 0,
    IsRemoved   BIT           NOT NULL DEFAULT 0,
    IsAdded     BIT           NOT NULL DEFAULT 0,
    CreatedAt   DATETIME2     NOT NULL DEFAULT SYSUTCDATETIME()
);

-- ---------- Tasks ----------
IF OBJECT_ID(N'dbo.Tasks', N'U') IS NOT NULL DROP TABLE dbo.Tasks;
CREATE TABLE dbo.Tasks (
    Id          NVARCHAR(40)  NOT NULL PRIMARY KEY,
    OwnerId     NVARCHAR(20)  NOT NULL,
    Title       NVARCHAR(300) NOT NULL,
    CountValue  INT           NOT NULL DEFAULT 0,
    DayDate     DATE          NOT NULL,
    CreatedAt   DATETIME2     NOT NULL DEFAULT SYSUTCDATETIME(),
    CONSTRAINT FK_Tasks_Users FOREIGN KEY (OwnerId) REFERENCES dbo.Users(Id)
);

CREATE INDEX IX_Tasks_Owner_Day ON dbo.Tasks(OwnerId, DayDate);

-- ---------- History ----------
IF OBJECT_ID(N'dbo.History', N'U') IS NOT NULL DROP TABLE dbo.History;
CREATE TABLE dbo.History (
    Id          NVARCHAR(60)  NOT NULL PRIMARY KEY,   -- OwnerId_yyyy-MM-dd
    OwnerId     NVARCHAR(20)  NOT NULL,
    DayDate     DATE          NOT NULL,
    Total       INT           NOT NULL DEFAULT 0,
    ItemsJson   NVARCHAR(MAX) NULL,
    CONSTRAINT FK_History_Users FOREIGN KEY (OwnerId) REFERENCES dbo.Users(Id)
);

-- ---------- Notes ----------
IF OBJECT_ID(N'dbo.Notes', N'U') IS NOT NULL DROP TABLE dbo.Notes;
CREATE TABLE dbo.Notes (
    Id          NVARCHAR(40)  NOT NULL PRIMARY KEY,
    OwnerId     NVARCHAR(20)  NOT NULL,
    Name        NVARCHAR(150) NULL,
    Phone       NVARCHAR(50)  NULL,
    PackageNo   NVARCHAR(50)  NULL,
    NoteText    NVARCHAR(MAX) NULL,
    NoteDate    DATE          NOT NULL,
    IsDone      BIT           NOT NULL DEFAULT 0,
    CreatedAt   DATETIME2     NOT NULL DEFAULT SYSUTCDATETIME(),
    CONSTRAINT FK_Notes_Users FOREIGN KEY (OwnerId) REFERENCES dbo.Users(Id)
);

CREATE INDEX IX_Notes_Owner_Date ON dbo.Notes(OwnerId, NoteDate);

-- ---------- Leads (Sales CRM) ----------
IF OBJECT_ID(N'dbo.Leads', N'U') IS NOT NULL DROP TABLE dbo.Leads;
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
    UpdatedBy     NVARCHAR(20)  NULL,
    CONSTRAINT FK_Leads_Assigned FOREIGN KEY (AssignedTo) REFERENCES dbo.Users(Id),
    CONSTRAINT FK_Leads_Created  FOREIGN KEY (CreatedBy)  REFERENCES dbo.Users(Id)
);

CREATE INDEX IX_Leads_Stage ON dbo.Leads(Stage);

-- ---------- Seed default users (رمز اولیه همه: 110) ----------
INSERT INTO dbo.Users (Id, Name, Password, IsAdmin, IsAdded) VALUES
(N'u1', N'تقی‌زاده', N'110', 1, 0),
(N'u2', N'استاد',    N'110', 0, 0),
(N'u3', N'محمدی',    N'110', 0, 0),
(N'u4', N'حق‌پرست',  N'110', 0, 0);
GO

PRINT N'Database TeamPanelCRM created successfully.';
GO
