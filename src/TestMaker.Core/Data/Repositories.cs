using System.Data;
using Microsoft.Data.SqlClient;
using TestMaker.Core.Models;
using TestMaker.Core.Services;

namespace TestMaker.Core.Data;

// Data access layer: one small repository per table group, plain ADO.NET with parameters.

public static class UserRepository
{
    public static bool AnyUsers() => Db.Scalar<int>("SELECT COUNT(*) FROM dbo.Users") > 0;

    public static void Create(string username, string password, string? fullName)
    {
        Db.Execute("INSERT INTO dbo.Users (Username, PasswordHash, FullName) VALUES (@u, @h, @n)",
            ("@u", username.Trim()), ("@h", PasswordHasher.Hash(password)), ("@n", fullName));
    }

    /// <summary>Returns the user's display name if the credentials are correct, otherwise null.</summary>
    public static string? Authenticate(string username, string password)
    {
        using var conn = Db.Open();
        using var cmd = Db.Command(conn, "SELECT PasswordHash, ISNULL(FullName, Username) AS DisplayName FROM dbo.Users WHERE Username = @u")
            .With("@u", username.Trim());
        using var r = cmd.ExecuteReader();
        if (!r.Read())
        {
            PasswordHasher.Hash(password);   // same work for unknown users, so timing doesn't reveal valid usernames
            return null;
        }
        return PasswordHasher.Verify(password, r.Str("PasswordHash")) ? r.Str("DisplayName") : null;
    }

    public static bool ChangePassword(string username, string oldPassword, string newPassword)
    {
        if (Authenticate(username, oldPassword) == null) return false;
        Db.Execute("UPDATE dbo.Users SET PasswordHash = @h WHERE Username = @u",
            ("@h", PasswordHasher.Hash(newPassword)), ("@u", username.Trim()));
        return true;
    }
}

public static class StudentRepository
{
    private const string Columns =
        "StudentId, RollNo, FullName, Email, Phone, Branch, CGPA, ActiveBacklogs, TenthPercent, TwelfthPercent, PassingYear";

    internal static Student Map(IDataRecord r) => new()
    {
        StudentId = r.Int("StudentId"),
        RollNo = r.Str("RollNo"),
        FullName = r.Str("FullName"),
        Email = r.StrOrNull("Email"),
        Phone = r.StrOrNull("Phone"),
        Branch = r.Str("Branch"),
        Cgpa = r.DecOrNull("CGPA"),
        ActiveBacklogs = r.Int("ActiveBacklogs"),
        TenthPercent = r.DecOrNull("TenthPercent"),
        TwelfthPercent = r.DecOrNull("TwelfthPercent"),
        PassingYear = r.IntOrNull("PassingYear"),
    };

    public static List<Student> GetAll(string? search = null)
    {
        using var conn = Db.Open();
        string sql = $"SELECT {Columns} FROM dbo.Students";
        if (!string.IsNullOrWhiteSpace(search))
            sql += " WHERE RollNo LIKE @q OR FullName LIKE @q OR Email LIKE @q OR Branch LIKE @q";
        sql += " ORDER BY RollNo";
        using var cmd = Db.Command(conn, sql).With("@q", $"%{search?.Trim()}%");
        using var r = cmd.ExecuteReader();
        var list = new List<Student>();
        while (r.Read()) list.Add(Map(r));
        return list;
    }

    public static List<string> GetBranches() =>
        Db.Query("SELECT DISTINCT Branch FROM dbo.Students WHERE Branch <> '' ORDER BY Branch")
          .Rows.Cast<DataRow>().Select(row => (string)row[0]).ToList();

    public static void Save(Student s)
    {
        const string update = @"UPDATE dbo.Students SET RollNo=@roll, FullName=@name, Email=@email, Phone=@phone, Branch=@branch,
                                CGPA=@cgpa, ActiveBacklogs=@bl, TenthPercent=@p10, TwelfthPercent=@p12, PassingYear=@year
                                WHERE StudentId=@id";
        const string insert = @"INSERT INTO dbo.Students (RollNo, FullName, Email, Phone, Branch, CGPA, ActiveBacklogs, TenthPercent, TwelfthPercent, PassingYear)
                                VALUES (@roll, @name, @email, @phone, @branch, @cgpa, @bl, @p10, @p12, @year)";
        using var conn = Db.Open();
        using var cmd = Db.Command(conn, s.StudentId > 0 ? update : insert);
        AddStudentParams(cmd, s).With("@id", s.StudentId);
        cmd.ExecuteNonQuery();
    }

