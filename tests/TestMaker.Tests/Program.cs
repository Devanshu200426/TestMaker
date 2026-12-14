// Automated checks for the business rules: eligibility, allocation, SQL safety, import cleaning,
// Excel/Word export, AI reply parsing, email filling and password hashing. Run: dotnet run (or F5).
// None of these tests need SQL Server or an AI key.
using TestMaker.Core.AI;
using TestMaker.Core.Data;
using TestMaker.Core.Export;
using TestMaker.Core.Import;
using TestMaker.Core.Models;
using TestMaker.Core.Services;

int pass = 0, fail = 0;
void Check(bool ok, string name) { if (ok) pass++; else { fail++; Console.WriteLine("FAIL: " + name); } }

// ---------- BranchNormalizer ----------
Check(BranchNormalizer.Normalize("Computer Science and Engineering") == "CSE", "branch CSE long");
Check(BranchNormalizer.Normalize("B.Tech CSE") == "CSE", "branch btech prefix");
Check(BranchNormalizer.Normalize("cse (ai&ml)") == "CSE-AIML", "branch aiml");
Check(BranchNormalizer.Normalize("Information Technology") == "IT", "branch IT");
Check(BranchNormalizer.Normalize("Electronics & Communication Engineering") == "ECE", "branch ECE");
Check(BranchNormalizer.Normalize("Biotech") == "BIOTECH", "branch unknown kept");
Check(BranchNormalizer.Normalize("  ") == "", "branch empty");

// ---------- NaturalComparer ----------
var labels = new List<string> { "PC10", "PC2", "PC1", "pc03" };
labels.Sort(NaturalComparer.Instance);
Check(string.Join(",", labels) == "PC1,PC2,pc03,PC10", "natural sort " + string.Join(",", labels));

// ---------- Eligibility ----------
var drive = new Drive { CompanyName = "Acme", MinCgpa = 7m, AllowedBranches = "cse, Information Technology", MaxActiveBacklogs = 0, MinTwelfthPercent = 60, PassingYear = 2027 };
Check(drive.AllowedBranchList.SequenceEqual(new[] { "CSE", "IT" }), "allowed branch list normalised");
var good = new Student { StudentId = 1, RollNo = "1", Branch = "Computer Science", Cgpa = 7.0m, TwelfthPercent = 60, PassingYear = 2027 };
Check(EligibilityFilter.IsEligible(good, drive, out _), "eligible at exact boundary");
Check(!EligibilityFilter.IsEligible(new Student { Branch = "CSE", Cgpa = 6.99m, TwelfthPercent = 80, PassingYear = 2027 }, drive, out var r1) && r1.StartsWith("CGPA"), "cgpa below");
Check(!EligibilityFilter.IsEligible(new Student { Branch = "ME", Cgpa = 9m, TwelfthPercent = 80, PassingYear = 2027 }, drive, out var r2) && r2.StartsWith("Branch"), "branch rejected");
Check(!EligibilityFilter.IsEligible(new Student { Branch = "IT", Cgpa = 9m, ActiveBacklogs = 1, TwelfthPercent = 80, PassingYear = 2027 }, drive, out _), "backlog rejected");
Check(!EligibilityFilter.IsEligible(new Student { Branch = "IT", Cgpa = null, TwelfthPercent = 80, PassingYear = 2027 }, drive, out var r3) && r3 == "CGPA missing", "missing cgpa rejected");
Check(!EligibilityFilter.IsEligible(new Student { Branch = "IT", Cgpa = 8, TwelfthPercent = 80, PassingYear = 2026 }, drive, out _), "batch rejected");
Check(EligibilityFilter.IsEligible(new Student { Branch = "XYZ" }, new Drive(), out _), "open drive accepts all");
Check(new Drive().CriteriaSummary == "Open to all", "criteria summary open");
Check(drive.CriteriaSummary.Contains("no backlogs") && drive.CriteriaSummary.Contains("CSE/IT"), "criteria summary " + drive.CriteriaSummary);

// ---------- Allocation engine ----------
List<Student> MakeStudents(int n, Func<int, string>? branch = null) =>
    Enumerable.Range(1, n).Select(i => new Student { StudentId = i, RollNo = $"2327{i:000}", FullName = $"S{i}", Branch = branch?.Invoke(i) ?? "CSE" }).ToList();
List<Pc> MakePcs(int lab, int n, int startId) =>
    Enumerable.Range(0, n).Select(i => new Pc { PcId = startId + i, LabId = lab, LabName = $"Lab {lab}", PcLabel = $"PC{i + 1:00}" }).ToList();
