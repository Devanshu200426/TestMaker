using TestMaker.App.Views;

namespace TestMaker.App.Forms;

/// <summary>Hosts the Settings screen as a dialog, so the database can be configured before anyone signs in.</summary>
[System.ComponentModel.DesignerCategory("")]   // plain code class: open in the code editor, not the designer
public class SettingsDialog : Form
{
    public SettingsDialog()
    {
        Text = "Test Maker - Settings";
        StartPosition = FormStartPosition.CenterParent;
        ClientSize = new Size(900, 700);
        MinimizeBox = false;
        ShowInTaskbar = false;
        BackColor = Color.White;
        Padding = new Padding(20, 12, 20, 12);

        var view = new SettingsView(beforeLogin: true) { Dock = DockStyle.Fill };
        Controls.Add(view);
        view.RefreshData();
    }
}