    private static SqlCommand AddStudentParams(SqlCommand cmd, Student s) => cmd
        .With("@roll", s.RollNo).With("@name", s.FullName).With("@email", s.Email).With("@phone", s.Phone)
        .With("@branch", s.Branch).With("@cgpa", s.Cgpa).With("@bl", s.ActiveBacklogs)
        .With("@p10", s.TenthPercent).With("@p12", s.TwelfthPercent).With("@year", s.PassingYear);

    /// <summary>Inserts new students and updates existing ones (matched by roll number) in one transaction.</summary>
    public static (int Inserted, int Updated) Upsert(IEnumerable<Student> students)
    {
        int inserted = 0, updated = 0;
        using var conn = Db.Open();
        using var tx = conn.BeginTransaction();
        try
        {
            foreach (var s in students)
            {
                using var up = Db.Command(conn,
                    @"UPDATE dbo.Students SET FullName=@name, Email=@email, Phone=@phone, Branch=@branch, CGPA=@cgpa,
                      ActiveBacklogs=@bl, TenthPercent=@p10, TwelfthPercent=@p12, PassingYear=@year, ImportedAt=SYSDATETIME()
                      WHERE RollNo=@roll", tx);
                AddStudentParams(up, s);
                if (up.ExecuteNonQuery() > 0) { updated++; continue; }

                using var ins = Db.Command(conn,
                    @"INSERT INTO dbo.Students (RollNo, FullName, Email, Phone, Branch, CGPA, ActiveBacklogs, TenthPercent, TwelfthPercent, PassingYear)
                      VALUES (@roll, @name, @email, @phone, @branch, @cgpa, @bl, @p10, @p12, @year)", tx);
                AddStudentParams(ins, s);
                ins.ExecuteNonQuery();
                inserted++;
            }
            tx.Commit();
        }
        catch
        {
            tx.Rollback();
            throw;
        }
        return (inserted, updated);
    }

    public static int Delete(IEnumerable<int> studentIds)
    {
        int n = 0;
        using var conn = Db.Open();
        using var tx = conn.BeginTransaction();
        foreach (int id in studentIds)
        {
            using var cmd = Db.Command(conn, "DELETE FROM dbo.Students WHERE StudentId = @id", tx).With("@id", id);
            n += cmd.ExecuteNonQuery();   // shortlist + allocation rows are removed by ON DELETE CASCADE
        }
        tx.Commit();
        return n;
    }
}

public static class DriveRepository
{
    private static Drive Map(IDataRecord r) => new()
    {
        DriveId = r.Int("DriveId"),
        CompanyName = r.Str("CompanyName"),
        JobRole = r.StrOrNull("JobRole"),
        DriveDate = r.DateOrNull("DriveDate"),
        JobDescription = r.StrOrNull("JobDescription"),
        TechStack = r.StrOrNull("TechStack"),
        MinCgpa = r.DecOrNull("MinCGPA"),
        AllowedBranches = r.StrOrNull("AllowedBranches"),
        MaxActiveBacklogs = r.IntOrNull("MaxActiveBacklogs"),
        MinTenthPercent = r.DecOrNull("MinTenthPercent"),
        MinTwelfthPercent = r.DecOrNull("MinTwelfthPercent"),
        PassingYear = r.IntOrNull("PassingYear"),
    };

    public static List<Drive> GetAll()
    {
        using var conn = Db.Open();
        using var cmd = Db.Command(conn, "SELECT * FROM dbo.Drives ORDER BY ISNULL(DriveDate, '9999-12-31') DESC, DriveId DESC");
        using var r = cmd.ExecuteReader();
        var list = new List<Drive>();
        while (r.Read()) list.Add(Map(r));
        return list;
    }

    public static Drive? Get(int driveId)
    {
        using var conn = Db.Open();
        using var cmd = Db.Command(conn, "SELECT * FROM dbo.Drives WHERE DriveId = @id").With("@id", driveId);
        using var r = cmd.ExecuteReader();
        return r.Read() ? Map(r) : null;
    }

    public static int Save(Drive d)
    {
        string sql = d.DriveId > 0
            ? @"UPDATE dbo.Drives SET CompanyName=@c, JobRole=@role, DriveDate=@date, JobDescription=@jd, TechStack=@tech,
                MinCGPA=@cgpa, AllowedBranches=@br, MaxActiveBacklogs=@bl, MinTenthPercent=@p10, MinTwelfthPercent=@p12, PassingYear=@year
                WHERE DriveId=@id; SELECT @id;"
            : @"INSERT INTO dbo.Drives (CompanyName, JobRole, DriveDate, JobDescription, TechStack, MinCGPA, AllowedBranches,
                MaxActiveBacklogs, MinTenthPercent, MinTwelfthPercent, PassingYear)
                VALUES (@c, @role, @date, @jd, @tech, @cgpa, @br, @bl, @p10, @p12, @year); SELECT CAST(SCOPE_IDENTITY() AS int);";
        using var conn = Db.Open();
        using var cmd = Db.Command(conn, sql)
            .With("@c", d.CompanyName.Trim()).With("@role", d.JobRole).With("@date", d.DriveDate?.Date)
            .With("@jd", d.JobDescription).With("@tech", d.TechStack).With("@cgpa", d.MinCgpa)
            .With("@br", d.AllowedBranchList.Count > 0 ? string.Join(",", d.AllowedBranchList) : null)
            .With("@bl", d.MaxActiveBacklogs).With("@p10", d.MinTenthPercent).With("@p12", d.MinTwelfthPercent)
            .With("@year", d.PassingYear).With("@id", d.DriveId);
        d.DriveId = Convert.ToInt32(cmd.ExecuteScalar());
        return d.DriveId;
    }

    public static void Delete(int driveId)
    {
        using var conn = Db.Open();
        using var tx = conn.BeginTransaction();
        // Allocations reference the drive without cascade, so remove them first
        foreach (var sql in new[]
                 {
                     "DELETE FROM dbo.Allocations WHERE DriveId = @id",
                     "DELETE FROM dbo.Drives WHERE DriveId = @id"
                 })
        {
            using var cmd = Db.Command(conn, sql, tx).With("@id", driveId);
            cmd.ExecuteNonQuery();
        }
        tx.Commit();
    }

    // ---------- Shortlist ----------

    /// <summary>Replaces the drive's shortlist with the given students. Existing seat allocations are cleared.</summary>
    public static void SaveShortlist(int driveId, IEnumerable<int> studentIds)
    {
        using var conn = Db.Open();
        using var tx = conn.BeginTransaction();
        using (var del = Db.Command(conn, "DELETE FROM dbo.Allocations WHERE DriveId=@d; DELETE FROM dbo.Shortlist WHERE DriveId=@d;", tx).With("@d", driveId))
            del.ExecuteNonQuery();

        foreach (int id in studentIds.Distinct())
        {
            using var ins = Db.Command(conn, "INSERT INTO dbo.Shortlist (DriveId, StudentId) VALUES (@d, @s)", tx)
                .With("@d", driveId).With("@s", id);
            ins.ExecuteNonQuery();
        }
        tx.Commit();
    }

    public static void RemoveFromShortlist(int driveId, IEnumerable<int> studentIds)
    {
        using var conn = Db.Open();
        using var tx = conn.BeginTransaction();
        foreach (int id in studentIds)
        {
            using var cmd = Db.Command(conn,
                "DELETE FROM dbo.Allocations WHERE DriveId=@d AND StudentId=@s; DELETE FROM dbo.Shortlist WHERE DriveId=@d AND StudentId=@s;", tx)
                .With("@d", driveId).With("@s", id);
            cmd.ExecuteNonQuery();
        }
        tx.Commit();
    }

    public static List<Student> GetShortlist(int driveId)
    {
        using var conn = Db.Open();
        using var cmd = Db.Command(conn,
            @"SELECT s.StudentId, s.RollNo, s.FullName, s.Email, s.Phone, s.Branch, s.CGPA, s.ActiveBacklogs,
                     s.TenthPercent, s.TwelfthPercent, s.PassingYear
              FROM dbo.Shortlist sl JOIN dbo.Students s ON s.StudentId = sl.StudentId
              WHERE sl.DriveId = @d ORDER BY s.RollNo").With("@d", driveId);
        using var r = cmd.ExecuteReader();
        var list = new List<Student>();
        while (r.Read()) list.Add(StudentRepository.Map(r));
        return list;
    }
}

public static class LabRepository
{
    public static List<Lab> GetAll(bool activeOnly = false)
    {
        using var conn = Db.Open();
        using var cmd = Db.Command(conn,
            @"SELECT l.LabId, l.LabName, l.Building, l.IsActive,
                     COUNT(p.PcId) AS TotalPcs,
                     SUM(CASE WHEN p.PcId IS NOT NULL AND p.IsUnderMaintenance = 0 THEN 1 ELSE 0 END) AS AvailablePcs
              FROM dbo.Labs l LEFT JOIN dbo.PCs p ON p.LabId = l.LabId
              WHERE (@active = 0 OR l.IsActive = 1)
              GROUP BY l.LabId, l.LabName, l.Building, l.IsActive
              ORDER BY l.LabName").With("@active", activeOnly ? 1 : 0);
        using var r = cmd.ExecuteReader();
        var list = new List<Lab>();
        while (r.Read())
            list.Add(new Lab
            {
                LabId = r.Int("LabId"), LabName = r.Str("LabName"), Building = r.StrOrNull("Building"),
                IsActive = r.Bool("IsActive"), TotalPcs = r.Int("TotalPcs"), AvailablePcs = r.Int("AvailablePcs")
            });
        return list.OrderBy(l => l.LabName, NaturalComparer.Instance).ToList();
    }

    /// <summary>Creates a lab and its PCs labelled PREFIX01..PREFIXnn. Returns the new LabId.</summary>
    public static int CreateLab(string name, string? building, int pcCount, string labelPrefix)
    {
        using var conn = Db.Open();
        using var tx = conn.BeginTransaction();
        int labId;
        using (var cmd = Db.Command(conn,
                   "INSERT INTO dbo.Labs (LabName, Building) VALUES (@n, @b); SELECT CAST(SCOPE_IDENTITY() AS int);", tx)
                   .With("@n", name.Trim()).With("@b", building))
            labId = Convert.ToInt32(cmd.ExecuteScalar());

        int digits = Math.Max(2, pcCount.ToString().Length);
        for (int i = 1; i <= pcCount; i++)
        {
            using var pc = Db.Command(conn, "INSERT INTO dbo.PCs (LabId, PcLabel) VALUES (@l, @p)", tx)
                .With("@l", labId).With("@p", labelPrefix + i.ToString().PadLeft(digits, '0'));
            pc.ExecuteNonQuery();
        }
        tx.Commit();
        return labId;
    }

    public static void UpdateLab(Lab lab) =>
        Db.Execute("UPDATE dbo.Labs SET LabName=@n, Building=@b, IsActive=@a WHERE LabId=@id",
            ("@n", lab.LabName.Trim()), ("@b", lab.Building), ("@a", lab.IsActive), ("@id", lab.LabId));

    /// <summary>Deletes a lab; seat allocations that used its PCs are removed first.</summary>
    public static void DeleteLab(int labId)
    {
        using var conn = Db.Open();
        using var tx = conn.BeginTransaction();
        using (var a = Db.Command(conn, "DELETE a FROM dbo.Allocations a JOIN dbo.PCs p ON p.PcId = a.PcId WHERE p.LabId = @l", tx).With("@l", labId))
            a.ExecuteNonQuery();
        using (var l = Db.Command(conn, "DELETE FROM dbo.Labs WHERE LabId = @l", tx).With("@l", labId))
            l.ExecuteNonQuery();   // PCs are removed by ON DELETE CASCADE
        tx.Commit();
    }

    public static int AllocationsUsingLab(int labId) =>
        Db.Scalar<int>("SELECT COUNT(*) FROM dbo.Allocations a JOIN dbo.PCs p ON p.PcId = a.PcId WHERE p.LabId = @l", ("@l", labId));

    public static List<Pc> GetPcs(IEnumerable<int> labIds)
    {
        var ids = labIds.Distinct().ToList();
        if (ids.Count == 0) return new List<Pc>();
        using var conn = Db.Open();
        // Build @l0, @l1, ... so every value is still a parameter
        var names = ids.Select((_, i) => "@l" + i).ToList();
        using var cmd = Db.Command(conn,
            $@"SELECT p.PcId, p.LabId, l.LabName, p.PcLabel, p.IsUnderMaintenance, p.Notes
               FROM dbo.PCs p JOIN dbo.Labs l ON l.LabId = p.LabId
               WHERE p.LabId IN ({string.Join(",", names)})");
        for (int i = 0; i < ids.Count; i++) cmd.With(names[i], ids[i]);
        using var r = cmd.ExecuteReader();
        var list = new List<Pc>();
        while (r.Read())
            list.Add(new Pc
            {
                PcId = r.Int("PcId"), LabId = r.Int("LabId"), LabName = r.Str("LabName"), PcLabel = r.Str("PcLabel"),
                IsUnderMaintenance = r.Bool("IsUnderMaintenance"), Notes = r.StrOrNull("Notes")
            });
        return list.OrderBy(p => p.LabName, NaturalComparer.Instance).ThenBy(p => p.PcLabel, NaturalComparer.Instance).ToList();
    }

    public static void SetMaintenance(int pcId, bool underMaintenance, string? notes) =>
        Db.Execute("UPDATE dbo.PCs SET IsUnderMaintenance=@m, Notes=@n WHERE PcId=@id",
            ("@m", underMaintenance), ("@n", notes), ("@id", pcId));

    public static void AddPc(int labId, string label) =>
        Db.Execute("INSERT INTO dbo.PCs (LabId, PcLabel) VALUES (@l, @p)", ("@l", labId), ("@p", label.Trim()));

    public static bool DeletePc(int pcId)
    {
        if (Db.Scalar<int>("SELECT COUNT(*) FROM dbo.Allocations WHERE PcId=@id", ("@id", pcId)) > 0) return false;
        Db.Execute("DELETE FROM dbo.PCs WHERE PcId=@id", ("@id", pcId));
        return true;
    }
}

public static class SlotRepository
{
    public static List<TimeSlot> GetForDrive(int driveId)
    {
        using var conn = Db.Open();
        using var cmd = Db.Command(conn,
            "SELECT SlotId, DriveId, SlotDate, StartTime, EndTime FROM dbo.TimeSlots WHERE DriveId=@d ORDER BY SlotDate, StartTime")
            .With("@d", driveId);
        using var r = cmd.ExecuteReader();
        var list = new List<TimeSlot>();
        while (r.Read())
            list.Add(new TimeSlot
            {
                SlotId = r.Int("SlotId"), DriveId = r.Int("DriveId"), SlotDate = r.DateOrNull("SlotDate")!.Value,
                StartTime = r.Time("StartTime"), EndTime = r.Time("EndTime")
            });
        return list;
    }

    /// <summary>Adds a slot. Returns an error message if it overlaps another slot of the same drive.</summary>
    public static string? Add(int driveId, DateTime date, TimeSpan start, TimeSpan end)
    {
        if (end <= start) return "End time must be after start time.";
        var candidate = new TimeSlot { SlotDate = date.Date, StartTime = start, EndTime = end };
        var clash = GetForDrive(driveId).FirstOrDefault(s => s.Overlaps(candidate));
        if (clash != null) return $"Overlaps the existing slot {clash.Display}.";

        Db.Execute("INSERT INTO dbo.TimeSlots (DriveId, SlotDate, StartTime, EndTime) VALUES (@d, @date, @s, @e)",
            ("@d", driveId), ("@date", date.Date), ("@s", start), ("@e", end));
        return null;
    }

    public static void Delete(int slotId) =>
        Db.Execute("DELETE FROM dbo.TimeSlots WHERE SlotId=@id", ("@id", slotId));   // its allocations cascade
}

public static class AllocationRepository
{
    /// <summary>Seats booked by every drive except this one - input for clash checks.</summary>
    public static List<ExistingBooking> GetOtherDrivesBookings(int driveId)
    {
        using var conn = Db.Open();
        using var cmd = Db.Command(conn,
            @"SELECT a.PcId, a.StudentId, t.SlotDate, t.StartTime, t.EndTime
              FROM dbo.Allocations a JOIN dbo.TimeSlots t ON t.SlotId = a.SlotId
              WHERE a.DriveId <> @d").With("@d", driveId);
        using var r = cmd.ExecuteReader();
        var list = new List<ExistingBooking>();
        while (r.Read())
            list.Add(new ExistingBooking
            {
                PcId = r.Int("PcId"), StudentId = r.Int("StudentId"), SlotDate = r.DateOrNull("SlotDate")!.Value,
                StartTime = r.Time("StartTime"), EndTime = r.Time("EndTime")
            });
        return list;
    }

    /// <summary>Replaces the drive's allocation with a new one, in a single transaction.</summary>
    public static void SaveForDrive(int driveId, IEnumerable<Allocation> allocations)
    {
        using var conn = Db.Open();
        using var tx = conn.BeginTransaction();
        try
        {
            using (var del = Db.Command(conn, "DELETE FROM dbo.Allocations WHERE DriveId = @d", tx).With("@d", driveId))
                del.ExecuteNonQuery();

            foreach (var a in allocations)
            {
                using var ins = Db.Command(conn,
                    "INSERT INTO dbo.Allocations (DriveId, StudentId, SlotId, PcId) VALUES (@d, @s, @slot, @pc)", tx)
                    .With("@d", driveId).With("@s", a.StudentId).With("@slot", a.SlotId).With("@pc", a.PcId);
                ins.ExecuteNonQuery();
            }
            tx.Commit();
        }
        catch
        {
            tx.Rollback();
            throw;
        }
    }

    public static void ClearForDrive(int driveId) =>
        Db.Execute("DELETE FROM dbo.Allocations WHERE DriveId = @d", ("@d", driveId));

    public static List<AllocationDetail> GetDetails(int driveId)
    {
        using var conn = Db.Open();
        using var cmd = Db.Command(conn,
            @"SELECT RollNo, StudentName, Email, Branch, LabName, PcLabel, SlotDate, StartTime, EndTime
              FROM dbo.vw_AllocationDetails WHERE DriveId = @d").With("@d", driveId);
        using var r = cmd.ExecuteReader();
        var list = new List<AllocationDetail>();
        while (r.Read())
            list.Add(new AllocationDetail
            {
                RollNo = r.Str("RollNo"), StudentName = r.Str("StudentName"), Email = r.StrOrNull("Email"),
                Branch = r.Str("Branch"), LabName = r.Str("LabName"), PcLabel = r.Str("PcLabel"),
                SlotDate = r.DateOrNull("SlotDate")!.Value, StartTime = r.Time("StartTime"), EndTime = r.Time("EndTime")
            });
        return list
            .OrderBy(a => a.SlotDate).ThenBy(a => a.StartTime)
            .ThenBy(a => a.LabName, NaturalComparer.Instance).ThenBy(a => a.PcLabel, NaturalComparer.Instance)
            .ToList();
    }
}

public static class QuestionRepository
{
    public static List<Question> GetForCompany(string companyName)
    {
        using var conn = Db.Open();
        using var cmd = Db.Command(conn,
            "SELECT * FROM dbo.QuestionBank WHERE CompanyName = @c ORDER BY QuestionId").With("@c", companyName);
        using var r = cmd.ExecuteReader();
        var list = new List<Question>();
        while (r.Read())
            list.Add(new Question
            {
                QuestionId = r.Int("QuestionId"), DriveId = r.IntOrNull("DriveId"), CompanyName = r.Str("CompanyName"),
                Topic = r.StrOrNull("Topic"), Difficulty = r.StrOrNull("Difficulty"), QuestionText = r.Str("QuestionText"),
                OptionA = r.Str("OptionA"), OptionB = r.Str("OptionB"), OptionC = r.Str("OptionC"), OptionD = r.Str("OptionD"),
                CorrectOption = r.Str("CorrectOption"), Explanation = r.StrOrNull("Explanation")
            });
        return list;
    }

    /// <summary>Inserts new questions and updates edited ones. Returns how many were saved.</summary>
    public static int SaveAll(IEnumerable<Question> questions)
    {
        int n = 0;
        using var conn = Db.Open();
        using var tx = conn.BeginTransaction();
        foreach (var q in questions)
        {
            string sql = q.QuestionId > 0
                ? @"UPDATE dbo.QuestionBank SET Topic=@t, Difficulty=@d, QuestionText=@q, OptionA=@a, OptionB=@b, OptionC=@c,
                    OptionD=@dd, CorrectOption=@ans, Explanation=@ex WHERE QuestionId=@id; SELECT @id;"
                : @"INSERT INTO dbo.QuestionBank (DriveId, CompanyName, Topic, Difficulty, QuestionText, OptionA, OptionB, OptionC, OptionD, CorrectOption, Explanation)
                    VALUES (@drive, @company, @t, @d, @q, @a, @b, @c, @dd, @ans, @ex); SELECT CAST(SCOPE_IDENTITY() AS int);";
            using var cmd = Db.Command(conn, sql, tx)
                .With("@drive", q.DriveId).With("@company", q.CompanyName).With("@t", q.Topic).With("@d", q.Difficulty)
                .With("@q", q.QuestionText).With("@a", q.OptionA).With("@b", q.OptionB).With("@c", q.OptionC)
                .With("@dd", q.OptionD).With("@ans", q.CorrectOption).With("@ex", q.Explanation).With("@id", q.QuestionId);
            q.QuestionId = Convert.ToInt32(cmd.ExecuteScalar());
            n++;
        }
        tx.Commit();
        return n;
    }

    public static void Delete(IEnumerable<int> questionIds)
    {
        using var conn = Db.Open();
        foreach (int id in questionIds)
        {
            using var cmd = Db.Command(conn, "DELETE FROM dbo.QuestionBank WHERE QuestionId=@id").With("@id", id);
            cmd.ExecuteNonQuery();
        }
    }
}

public static class EmailTemplateRepository
{
    public static EmailTemplate? Get(int driveId)
    {
        using var conn = Db.Open();
        using var cmd = Db.Command(conn, "SELECT Subject, Body FROM dbo.EmailTemplates WHERE DriveId=@d").With("@d", driveId);
        using var r = cmd.ExecuteReader();
        return r.Read() ? new EmailTemplate { Subject = r.Str("Subject"), Body = r.Str("Body") } : null;
    }

    public static void Save(int driveId, EmailTemplate t) =>
        Db.Execute(@"UPDATE dbo.EmailTemplates SET Subject=@s, Body=@b, UpdatedAt=SYSDATETIME() WHERE DriveId=@d;
                     IF @@ROWCOUNT = 0 INSERT INTO dbo.EmailTemplates (DriveId, Subject, Body) VALUES (@d, @s, @b);",
            ("@d", driveId), ("@s", t.Subject), ("@b", t.Body));
}

public static class StatsRepository
{
    public static DashboardStats Get()
    {
        using var conn = Db.Open();
        using var cmd = Db.Command(conn,
            @"SELECT
                (SELECT COUNT(*) FROM dbo.Students) AS Students,
                (SELECT COUNT(*) FROM dbo.Drives) AS Drives,
                (SELECT COUNT(*) FROM dbo.Labs WHERE IsActive = 1) AS Labs,
                (SELECT COUNT(*) FROM dbo.PCs p JOIN dbo.Labs l ON l.LabId = p.LabId WHERE l.IsActive = 1 AND p.IsUnderMaintenance = 0) AS PcsAvailable,
                (SELECT COUNT(*) FROM dbo.PCs WHERE IsUnderMaintenance = 1) AS PcsUnderMaintenance,
                (SELECT COUNT(*) FROM dbo.TimeSlots WHERE SlotDate >= CAST(GETDATE() AS date)) AS UpcomingSlots,
                (SELECT COUNT(*) FROM dbo.Allocations) AS SeatsAllocated,
                (SELECT COUNT(*) FROM dbo.QuestionBank) AS QuestionsInBank");
        using var r = cmd.ExecuteReader();
        r.Read();
        return new DashboardStats
        {
            Students = r.Int("Students"), Drives = r.Int("Drives"), Labs = r.Int("Labs"),
            PcsAvailable = r.Int("PcsAvailable"), PcsUnderMaintenance = r.Int("PcsUnderMaintenance"),
            UpcomingSlots = r.Int("UpcomingSlots"), SeatsAllocated = r.Int("SeatsAllocated"),
            QuestionsInBank = r.Int("QuestionsInBank")
        };
    }

    /// <summary>Upcoming slots across all drives, for the dashboard.</summary>
    public static DataTable UpcomingSchedule() => Db.Query(
        @"SELECT TOP 20 d.CompanyName AS Company, t.SlotDate AS [Date],
                 CONVERT(varchar(5), t.StartTime, 108) AS [Start], CONVERT(varchar(5), t.EndTime, 108) AS [End],
                 (SELECT COUNT(*) FROM dbo.Allocations a WHERE a.SlotId = t.SlotId) AS Students
          FROM dbo.TimeSlots t JOIN dbo.Drives d ON d.DriveId = t.DriveId
          WHERE t.SlotDate >= CAST(GETDATE() AS date)
          ORDER BY t.SlotDate, t.StartTime");
}
