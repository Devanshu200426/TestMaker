namespace TestMaker.Core.Models;

/// <summary>A student imported from the placement form / spreadsheet.</summary>
public class Student
{
    public int StudentId { get; set; }
    public string RollNo { get; set; } = "";
    public string FullName { get; set; } = "";
    public string? Email { get; set; }
    public string? Phone { get; set; }
    public string Branch { get; set; } = "";
    public decimal? Cgpa { get; set; }
    public int ActiveBacklogs { get; set; }
    public decimal? TenthPercent { get; set; }
    public decimal? TwelfthPercent { get; set; }
    public int? PassingYear { get; set; }

    public override string ToString() => $"{RollNo} - {FullName}";
}

/// <summary>A company's placement drive and its eligibility criteria. A null criterion is not applied.</summary>
public class Drive
{
    public int DriveId { get; set; }
    public string CompanyName { get; set; } = "";
    public string? JobRole { get; set; }
    public DateTime? DriveDate { get; set; }
    public string? JobDescription { get; set; }
    public string? TechStack { get; set; }

    public decimal? MinCgpa { get; set; }
    public string? AllowedBranches { get; set; }
    public int? MaxActiveBacklogs { get; set; }
    public decimal? MinTenthPercent { get; set; }
    public decimal? MinTwelfthPercent { get; set; }
    public int? PassingYear { get; set; }

    /// <summary>AllowedBranches split into normalised branch codes (empty = all branches).</summary>
    public List<string> AllowedBranchList =>
        (AllowedBranches ?? "")
            .Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
            .Select(Services.BranchNormalizer.Normalize)
            .Where(b => b.Length > 0)
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .ToList();

    /// <summary>Human-readable summary of the criteria, e.g. "CGPA ≥ 7, CSE/IT, no backlogs".</summary>
    public string CriteriaSummary
    {
        get
        {
            var parts = new List<string>();
            if (MinCgpa.HasValue) parts.Add($"CGPA ≥ {MinCgpa:0.##}");
            var branches = AllowedBranchList;
            if (branches.Count > 0) parts.Add(string.Join("/", branches));
            if (MaxActiveBacklogs.HasValue)
                parts.Add(MaxActiveBacklogs == 0 ? "no backlogs" : $"≤ {MaxActiveBacklogs} backlogs");
            if (MinTenthPercent.HasValue) parts.Add($"10th ≥ {MinTenthPercent:0.##}%");
            if (MinTwelfthPercent.HasValue) parts.Add($"12th ≥ {MinTwelfthPercent:0.##}%");
            if (PassingYear.HasValue) parts.Add($"batch {PassingYear}");
            return parts.Count == 0 ? "Open to all" : string.Join(", ", parts);
        }
    }

    public override string ToString() =>
        string.IsNullOrWhiteSpace(JobRole) ? CompanyName : $"{CompanyName} - {JobRole}";
}

public class Lab
{
    public int LabId { get; set; }
    public string LabName { get; set; } = "";
    public string? Building { get; set; }
    public bool IsActive { get; set; } = true;

    // Filled by queries for display
    public int TotalPcs { get; set; }
    public int AvailablePcs { get; set; }

    public override string ToString() => $"{LabName} ({AvailablePcs}/{TotalPcs} PCs available)";
}

public class Pc
{
    public int PcId { get; set; }
    public int LabId { get; set; }
    public string LabName { get; set; } = "";
    public string PcLabel { get; set; } = "";
    public bool IsUnderMaintenance { get; set; }
    public string? Notes { get; set; }
}

public class TimeSlot
{
    public int SlotId { get; set; }
    public int DriveId { get; set; }
    public DateTime SlotDate { get; set; }
    public TimeSpan StartTime { get; set; }
    public TimeSpan EndTime { get; set; }

