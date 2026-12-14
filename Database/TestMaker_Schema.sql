/* =====================================================================
   Test Maker - database schema (Microsoft SQL Server)

   The app runs this script automatically from Settings -> "Create / update
   database". You can also run it yourself in SSMS against TestMakerDB.
   The script is idempotent: running it again never deletes data.
   ===================================================================== */

/* ---------- Admin users (password stored as PBKDF2 hash, never plain) ---------- */
IF OBJECT_ID('dbo.Users', 'U') IS NULL
CREATE TABLE dbo.Users (
    UserId        INT IDENTITY(1,1) PRIMARY KEY,
    Username      NVARCHAR(50)  NOT NULL UNIQUE,
    PasswordHash  NVARCHAR(200) NOT NULL,
    FullName      NVARCHAR(100) NULL,
    CreatedAt     DATETIME2(0)  NOT NULL DEFAULT SYSDATETIME()
);
GO

/* ---------- Students (imported from CSV / Excel) ---------- */
IF OBJECT_ID('dbo.Students', 'U') IS NULL
CREATE TABLE dbo.Students (
    StudentId       INT IDENTITY(1,1) PRIMARY KEY,
    RollNo          NVARCHAR(30)  NOT NULL UNIQUE,
    FullName        NVARCHAR(100) NOT NULL,
    Email           NVARCHAR(150) NULL,
    Phone           NVARCHAR(20)  NULL,
    Branch          NVARCHAR(50)  NOT NULL DEFAULT '',
    CGPA            DECIMAL(4,2)  NULL CHECK (CGPA BETWEEN 0 AND 10),
    ActiveBacklogs  INT           NOT NULL DEFAULT 0 CHECK (ActiveBacklogs >= 0),
    TenthPercent    DECIMAL(5,2)  NULL CHECK (TenthPercent BETWEEN 0 AND 100),
    TwelfthPercent  DECIMAL(5,2)  NULL CHECK (TwelfthPercent BETWEEN 0 AND 100),
    PassingYear     INT           NULL,
    ImportedAt      DATETIME2(0)  NOT NULL DEFAULT SYSDATETIME()
);
GO

/* ---------- Placement drives and their eligibility criteria ----------
   A NULL criterion means "not applied". AllowedBranches is a comma list,
   e.g. 'CSE,IT,CSE-AIML'. */
IF OBJECT_ID('dbo.Drives', 'U') IS NULL
CREATE TABLE dbo.Drives (
    DriveId            INT IDENTITY(1,1) PRIMARY KEY,
    CompanyName        NVARCHAR(100) NOT NULL,
    JobRole            NVARCHAR(100) NULL,
    DriveDate          DATE          NULL,
    JobDescription     NVARCHAR(MAX) NULL,
    TechStack          NVARCHAR(500) NULL,
    MinCGPA            DECIMAL(4,2)  NULL,
    AllowedBranches    NVARCHAR(300) NULL,
    MaxActiveBacklogs  INT           NULL,
    MinTenthPercent    DECIMAL(5,2)  NULL,
    MinTwelfthPercent  DECIMAL(5,2)  NULL,
    PassingYear        INT           NULL,
    CreatedAt          DATETIME2(0)  NOT NULL DEFAULT SYSDATETIME()
);
GO

/* ---------- Shortlist: which students are eligible for which drive ---------- */
IF OBJECT_ID('dbo.Shortlist', 'U') IS NULL
CREATE TABLE dbo.Shortlist (
    DriveId    INT NOT NULL REFERENCES dbo.Drives(DriveId)     ON DELETE CASCADE,
    StudentId  INT NOT NULL REFERENCES dbo.Students(StudentId) ON DELETE CASCADE,
    AddedAt    DATETIME2(0) NOT NULL DEFAULT SYSDATETIME(),
    PRIMARY KEY (DriveId, StudentId)
);
GO

/* ---------- Labs and their PCs ---------- */
IF OBJECT_ID('dbo.Labs', 'U') IS NULL
CREATE TABLE dbo.Labs (
    LabId     INT IDENTITY(1,1) PRIMARY KEY,
    LabName   NVARCHAR(50)  NOT NULL UNIQUE,
    Building  NVARCHAR(100) NULL,
    IsActive  BIT           NOT NULL DEFAULT 1
);
GO

IF OBJECT_ID('dbo.PCs', 'U') IS NULL
CREATE TABLE dbo.PCs (
    PcId                INT IDENTITY(1,1) PRIMARY KEY,
    LabId               INT NOT NULL REFERENCES dbo.Labs(LabId) ON DELETE CASCADE,
    PcLabel             NVARCHAR(30)  NOT NULL,
    IsUnderMaintenance  BIT           NOT NULL DEFAULT 0,
    Notes               NVARCHAR(200) NULL,
    CONSTRAINT UQ_PCs_Lab_Label UNIQUE (LabId, PcLabel)
);
GO

/* ---------- Time slots of a drive ---------- */
IF OBJECT_ID('dbo.TimeSlots', 'U') IS NULL
CREATE TABLE dbo.TimeSlots (
    SlotId     INT IDENTITY(1,1) PRIMARY KEY,
    DriveId    INT     NOT NULL REFERENCES dbo.Drives(DriveId) ON DELETE CASCADE,
    SlotDate   DATE    NOT NULL,
    StartTime  TIME(0) NOT NULL,
    EndTime    TIME(0) NOT NULL,
    CONSTRAINT CK_TimeSlots_Order CHECK (EndTime > StartTime)
);
GO

