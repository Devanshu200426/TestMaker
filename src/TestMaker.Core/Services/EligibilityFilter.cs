using TestMaker.Core.Models;

namespace TestMaker.Core.Services;

/// <summary>
/// Shortlists students against a drive's criteria.
/// Rule: if a criterion is set and the student's value is missing, the student is NOT eligible
/// (the placement cell cannot verify them), and the reason says so.
/// </summary>
public static class EligibilityFilter
{
    public static List<Student> Shortlist(IEnumerable<Student> students, Drive drive) =>
        students.Where(s => IsEligible(s, drive, out _)).ToList();

    public static bool IsEligible(Student s, Drive d, out string reason)
    {
        if (d.MinCgpa.HasValue)
        {
            if (!s.Cgpa.HasValue) { reason = "CGPA missing"; return false; }
            if (s.Cgpa.Value < d.MinCgpa.Value) { reason = $"CGPA {s.Cgpa:0.00} below {d.MinCgpa:0.00}"; return false; }
        }

        var branches = d.AllowedBranchList;
        if (branches.Count > 0)
        {
            string studentBranch = BranchNormalizer.Normalize(s.Branch);
            if (!branches.Contains(studentBranch, StringComparer.OrdinalIgnoreCase))
            {
                reason = $"Branch {(studentBranch == "" ? "missing" : studentBranch)} not allowed";
                return false;
            }
        }

        if (d.MaxActiveBacklogs.HasValue && s.ActiveBacklogs > d.MaxActiveBacklogs.Value)
        {
            reason = $"{s.ActiveBacklogs} active backlog(s)";
            return false;
        }

        if (d.MinTenthPercent.HasValue)
        {
            if (!s.TenthPercent.HasValue) { reason = "10th % missing"; return false; }
            if (s.TenthPercent.Value < d.MinTenthPercent.Value) { reason = $"10th {s.TenthPercent:0.##}% below {d.MinTenthPercent:0.##}%"; return false; }
        }

        if (d.MinTwelfthPercent.HasValue)
        {
            if (!s.TwelfthPercent.HasValue) { reason = "12th % missing"; return false; }
            if (s.TwelfthPercent.Value < d.MinTwelfthPercent.Value) { reason = $"12th {s.TwelfthPercent:0.##}% below {d.MinTwelfthPercent:0.##}%"; return false; }
        }

        if (d.PassingYear.HasValue && s.PassingYear != d.PassingYear)
        {
            reason = s.PassingYear.HasValue ? $"Batch {s.PassingYear}, needs {d.PassingYear}" : "Passing year missing";
            return false;
        }

        reason = "Eligible";
        return true;
    }

    /// <summary>Counts why students were rejected, e.g. { "CGPA below 7.00": 31, ... } grouped by first word.</summary>
    public static Dictionary<string, int> RejectionSummary(IEnumerable<Student> students, Drive d)
    {
        var summary = new Dictionary<string, int>();
        foreach (var s in students)
        {
            if (IsEligible(s, d, out var reason)) continue;
            string bucket = reason.StartsWith("CGPA") ? "CGPA"
                : reason.StartsWith("Branch") ? "Branch"
                : reason.Contains("backlog") ? "Backlogs"
                : reason.StartsWith("10th") ? "10th %"
                : reason.StartsWith("12th") ? "12th %"
                : "Passing year";
            summary[bucket] = summary.GetValueOrDefault(bucket) + 1;
        }
        return summary;
    }
}