    /// <summary>True when both slots are on the same day and their times intersect.</summary>
    public bool Overlaps(DateTime otherDate, TimeSpan otherStart, TimeSpan otherEnd) =>
        SlotDate.Date == otherDate.Date && StartTime < otherEnd && otherStart < EndTime;

    public bool Overlaps(TimeSlot other) => Overlaps(other.SlotDate, other.StartTime, other.EndTime);

    public string Display =>
        $"{SlotDate:dd MMM yyyy}, {DateTime.Today.Add(StartTime):hh:mm tt} - {DateTime.Today.Add(EndTime):hh:mm tt}";

    public override string ToString() => Display;
}

/// <summary>One seat assignment: student -> PC in a time slot.</summary>
public class Allocation
{
    public int DriveId { get; set; }
    public int StudentId { get; set; }
    public int SlotId { get; set; }
    public int PcId { get; set; }
}

/// <summary>A seat that is already taken by another drive (used for clash checks).</summary>
public class ExistingBooking
{
    public int PcId { get; set; }
    public int StudentId { get; set; }
    public DateTime SlotDate { get; set; }
    public TimeSpan StartTime { get; set; }
    public TimeSpan EndTime { get; set; }
}

/// <summary>Flattened allocation row for grids, exports and emails.</summary>
public class AllocationDetail
{
    public string RollNo { get; set; } = "";
    public string StudentName { get; set; } = "";
    public string? Email { get; set; }
    public string Branch { get; set; } = "";
    public string LabName { get; set; } = "";
    public string PcLabel { get; set; } = "";
    public DateTime SlotDate { get; set; }
    public TimeSpan StartTime { get; set; }
    public TimeSpan EndTime { get; set; }

    public string DateText => SlotDate.ToString("dd MMM yyyy");
    public string StartText => DateTime.Today.Add(StartTime).ToString("hh:mm tt");
    public string EndText => DateTime.Today.Add(EndTime).ToString("hh:mm tt");
}

/// <summary>A multiple-choice question (A-D) in the mock test question bank.</summary>
public class Question
{
    public int QuestionId { get; set; }
    public int? DriveId { get; set; }
    public string CompanyName { get; set; } = "";
    public string? Topic { get; set; }
    public string? Difficulty { get; set; }
    public string QuestionText { get; set; } = "";
    public string OptionA { get; set; } = "";
    public string OptionB { get; set; } = "";
    public string OptionC { get; set; } = "";
    public string OptionD { get; set; } = "";
    public string CorrectOption { get; set; } = "A";
    public string? Explanation { get; set; }

    public string[] Options => new[] { OptionA, OptionB, OptionC, OptionD };

    /// <summary>Returns an error message, or null when the question is complete and valid.</summary>
    public string? Validate()
    {
        if (string.IsNullOrWhiteSpace(QuestionText)) return "Question text is empty.";
        if (Options.Any(string.IsNullOrWhiteSpace)) return "All four options (A-D) are required.";
        if (!"ABCD".Contains(CorrectOption ?? "") || (CorrectOption ?? "").Length != 1)
            return "Correct option must be A, B, C or D.";
        if (Options.Select(o => o.Trim().ToLowerInvariant()).Distinct().Count() < 4)
            return "Two or more options are identical.";
        return null;
    }
}

public class EmailTemplate
{
    public string Subject { get; set; } = "";
    public string Body { get; set; } = "";
}

/// <summary>A filled-in email ready to send to one student.</summary>
public class EmailDraft
{
    public string RollNo { get; set; } = "";
    public string StudentName { get; set; } = "";
    public string? To { get; set; }
    public string Subject { get; set; } = "";
    public string Body { get; set; } = "";
}

public class DashboardStats
{
    public int Students { get; set; }
    public int Drives { get; set; }
    public int Labs { get; set; }
    public int PcsAvailable { get; set; }
    public int PcsUnderMaintenance { get; set; }
    public int UpcomingSlots { get; set; }
    public int SeatsAllocated { get; set; }
    public int QuestionsInBank { get; set; }
}