var day = new DateTime(2026, 12, 15);
var slots = new List<TimeSlot>
{
    new() { SlotId = 2, SlotDate = day, StartTime = new(11, 0, 0), EndTime = new(12, 0, 0) },
    new() { SlotId = 1, SlotDate = day, StartTime = new(9, 30, 0), EndTime = new(10, 30, 0) },
};
var pcs = MakePcs(1, 10, 100).Concat(MakePcs(2, 5, 200)).ToList();
pcs[3].IsUnderMaintenance = true;      // Lab 1 PC04
pcs[11].IsUnderMaintenance = true;     // Lab 2 PC02

var res = AllocationEngine.Allocate(new AllocationRequest { DriveId = 7, Students = MakeStudents(30), Slots = slots, Pcs = pcs, Seed = 42 });
Check(res.TotalSeats == 26, "seats = 2 slots x 13 working PCs, got " + res.TotalSeats);
Check(res.Allocations.Count == 26 && res.Unallocated.Count == 4, $"capacity respected {res.Allocations.Count}/{res.Unallocated.Count}");
Check(res.Allocations.Select(a => a.StudentId).Distinct().Count() == res.Allocations.Count, "one seat per student");
Check(res.Allocations.Select(a => (a.SlotId, a.PcId)).Distinct().Count() == res.Allocations.Count, "one student per seat");
Check(!res.Allocations.Any(a => a.PcId == 103 || a.PcId == 201), "maintenance PCs never used");
Check(res.PcsSkippedForMaintenance == 2, "maintenance count");
Check(res.Allocations.Take(13).All(a => a.SlotId == 1), "earliest slot (09:30) fills first");
var res2 = AllocationEngine.Allocate(new AllocationRequest { DriveId = 7, Students = MakeStudents(30), Slots = slots, Pcs = pcs, Seed = 42 });
Check(res.Allocations.Select(a => a.StudentId).SequenceEqual(res2.Allocations.Select(a => a.StudentId)), "same seed -> same allocation");

// Roll-number order: first seat goes to the lowest roll number
var resRoll = AllocationEngine.Allocate(new AllocationRequest { Students = MakeStudents(5).AsEnumerable().Reverse().ToList(), Slots = slots, Pcs = pcs, Order = SeatingOrder.RollNumber });
Check(resRoll.Allocations[0].StudentId == 1 && resRoll.Allocations[0].PcId == 100, "roll order first seat");

// Duplicate students in input never get two seats
var dupInput = MakeStudents(3); dupInput.Add(dupInput[0]);
Check(AllocationEngine.Allocate(new AllocationRequest { Students = dupInput, Slots = slots, Pcs = pcs }).Allocations.Count == 3, "duplicate input de-duplicated");

// Clash with another drive: PC 100 booked 10:00-11:00 (overlaps slot 1 only)
var others = new List<ExistingBooking>
{
    new() { PcId = 100, StudentId = 999, SlotDate = day, StartTime = new(10, 0, 0), EndTime = new(11, 0, 0) },
    // Student 1 has another drive overlapping slot 1 -> must be seated in slot 2
    new() { PcId = 150, StudentId = 1, SlotDate = day, StartTime = new(9, 0, 0), EndTime = new(10, 0, 0) },
};
var resClash = AllocationEngine.Allocate(new AllocationRequest { Students = MakeStudents(26), Slots = slots, Pcs = pcs, OtherBookings = others, Order = SeatingOrder.RollNumber });
Check(!resClash.Allocations.Any(a => a.PcId == 100 && a.SlotId == 1), "PC booked by other drive not used in overlapping slot");
Check(resClash.Allocations.Any(a => a.PcId == 100 && a.SlotId == 2), "same PC still used in non-overlapping slot");
Check(resClash.SeatsBlockedByOtherDrives == 1, "blocked seat counted");
Check(resClash.Allocations.Single(a => a.StudentId == 1).SlotId == 2, "student with clash moved to later slot");
Check(resClash.Allocations.Count == 25 && resClash.Unallocated.Count == 1, "25 seats left after block");

// Student busy at every remaining seat -> reported with a reason
var allBusy = new List<ExistingBooking> { new() { PcId = 150, StudentId = 1, SlotDate = day, StartTime = new(8, 0, 0), EndTime = new(13, 0, 0) } };
var resBusy = AllocationEngine.Allocate(new AllocationRequest { Students = MakeStudents(2), Slots = slots, Pcs = pcs, OtherBookings = allBusy });
Check(resBusy.Unallocated.Count == 1 && resBusy.Unallocated[0].Student.StudentId == 1 && resBusy.Unallocated[0].Reason.Contains("another drive"), "busy student reported");

