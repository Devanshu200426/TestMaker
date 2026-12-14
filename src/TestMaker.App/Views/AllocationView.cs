using TestMaker.Core.Data;
using TestMaker.Core.Models;
using TestMaker.Core.Services;

namespace TestMaker.App.Views;

/// <summary>
/// One-click seat allocation for a drive:
/// 1) add time slots, 2) tick the labs to use, 3) choose seating order and click Allocate.
/// </summary>
public partial class AllocationView : UserControl, IRefreshable
{
    private readonly HashSet<int> _uncheckedLabIds = new();   // remembers labs the admin un-ticked
    private List<Lab> _labs = new();
    private List<Student> _shortlist = new();
    private List<TimeSlot> _slots = new();
    private bool _loading;

    public AllocationView()
    {
        InitializeComponent();
        Theme.Apply(this);
        cboOrder.Items.AddRange(new object[]
        {
            "Shuffled (recommended) - friends rarely sit together",
            "Roll-number order - easy to check on a list",
            "Mix branches - neighbours from different branches"
        });
        cboOrder.SelectedIndex = 0;
        dtpSlotDate.Value = DateTime.Today.AddDays(1);
        dtpStart.Value = DateTime.Today.AddHours(10);
        dtpEnd.Value = DateTime.Today.AddHours(11);
        gridPlan.AutoGenerateColumns = false;
    }

    private Drive? SelectedDrive => cboDrive.SelectedItem as Drive;

    public void RefreshData()
    {
        _loading = true;
        int? keep = SelectedDrive?.DriveId;
        var drives = DriveRepository.GetAll();
        cboDrive.Items.Clear();
        cboDrive.Items.AddRange(drives.Cast<object>().ToArray());
        var match = drives.FirstOrDefault(d => d.DriveId == keep) ?? drives.FirstOrDefault();
        if (match != null) cboDrive.SelectedItem = match;

        _labs = LabRepository.GetAll(activeOnly: true);
        clbLabs.Items.Clear();
        foreach (var lab in _labs) clbLabs.Items.Add(lab, !_uncheckedLabIds.Contains(lab.LabId));
        _loading = false;

        lblNoDrives.Visible = drives.Count == 0;
        LoadDrive();
    }

    private void cboDrive_SelectedIndexChanged(object? sender, EventArgs e)
    {
        if (!_loading) Ui.Try(FindForm(), LoadDrive);
    }

    private void LoadDrive()
    {
        var d = SelectedDrive;
        btnAddSlot.Enabled = btnRemoveSlot.Enabled = btnAllocate.Enabled = btnClear.Enabled = btnExport.Enabled = d != null;
        if (d == null)
        {
            lstSlots.Items.Clear();
            gridPlan.DataSource = null;
            gridUnallocated.DataSource = null;
            lblCapacity.Text = "";
            return;
        }

        _slots = SlotRepository.GetForDrive(d.DriveId);
        lstSlots.Items.Clear();
        lstSlots.Items.AddRange(_slots.Cast<object>().ToArray());

        _shortlist = DriveRepository.GetShortlist(d.DriveId);
        var plan = AllocationRepository.GetDetails(d.DriveId);
        ShowPlan(plan);

        // Students on the shortlist but without a seat yet
        var seated = plan.Select(p => p.RollNo).ToHashSet(StringComparer.OrdinalIgnoreCase);
        ShowUnallocated(_shortlist.Where(s => !seated.Contains(s.RollNo))
            .Select(s => new UnallocatedStudent { Student = s, Reason = plan.Count == 0 ? "Not allocated yet" : "Added after the last allocation" })
            .ToList());

        lblSummary.ForeColor = Theme.Navy;
        lblSummary.Text = plan.Count == 0
            ? "No seats allocated yet for this drive."
            : $"{plan.Count} seat(s) allocated.";
        UpdateCapacity();
    }

    /// <summary>Shows shortlisted students vs. available seats before allocating.</summary>
    private void UpdateCapacity()
    {
        if (SelectedDrive == null) return;
        int pcs = CheckedLabs().Sum(l => l.AvailablePcs);
        int seats = pcs * _slots.Count;
        lblCapacity.ForeColor = seats >= _shortlist.Count ? Theme.TextMuted : Theme.Danger;
        lblCapacity.Text = $"Shortlisted: {_shortlist.Count}    |    Seats: {_slots.Count} slot(s) x {pcs} working PC(s) = {seats}" +
                           (seats < _shortlist.Count && _shortlist.Count > 0 ? $"    |    short by {_shortlist.Count - seats} - add a slot or a lab" : "");
    }

    private List<Lab> CheckedLabs() => clbLabs.CheckedItems.OfType<Lab>().ToList();