/* ---------- Seat allocations ----------
   UQ_Alloc_Student : a student gets exactly one seat per drive.
   UQ_Alloc_Seat    : a PC holds exactly one student per time slot.
   Clashes across different drives (same PC, overlapping times) are
   prevented by the allocation engine before rows are written. */
IF OBJECT_ID('dbo.Allocations', 'U') IS NULL
CREATE TABLE dbo.Allocations (
    AllocationId  INT IDENTITY(1,1) PRIMARY KEY,
    DriveId       INT NOT NULL REFERENCES dbo.Drives(DriveId),
    StudentId     INT NOT NULL REFERENCES dbo.Students(StudentId) ON DELETE CASCADE,
    SlotId        INT NOT NULL REFERENCES dbo.TimeSlots(SlotId)   ON DELETE CASCADE,
    PcId          INT NOT NULL REFERENCES dbo.PCs(PcId),
    AllocatedAt   DATETIME2(0) NOT NULL DEFAULT SYSDATETIME(),
    CONSTRAINT UQ_Alloc_Student UNIQUE (DriveId, StudentId),
    CONSTRAINT UQ_Alloc_Seat    UNIQUE (SlotId, PcId)
);
GO

/* ---------- AI-generated (and admin-edited) mock test questions ---------- */
IF OBJECT_ID('dbo.QuestionBank', 'U') IS NULL
CREATE TABLE dbo.QuestionBank (
    QuestionId     INT IDENTITY(1,1) PRIMARY KEY,
    DriveId        INT NULL REFERENCES dbo.Drives(DriveId) ON DELETE SET NULL,
    CompanyName    NVARCHAR(100) NOT NULL,
    Topic          NVARCHAR(100) NULL,
    Difficulty     NVARCHAR(20)  NULL,
    QuestionText   NVARCHAR(MAX) NOT NULL,
    OptionA        NVARCHAR(500) NOT NULL,
    OptionB        NVARCHAR(500) NOT NULL,
    OptionC        NVARCHAR(500) NOT NULL,
    OptionD        NVARCHAR(500) NOT NULL,
    CorrectOption  CHAR(1)       NOT NULL CHECK (CorrectOption IN ('A','B','C','D')),
    Explanation    NVARCHAR(MAX) NULL,
    CreatedAt      DATETIME2(0)  NOT NULL DEFAULT SYSDATETIME()
);
GO

/* ---------- Saved email template per drive ---------- */
IF OBJECT_ID('dbo.EmailTemplates', 'U') IS NULL
CREATE TABLE dbo.EmailTemplates (
    DriveId    INT NOT NULL PRIMARY KEY REFERENCES dbo.Drives(DriveId) ON DELETE CASCADE,
    Subject    NVARCHAR(200) NOT NULL,
    Body       NVARCHAR(MAX) NOT NULL,
    UpdatedAt  DATETIME2(0)  NOT NULL DEFAULT SYSDATETIME()
);
GO

/* ---------- Convenience view: one row per allocated seat ---------- */
CREATE OR ALTER VIEW dbo.vw_AllocationDetails AS
SELECT  a.DriveId,
        d.CompanyName,
        d.JobRole,
        s.StudentId,
        s.RollNo,
        s.FullName   AS StudentName,
        s.Email,
        s.Branch,
        l.LabName,
        p.PcLabel,
        t.SlotDate,
        t.StartTime,
        t.EndTime
FROM dbo.Allocations a
JOIN dbo.Drives    d ON d.DriveId   = a.DriveId
JOIN dbo.Students  s ON s.StudentId = a.StudentId
JOIN dbo.TimeSlots t ON t.SlotId    = a.SlotId
JOIN dbo.PCs       p ON p.PcId      = a.PcId
JOIN dbo.Labs      l ON l.LabId     = p.LabId;
GO

/* ---------- Read-only identity for AI-generated queries ----------
   "Ask the database" runs every AI-written query as this user. It can
   only SELECT from the tables below and cannot see dbo.Users at all, so
   even a query that slipped past the app's SELECT-only check could not
   change data or read password hashes. It has no login: the app switches
   to it with EXECUTE AS USER on a dedicated connection. */
IF NOT EXISTS (SELECT 1 FROM sys.database_principals WHERE name = 'tm_ai_reader')
    CREATE USER tm_ai_reader WITHOUT LOGIN;
GO

GRANT SELECT ON dbo.Students             TO tm_ai_reader;
GRANT SELECT ON dbo.Drives               TO tm_ai_reader;
GRANT SELECT ON dbo.Shortlist            TO tm_ai_reader;
GRANT SELECT ON dbo.Labs                 TO tm_ai_reader;
GRANT SELECT ON dbo.PCs                  TO tm_ai_reader;
GRANT SELECT ON dbo.TimeSlots            TO tm_ai_reader;
GRANT SELECT ON dbo.Allocations          TO tm_ai_reader;
GRANT SELECT ON dbo.QuestionBank         TO tm_ai_reader;
GRANT SELECT ON dbo.vw_AllocationDetails TO tm_ai_reader;
DENY  SELECT ON dbo.Users                TO tm_ai_reader;
DENY  SELECT ON dbo.EmailTemplates       TO tm_ai_reader;
GO