// Mix branches: neighbours differ when branches are balanced
var mixStudents = MakeStudents(12, i => i % 3 == 0 ? "CSE" : i % 3 == 1 ? "IT" : "ECE");
var mixed = AllocationEngine.OrderStudents(mixStudents, SeatingOrder.MixBranches, 3);
bool neighboursDiffer = mixed.Zip(mixed.Skip(1)).All(p => p.First.Branch != p.Second.Branch);
Check(neighboursDiffer && mixed.Count == 12, "mix branches alternates");

// Empty inputs
Check(AllocationEngine.Allocate(new AllocationRequest { Students = MakeStudents(3) }).Unallocated.Count == 3, "no slots -> all unallocated");

// ---------- SqlGuard ----------
string[] allowed =
{
    "SELECT * FROM dbo.Students",
    "select RollNo, FullName from dbo.Students where Branch = 'CSE' order by CGPA desc;",
    "WITH x AS (SELECT Branch, COUNT(*) n FROM dbo.Students GROUP BY Branch) SELECT * FROM x",
    "SELECT * FROM dbo.PCs WHERE Notes = 'update pending; drop later'",
    "```sql\nSELECT TOP 10 * FROM dbo.vw_AllocationDetails\n```",
    "SELECT [Update Date] FROM dbo.Drives",
    "SELECT * FROM dbo.Students ORDER BY RollNo OFFSET 0 ROWS FETCH NEXT 10 ROWS ONLY",
    "(SELECT 1)",
};
foreach (var q in allowed) Check(SqlGuard.IsSafeSelect(q, out var why), "allowed: " + q + " -> " + why);
string[] blocked =
{
    "DELETE FROM dbo.Students",
    "SELECT * FROM dbo.Students; DROP TABLE dbo.Students",
    "SELECT * INTO dbo.Copy FROM dbo.Students",
    "SELECT * FROM dbo.Students -- comment",
    "SELECT * FROM dbo.Students /* x */",
    "UPDATE dbo.Students SET CGPA = 10",
    "EXEC xp_cmdshell 'dir'",
    "SELECT * FROM OPENROWSET('SQLNCLI','x','y')",
    "SELECT PasswordHash FROM dbo.Users",
    "SELECT * FROM [Users]",
    "WITH x AS (SELECT 1 a) DELETE FROM dbo.Students",
    "SELECT 1 WAITFOR DELAY '00:00:10'",
    "SELECT * FROM dbo.Students WHERE Name = 'x",
    "SELECT sp_who",
    "",
    "DECLARE @x int SELECT @x",
    "SELECT 1\nGO\nDROP TABLE dbo.Students",
};
foreach (var q in blocked) Check(!SqlGuard.IsSafeSelect(q, out _), "blocked: " + q);

// ---------- CSV + importer ----------
string csv = "﻿Timestamp,Email Address,Full Name,University Roll No.,Branch,CGPA (till last sem),Active Backlogs,10th %,12th Percentage,Year of Passing,Mobile Number\r\n" +
             "12/1/2026 10:00:00,RAHUL@Example.com,RAHUL SHARMA,2300970100001,Computer Science,8.5/10,nil,92%,85.4 %,2027,+91 98765 43210\r\n" +
             "12/1/2026 10:05:00,priya@example.com,priya singh,2300970100002,\"IT\",7,0,9.2,78,Batch 2027,9876543211\r\n" +
             "12/1/2026 11:00:00,rahul.new@example.com,Rahul Sharma,2300970100001,CSE,8.6,0,92,85,2027,9876543210\r\n" +
             "12/1/2026 11:10:00,bad-email,\"Verma, Aman\",2300970100003,mechanical,85,2,88,\"line1\nline2\",2026,12345\r\n" +
             ",,,,,,,,,,\r\n" +
             "12/1/2026 11:20:00,x@y.com,,2300970100004,CSE,8,0,90,90,2027,9999999999\r\n";
