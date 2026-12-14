namespace TestMaker.App.Forms;

/// <summary>Tiny reusable "type a value" dialog. Built in code because it has only three controls.</summary>
[System.ComponentModel.DesignerCategory("")]   // plain code class: open in the code editor, not the designer
public class InputDialog : Form
{
    private readonly TextBox _text;

    private InputDialog(string title, string prompt, string initial, bool password)
    {
        Text = title;
        FormBorderStyle = FormBorderStyle.FixedDialog;
        StartPosition = FormStartPosition.CenterParent;
        MaximizeBox = MinimizeBox = ShowInTaskbar = false;
        ClientSize = new Size(420, 150);
        BackColor = Color.White;
        Padding = new Padding(16);

        var label = new Label { Text = prompt, Dock = DockStyle.Top, Height = 40, AutoEllipsis = true };
        _text = new TextBox { Text = initial, Dock = DockStyle.Top, UseSystemPasswordChar = password };
        var ok = new Button { Text = "OK", DialogResult = DialogResult.OK, Size = new Size(90, 34), Tag = "primary" };
        var cancel = new Button { Text = "Cancel", DialogResult = DialogResult.Cancel, Size = new Size(90, 34) };
        var buttons = new FlowLayoutPanel { Dock = DockStyle.Bottom, FlowDirection = FlowDirection.RightToLeft, Height = 44 };
        buttons.Controls.Add(cancel);
        buttons.Controls.Add(ok);

        Controls.Add(buttons);
        Controls.Add(_text);
        Controls.Add(label);
        AcceptButton = ok;
        CancelButton = cancel;
        Theme.Apply(this);
    }

    /// <summary>Returns the typed text, or null if the user cancelled.</summary>
    public static string? Ask(IWin32Window owner, string title, string prompt, string initial = "", bool password = false)
    {
        using var dlg = new InputDialog(title, prompt, initial, password);
        return dlg.ShowDialog(owner) == DialogResult.OK ? dlg._text.Text : null;
    }
}