    private void clbLabs_ItemCheck(object? sender, ItemCheckEventArgs e)
    {
        if (_loading) return;
        if (clbLabs.Items[e.Index] is Lab lab)
        {
            if (e.NewValue == CheckState.Checked) _uncheckedLabIds.Remove(lab.LabId);
            else _uncheckedLabIds.Add(lab.LabId);
        }
        BeginInvoke(new Action(UpdateCapacity));   // CheckedItems is updated after this event
    }

    private void btnAddSlot_Click(object? sender, EventArgs e)
    {
        if (SelectedDrive is not Drive d) return;
        string? error = null;
        if (!Ui.Try(FindForm(), () => error = SlotRepository.Add(d.DriveId, dtpSlotDate.Value.Date, dtpStart.Value.TimeOfDay, dtpEnd.Value.TimeOfDay)))
            return;
        if (error != null) { Ui.Warn(FindForm(), error); return; }

        // Suggest the next slot right after this one (same length)
        var length = dtpEnd.Value.TimeOfDay - dtpStart.Value.TimeOfDay;
        dtpStart.Value = dtpSlotDate.Value.Date + dtpEnd.Value.TimeOfDay;
        dtpEnd.Value = dtpStart.Value + length;
        Ui.Try(FindForm(), LoadDrive);
    }

    private void btnRemoveSlot_Click(object? sender, EventArgs e)
    {
        if (lstSlots.SelectedItem is not TimeSlot slot) { Ui.Info(FindForm(), "Select a time slot first."); return; }
        if (!Ui.Confirm(FindForm(), $"Remove the slot {slot.Display}? Students seated in it lose their seats.")) return;
        if (Ui.Try(FindForm(), () => SlotRepository.Delete(slot.SlotId))) Ui.Try(FindForm(), LoadDrive);
    }

    private void btnAllocate_Click(object? sender, EventArgs e)
    {
        if (SelectedDrive is not Drive d) return;
        if (_shortlist.Count == 0) { Ui.Warn(FindForm(), "This drive has no shortlist. Generate it on the Drives & Shortlist screen."); return; }
        if (_slots.Count == 0) { Ui.Warn(FindForm(), "Add at least one time slot first."); return; }
        var labs = CheckedLabs();
        if (labs.Count == 0) { Ui.Warn(FindForm(), "Tick at least one lab."); return; }

        if (gridPlan.Rows.Count > 0 && !Ui.Confirm(FindForm(), "Replace the current seat allocation for this drive?")) return;

        AllocationResult? result = null;
        bool ok = Ui.Try(FindForm(), () =>
        {
            var request = new AllocationRequest
            {
                DriveId = d.DriveId,
                Students = _shortlist,
                Slots = _slots,
                Pcs = LabRepository.GetPcs(labs.Select(l => l.LabId)),
                OtherBookings = AllocationRepository.GetOtherDrivesBookings(d.DriveId),
                Order = (SeatingOrder)cboOrder.SelectedIndex
            };
            result = AllocationEngine.Allocate(request);
            AllocationRepository.SaveForDrive(d.DriveId, result.Allocations);
        });
        if (!ok || result == null) return;

        ShowPlan(AllocationRepository.GetDetails(d.DriveId));
        ShowUnallocated(result.Unallocated);
        Ui.SetStatus(lblSummary, result.Summary, ok: result.Unallocated.Count == 0);
        if (result.Unallocated.Count > 0) tabs.SelectedTab = tabUnallocated;
        else tabs.SelectedTab = tabPlan;
    }

    private void btnClear_Click(object? sender, EventArgs e)
    {
        if (SelectedDrive is not Drive d) return;
        if (!Ui.Confirm(FindForm(), "Remove all seat allocations for this drive?")) return;
        if (Ui.Try(FindForm(), () => AllocationRepository.ClearForDrive(d.DriveId))) Ui.Try(FindForm(), LoadDrive);
    }

    private void ShowPlan(List<AllocationDetail> plan)
    {
        gridPlan.DataSource = plan;
        tabPlan.Text = $"Seating plan ({plan.Count})";
    }

    private void ShowUnallocated(List<UnallocatedStudent> list)
    {
        gridUnallocated.DataSource = list
            .Select(u => new { u.Student.RollNo, Name = u.Student.FullName, u.Student.Branch, u.Reason })
            .ToList();
        tabUnallocated.Text = $"Not allocated ({list.Count})";
    }

    private void btnExport_Click(object? sender, EventArgs e)
    {
        if (SelectedDrive is Drive d) Ui.ExportGrid(FindForm()!, gridPlan, $"Seating plan - {d.CompanyName}", "Seating plan");
    }
}