var table = CsvTableReader.Parse(csv);
Check(table.Headers.Count == 11 && table.Rows.Count == 5, $"csv shape {table.Headers.Count}x{table.Rows.Count}");
Check(table.Headers[0] == "Timestamp", "BOM stripped from first header: '" + table.Headers[0] + "'");
Check(table.Rows[3][8] == "line1\nline2", "quoted newline kept");
var map = StudentImporter.AutoMap(table.Headers);
Check(map[StudentField.RollNo] == 3 && map[StudentField.FullName] == 2 && map[StudentField.Email] == 1, "automap id cols");
Check(map[StudentField.Cgpa] == 5 && map[StudentField.ActiveBacklogs] == 6 && map[StudentField.TenthPercent] == 7 && map[StudentField.TwelfthPercent] == 8, "automap marks cols");
Check(map[StudentField.PassingYear] == 9 && map[StudentField.Phone] == 10 && map[StudentField.Branch] == 4 && map[StudentField.Timestamp] == 0, "automap other cols");
var prev = StudentImporter.BuildPreview(table, map);
Check(prev.Students.Count == 3, "3 unique students, got " + prev.Students.Count);
Check(prev.DuplicatesMerged == 1 && prev.RowsSkipped == 1, $"dups {prev.DuplicatesMerged} skipped {prev.RowsSkipped}");
var rahul = prev.Students.Single(s => s.RollNo == "2300970100001");
Check(rahul.Email == "rahul.new@example.com" && rahul.Cgpa == 8.6m && rahul.Branch == "CSE", "latest submission kept");
var priya = prev.Students.Single(s => s.RollNo == "2300970100002");
Check(priya.FullName == "Priya Singh" && priya.TenthPercent == 87.4m && priya.PassingYear == 2027 && priya.Phone == "9876543211", $"priya cleaned {priya.FullName} {priya.TenthPercent} {priya.PassingYear}");
var aman = prev.Students.Single(s => s.RollNo == "2300970100003");
Check(aman.Email == null && aman.Cgpa == null && aman.Branch == "ME" && aman.ActiveBacklogs == 2 && aman.FullName == "Verma, Aman", "aman cleaned");
Check(prev.Issues.Any(i => i.RollNo == "2300970100003" && i.Field == "Email"), "bad email reported");
Check(prev.Issues.Any(i => i.RollNo == "2300970100003" && i.Field == "CGPA"), "bad cgpa reported");
Check(prev.Issues.Any(i => i.Field == "Duplicate"), "duplicate reported");
Check(!prev.Issues.Any(i => i.RollNo == "2300970100001" && i.Field != "Duplicate"), "old submission issues dropped");
Check(rahul.FullName == "Rahul Sharma" && prev.Students[0].RollNo == "2300970100001", "sorted + names");
Check(StudentImporter.ParseNumber("7,8") == 7.8m, "comma decimal");

// Semicolon-separated CSV (Excel in some locales)
var semi = CsvTableReader.Parse("Roll;Name;CGPA\n1;A;8,1\n");
Check(semi.Headers.Count == 3 && semi.Rows[0][2] == "8,1", "semicolon csv");

// ---------- XLSX round trip ----------
string tmp = Path.Combine(Path.GetTempPath(), "tm_test");
Directory.CreateDirectory(tmp);
string xlsx = Path.Combine(tmp, "out.xlsx");
XlsxExporter.Write(xlsx, "Allocation: Acme/Test", new[] { "Roll No", "Name", "CGPA", "Lab" },
    new List<IReadOnlyList<object?>> { new object?[] { "2300970100001", "Rahul <&> \"Sharma\"", 8.6m, "Lab 1" }, new object?[] { "2", null, 7, "Lab 2" } });
var back = XlsxTableReader.Read(xlsx);
Check(back.Headers.SequenceEqual(new[] { "Roll No", "Name", "CGPA", "Lab" }), "xlsx headers");
Check(back.Rows.Count == 2 && back.Rows[0][1] == "Rahul <&> \"Sharma\"" && back.Rows[0][2] == "8.6" && back.Rows[1][1] == "" && back.Rows[1][3] == "Lab 2", "xlsx values");
Check(XlsxExporter.Ref(27, 5) == "AB5" && XlsxExporter.Ref(0, 1) == "A1", "xlsx refs");

// CSV export escapes formulas
string csvOut = Path.Combine(tmp, "out.csv");
CsvExporter.Write(csvOut, new[] { "a", "b" }, new List<IReadOnlyList<object?>> { new object?[] { "=HYPERLINK(\"x\")", "-5" } });
string csvText = File.ReadAllText(csvOut);
Check(csvText.Contains("\"'=HYPERLINK(\"\"x\"\")\"") && csvText.Contains(",-5"), "csv formula neutralised: " + csvText);

