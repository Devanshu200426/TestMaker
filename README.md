# Test Maker - AI-Powered Placement System

A Windows desktop application for a college Training & Placement cell. It takes a placement drive
from raw Google-Form responses to a clash-free lab seating plan, with AI help for mock tests,
database questions and student emails.

| Workflow step | Screen | What it does |
|---|---|---|
| 1. Import | Students | Reads CSV / Excel form responses, guesses the columns, cleans values, merges duplicate submissions |
| 2. Filter | Drives & Shortlist | Company criteria (CGPA, branch, backlogs, 10th/12th %, batch) with a live "N students eligible" count |
| 3. Register labs | Labs & PCs | Labs, PC counts, PCs under maintenance |
| 4. Allocate | Seat Allocation | One click: every shortlisted student gets one PC in one time slot, no overlaps |
| 5. Export | Seat Allocation / Emails | Excel or CSV seating plan; personalised emails for mail merge |
| AI 1 | Mock Tests | Company-specific MCQs from the drive's role, tech stack and job description; edit, save to a question bank, export to Word or PDF |
| AI 2 | Ask the Database | Plain-English question -> read-only SQL -> results |
| AI 3 | Student Emails | AI drafts one template; each student's lab, PC and time are filled in locally |

---

## 1. What you need (Windows)

1. **Visual Studio 2026** with the **.NET desktop development** workload (includes the .NET 10 SDK).
2. **A SQL Server database engine.** SSMS is only the management tool, so you also need one of these:
   - **SQL Server Express** or Developer edition. In SSMS's *Connect* dialog the server name is usually `.\SQLEXPRESS` or `localhost`.
   - **LocalDB**, which comes with Visual Studio's *Data storage and processing* workload. The server name is `(localdb)\MSSQLLocalDB`.

   Not sure which one you have? Open SSMS and look at the server name it connects to. That is the name Test Maker needs.
3. **An AI API key** (only for the three AI screens): a Gemini key from Google AI Studio, or an OpenAI key.
   Everything else works without one.

## 2. First run

1. Open `TestMaker.sln` in Visual Studio. `TestMaker.App` is the startup project. Press **F5**.
   The first build downloads one NuGet package, `Microsoft.Data.SqlClient`.
2. The sign-in window says the database doesn't exist yet. Click **Database settings**:
   - Server name: the one from SSMS, e.g. `.\SQLEXPRESS`
   - Click **Test connection**, then **Create / update database**. This creates `TestMakerDB`, all tables,
     the view and the read-only AI user. It is safe to click again later; it never deletes data.
   - Close the window.
3. The sign-in window switches to **Create the admin account**. Choose a username and password (8+ characters, letters and digits).
4. Go to **Settings > AI provider**. Paste your key, click **Test AI**, then **Save settings**.
   Model names are editable, because providers rename models often.

## 3. Five-minute demo with the sample data

`SampleData/students_sample.csv` (and `.xlsx`) contain 162 Google-Form-style rows with realistic mess:
branch spelled 13 different ways, "8.5/10", "nil" backlogs, a CBSE CGPA where a percentage belongs,
two invalid emails, one CGPA typed as "78%", and two students who submitted the form twice.

1. **Students > Import CSV / Excel**, then pick the sample. All columns are mapped automatically. Check the
   *Issues* tab, then click **Import students** (160 students).
2. **Drives & Shortlist > New drive**: Infosys, Systems Engineer, Min CGPA 6.5, branches CSE/IT/CSE-AIML/CSE-DS/ECE,
   max backlogs 0, batch 2027. The dialog shows the eligible count as you type. Save, then click **Generate shortlist** (93 students).
3. **Labs & PCs**: add *CS Lab 1* with 40 PCs and *CS Lab 2* with 30 PCs. Select two PCs and mark them **Under maintenance**.
4. **Seat Allocation**: choose the drive, add two time slots, keep both labs ticked, choose *Mix branches*, then click **Allocate seats**.
   Then click **Export Excel / CSV**.
5. **Mock Tests**: click **Generate with AI**, fix anything wrong in the grid, then **Save to bank**, **Export Word** and **Print / PDF**.
6. **Ask the Database**: try *"Which students are shortlisted but not allocated a seat?"*
7. **Student Emails**: click **Draft with AI** (or *Standard template*), preview a student, then **Export all**.

## 4. Project structure (three layers, as on the architecture slide)

