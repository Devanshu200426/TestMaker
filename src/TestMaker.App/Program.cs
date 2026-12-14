using TestMaker.App.Forms;
using TestMaker.Core.Data;

namespace TestMaker.App;

internal static class Program
{
    [STAThread]
    private static void Main()
    {
        // Applies the high-DPI, visual-style and default-font settings from the .csproj
        ApplicationConfiguration.Initialize();

        // Any unexpected error shows a readable message instead of closing the app
        Application.SetUnhandledExceptionMode(UnhandledExceptionMode.CatchException);
        Application.ThreadException += (_, e) =>
            MessageBox.Show(Db.Explain(e.Exception), "Test Maker - unexpected error", MessageBoxButtons.OK, MessageBoxIcon.Error);

        AppServices.LoadSettings();

        using var login = new LoginForm();
        if (login.ShowDialog() != DialogResult.OK) return;

        Application.Run(new MainForm(login.Username, login.DisplayName));
    }
}