// ---------- Mock test JSON parsing ----------
string reply = """
Here you go:
```json
{"questions":[
 {"topic":"Java","difficulty":"Easy","question":"Which keyword prevents inheritance?","options":["A) static","B) final","C) const","D) sealed"],"answer":"B","explanation":"final classes cannot be extended."},
 {"topic":"Aptitude","difficulty":"Medium","question":"2+2?","options":["3","4","5","6"],"answer":"(B)","explanation":"Basic."},
 {"topic":"SQL","question":"bad","options":["a","b","c"],"answer":"A"},
 {"topic":"SQL","question":"dupe options","options":["a","a","c","d"],"answer":"A"},
 {"topic":"Java","difficulty":"Easy","question":"Which keyword prevents inheritance?","options":["static","final","const","sealed"],"answer":"B"},
 {"topic":"Logic","question":"Index answer","options":["w","x","y","z"],"answer":2}
]}
```
""";
var qs = MockTestGenerator.Parse(reply, "Acme");
Check(qs.Count == 3, "mock parse keeps 3 valid, got " + qs.Count);
Check(qs[0].OptionB == "final" && qs[0].CorrectOption == "B", "letter prefix stripped");
Check(qs[1].CorrectOption == "B", "(B) answer parsed");
Check(qs[2].CorrectOption == "C", "numeric answer index parsed");

// ---------- DOCX ----------
string docx = Path.Combine(tmp, "test.docx");
DocxExporter.WriteMockTest(docx, "Acme Mock Test", "Software Engineer | Generated by Test Maker", qs, includeAnswerKey: true, minutes: 30);
Check(new FileInfo(docx).Length > 500, "docx written");

// ---------- Email ----------
var tpl = EmailComposer.DefaultTemplate;
Check(EmailComposer.MissingRequired(tpl).Count == 0 && EmailComposer.UnknownPlaceholders(tpl).Count == 0, "default template valid");
var detail = new AllocationDetail { RollNo = "1", StudentName = "Priya Singh", Email = "p@x.com", LabName = "Lab 1", PcLabel = "PC07", SlotDate = day, StartTime = new(9, 30, 0), EndTime = new(10, 30, 0) };
var mail = EmailComposer.Compose(tpl, detail, new Drive { CompanyName = "Acme" }, "T&P Cell");
Check(mail.Body.Contains("Dear Priya,") && mail.Body.Contains("PC07") && mail.Body.Contains("09:30 AM") && mail.Body.Contains("Acme placement test") && !mail.Body.Contains("{"), "email filled: " + mail.Body[..80]);
Check(EmailComposer.UnknownPlaceholders(new EmailTemplate { Subject = "{Nmae}", Body = "{Lab}" }).SequenceEqual(new[] { "{Nmae}" }), "typo placeholder detected");

// ---------- Password hashing ----------
string h = PasswordHasher.Hash("Placement@2026");
Check(PasswordHasher.Verify("Placement@2026", h) && !PasswordHasher.Verify("placement@2026", h), "pbkdf2 verify");
Check(h != PasswordHasher.Hash("Placement@2026"), "salted (different hashes)");
Check(!PasswordHasher.Verify("x", "garbage") && PasswordHasher.CheckStrength("abc") != null && PasswordHasher.CheckStrength("abcdefg1") == null, "hash edge cases");

// ---------- Schema script ----------
var batches = DatabaseInstaller.SplitBatches(DatabaseInstaller.SchemaScript());
Check(batches.Count == 13, "schema batches = " + batches.Count);
Check(batches.Any(b => b.StartsWith("/*") && b.Contains("CREATE OR ALTER VIEW")), "view batch present");

// ---------- Settings round trip (with fake protector) ----------
string settingsPath = Path.Combine(tmp, "settings.json");
var store = new TestMaker.Core.Config.SettingsStore(s => "enc:" + s, s => s.StartsWith("enc:") ? s[4..] : throw new Exception(), settingsPath);
store.Save(new TestMaker.Core.Config.AppSettings { GeminiApiKey = "secret-key", SqlServer = "(localdb)\\MSSQLLocalDB" });
Check(File.ReadAllText(settingsPath).Contains("enc:secret-key") && !File.ReadAllText(settingsPath).Contains("\"secret-key\""), "secret stored protected");
var loaded = store.Load();
Check(loaded.GeminiApiKey == "secret-key" && loaded.SqlServer == "(localdb)\\MSSQLLocalDB", "settings load");

Console.WriteLine($"\n{pass} passed, {fail} failed");
Console.WriteLine("Test files written to: " + tmp);
return fail == 0 ? 0 : 1;
