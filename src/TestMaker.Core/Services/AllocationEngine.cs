using TestMaker.Core.Models;

namespace TestMaker.Core.Services;

public enum SeatingOrder
{
    /// <summary>Random order, so friends / consecutive roll numbers rarely sit side by side.</summary>
    Shuffled,
    /// <summary>Roll-number order: predictable and easy to check on a printed list.</summary>
    RollNumber,
    /// <summary>Neighbouring PCs get students from different branches where possible.</summary>
    MixBranches
}

public class AllocationRequest
{
    public int DriveId { get; set; }
    public List<Student> Students { get; set; } = new();
    public List<TimeSlot> Slots { get; set; } = new();

    /// <summary>PCs of the labs chosen for this drive (maintenance PCs are skipped by the engine).</summary>
    public List<Pc> Pcs { get; set; } = new();

    /// <summary>Seats already booked by OTHER drives - used to avoid PC and student clashes.</summary>
    public List<ExistingBooking> OtherBookings { get; set; } = new();

    public SeatingOrder Order { get; set; } = SeatingOrder.Shuffled;

    /// <summary>Fixing the seed makes a shuffled allocation repeatable (useful for demos and audits).</summary>
    public int? Seed { get; set; }
}

public class UnallocatedStudent
{
    public Student Student { get; set; } = new();
    public string Reason { get; set; } = "";
}

public class AllocationResult
{
    public List<Allocation> Allocations { get; } = new();
    public List<UnallocatedStudent> Unallocated { get; } = new();
    public int TotalSeats { get; set; }
    public int SeatsBlockedByOtherDrives { get; set; }
    public int PcsSkippedForMaintenance { get; set; }

    public string Summary =>
        $"{Allocations.Count} allocated, {Unallocated.Count} not allocated. " +
        $"{TotalSeats} usable seats ({PcsSkippedForMaintenance} PC(s) under maintenance skipped, " +
        $"{SeatsBlockedByOtherDrives} seat(s) already booked by other drives).";
}

/// <summary>
/// One-click seat allocation.
///
/// A "seat" is one (time slot, PC) pair. Seats are ordered slot by slot (earliest first),
/// then lab by lab, then PC label - so slot 1 fills completely before slot 2 is used.
/// Each student takes the first free seat that does not clash.
///
/// Guarantees (also enforced by UNIQUE constraints in the database):
///   1. every student gets at most one seat in this drive;
///   2. a PC holds at most one student per slot;
///   3. PCs under maintenance are never used;
///   4. a PC already booked by another drive at an overlapping time is not used;
///   5. a student who has another drive at an overlapping time is not seated in that slot.
/// </summary>
public static class AllocationEngine
{
    private sealed record Seat(TimeSlot Slot, Pc Pc);

    public static AllocationResult Allocate(AllocationRequest req)
    {
        var result = new AllocationResult();

        // ---- 1. Build the ordered list of usable seats -------------------------------
        var slots = req.Slots
            .OrderBy(s => s.SlotDate).ThenBy(s => s.StartTime)
            .ToList();

        var pcs = req.Pcs
            .GroupBy(p => p.PcId).Select(g => g.First())            // ignore duplicates
            .OrderBy(p => p.LabName, NaturalComparer.Instance)
            .ThenBy(p => p.PcLabel, NaturalComparer.Instance)
            .ToList();

        result.PcsSkippedForMaintenance = pcs.Count(p => p.IsUnderMaintenance);
        var workingPcs = pcs.Where(p => !p.IsUnderMaintenance).ToList();

        var seats = new List<Seat>();
        foreach (var slot in slots)
        {
            foreach (var pc in workingPcs)
            {
                bool bookedElsewhere = req.OtherBookings.Any(b =>
                    b.PcId == pc.PcId && slot.Overlaps(b.SlotDate, b.StartTime, b.EndTime));

                if (bookedElsewhere) result.SeatsBlockedByOtherDrives++;
                else seats.Add(new Seat(slot, pc));
            }
        }
        result.TotalSeats = seats.Count;

        // ---- 2. Put students in the chosen order --------------------------------------
        var students = OrderStudents(req.Students, req.Order, req.Seed);

        // Other-drive commitments per student, for the student-clash rule
        var studentBusy = req.OtherBookings
            .GroupBy(b => b.StudentId)
            .ToDictionary(g => g.Key, g => g.ToList());

        // ---- 3. Greedy assignment -------------------------------------------------------
        var taken = new bool[seats.Count];
        int firstFree = 0;   // every seat before this index is taken

        foreach (var student in students)
        {
            while (firstFree < seats.Count && taken[firstFree]) firstFree++;
            if (firstFree >= seats.Count)
            {
                result.Unallocated.Add(new UnallocatedStudent
                {
                    Student = student,
                    Reason = "No free seat left - add a time slot or another lab"
                });
                continue;
            }

            studentBusy.TryGetValue(student.StudentId, out var busy);
            int chosen = -1;
            for (int i = firstFree; i < seats.Count; i++)
            {
                if (taken[i]) continue;
                var slot = seats[i].Slot;
                bool clash = busy != null && busy.Any(b => slot.Overlaps(b.SlotDate, b.StartTime, b.EndTime));
                if (!clash) { chosen = i; break; }
            }

            if (chosen < 0)
            {
                result.Unallocated.Add(new UnallocatedStudent
                {
                    Student = student,
                    Reason = "Has another drive at the same time as every remaining free seat"
                });
                continue;
            }

            taken[chosen] = true;
            result.Allocations.Add(new Allocation
            {
                DriveId = req.DriveId,
                StudentId = student.StudentId,
                SlotId = seats[chosen].Slot.SlotId,
                PcId = seats[chosen].Pc.PcId
            });
        }

        return result;
    }

    public static List<Student> OrderStudents(IEnumerable<Student> input, SeatingOrder order, int? seed)
    {
        // De-duplicate by StudentId so one student can never get two seats
        var students = input.GroupBy(s => s.StudentId).Select(g => g.First()).ToList();
        var rng = seed.HasValue ? new Random(seed.Value) : new Random();

        switch (order)
        {
            case SeatingOrder.RollNumber:
                return students.OrderBy(s => s.RollNo, NaturalComparer.Instance).ToList();

            case SeatingOrder.MixBranches:
            {
                // Shuffle inside each branch, then deal one student from each branch in turn
                // (largest branch first), so neighbours usually come from different branches.
                var queues = students
                    .GroupBy(s => BranchNormalizer.Normalize(s.Branch))
                    .Select(g => new Queue<Student>(Shuffle(g.ToList(), rng)))
                    .OrderByDescending(q => q.Count)
                    .ToList();

                var mixed = new List<Student>(students.Count);
                while (queues.Any(q => q.Count > 0))
                    foreach (var q in queues)
                        if (q.Count > 0) mixed.Add(q.Dequeue());
                return mixed;
            }

            default:
                return Shuffle(students, rng);
        }
    }

    /// <summary>Fisher-Yates shuffle (returns a new list).</summary>
    private static List<T> Shuffle<T>(List<T> items, Random rng)
    {
        var list = new List<T>(items);
        for (int i = list.Count - 1; i > 0; i--)
        {
            int j = rng.Next(i + 1);
            (list[i], list[j]) = (list[j], list[i]);
        }
        return list;
    }
}