```
TestMaker.sln
├─ src/TestMaker.App     Presentation layer - WinForms screens (all editable in the designer)
│   ├─ Forms/            Login, main window, dialogs (student, drive, lab, import)
│   ├─ Views/            Dashboard, Students, Drives, Labs, Allocation, Mock Tests, Ask DB, Emails, Settings
│   └─ Infrastructure/   Theme, shared UI helpers, DPAPI secret storage, mock-test printer
├─ src/TestMaker.Core    Business logic + data layer (no UI code)
│   ├─ Services/         EligibilityFilter, AllocationEngine, SqlGuard, PasswordHasher, EmailComposer, BranchNormalizer
│   ├─ Import/ Export/   CSV + .xlsx reader, student cleaning; CSV / .xlsx / .docx writers
│   ├─ Data/             ADO.NET repositories, database installer, read-only query runner
│   ├─ AI/               OpenAI + Gemini REST clients, mock test / text-to-SQL / email features
│   └─ Config/           Settings (saved to %AppData%\TestMaker\settings.json)
├─ tests/TestMaker.Tests 98 automated checks of the business rules (no database or AI key needed)
├─ Database/             TestMaker_Schema.sql (also embedded in the app)
└─ SampleData/           students_sample.csv / .xlsx
```

**Run the tests:** right-click `TestMaker.Tests` > *Set as Startup Project* > Ctrl+F5, or run `dotnet run --project tests/TestMaker.Tests`.

### How the allocation engine works (`AllocationEngine.cs`)
A *seat* is one (time slot, PC) pair. Seats are ordered slot by slot, then lab, then PC label, so slot 1
fills before slot 2 is used. Students are ordered (shuffled, roll-number order, or branch-mixed so that
neighbours differ), and each student takes the first free seat that doesn't clash. Guarantees:
one seat per student, one student per PC per slot, maintenance PCs never used, no PC double-booked
with another drive at an overlapping time, no student seated in two drives at once. The first two
rules are also enforced by `UNIQUE` constraints in the database. Students who can't be seated are listed with the reason.

## 5. Security and privacy design (useful for the viva)

| Concern | What Test Maker does |
|---|---|
| Admin passwords | Salted PBKDF2-SHA256, 210,000 iterations, constant-time comparison. Five wrong attempts lock sign-in for 30 seconds |
| SQL injection | Every query is parameterised (`@name`). User input is never concatenated into SQL |
| AI-written SQL | **Two layers.** (1) `SqlGuard` allows only one `SELECT`/`WITH` statement: no comments, no `;`, no write/exec keywords, no `Users` table. (2) The query then runs as the database user `tm_ai_reader` (`EXECUTE AS USER ... WITH NO REVERT` on a separate, non-pooled connection). That user can only `SELECT` placement tables and is denied `dbo.Users`, so even a query that fooled the text check cannot change data or read password hashes |
| Student data and the AI | The AI never receives student rows. Text-to-SQL sends only table and column names. Emails are generated as one template and filled in locally. Mock tests send only the drive's company, role, tech stack and job description |
| API keys and SQL password | Encrypted at rest with Windows DPAPI (current Windows user only). The Gemini key is sent in a header, not in the URL |
| Spreadsheet exports | Cells starting with `= + - @` are neutralised in CSV exports (CSV-injection protection) |

## 6. Changes from the presentation (worth updating slides 3, 7 and 10)

| Slide says | Built as | Why |
|---|---|---|
| .NET Framework 4.8 | **.NET 10** (LTS, supported to Nov 2028) | 4.8 is in maintenance only. .NET 10 is the current long-term release and is what Visual Studio 2026 targets |
| Newtonsoft.Json, CsvHelper / ClosedXML | Built-in `System.Text.Json`, plus our own CSV and .xlsx reader/writer | One external package in total (`Microsoft.Data.SqlClient`), and every part can be explained in the viva |
| ADO.NET (System.Data.SqlClient) | ADO.NET with **Microsoft.Data.SqlClient** | The maintained successor of System.Data.SqlClient |
| "Queries restricted to SELECT before they run" | SELECT check **plus** a least-privilege database user | A text check alone can be bypassed. The database permission is the real guarantee |

## 7. Troubleshooting

| Message | Fix |
|---|---|
| *Cannot reach SQL Server '.\SQLEXPRESS'* | Wrong server name or the service is stopped. Use the name from SSMS, or start *SQL Server (SQLEXPRESS)* in *services.msc* |
| *Database 'TestMakerDB' does not exist yet* | Settings > **Create / update database** |
| *Could not switch to the read-only database user* | Settings > **Create / update database** (re-creates `tm_ai_reader`) |
| *... rejected the API key* / *model not found* | Check the key and model name in Settings > AI, then click **Test AI** |
| *rate limit or quota reached* | Wait a minute, or check your provider plan and billing |
| Old `.xls` file | Open it in Excel and save it as `.xlsx` or `.csv` |

Built with C# 14, .NET 10 WinForms, SQL Server and the OpenAI / Gemini REST APIs.
