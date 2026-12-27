using System;
using System.Diagnostics;
using System.IO;
using System.Windows.Forms;

internal static class StrongholdCmdPauseBootstrap
{
    [STAThread]
    private static void Main()
    {
        string folder = AppDomain.CurrentDomain.BaseDirectory;
        string script = Path.Combine(folder, "support", "StartLauncher.ps1");
        string powershell = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.System),
            @"WindowsPowerShell\v1.0\powershell.exe");

        if (!File.Exists(script))
        {
            ShowError("The launcher script is missing. Re-extract the complete StrongholdHD - CmdPause package.");
            return;
        }
        if (!File.Exists(powershell))
        {
            ShowError("Windows PowerShell could not be found on this PC.");
            return;
        }

        try
        {
            ProcessStartInfo start = new ProcessStartInfo();
            start.FileName = powershell;
            start.Arguments = "-NoProfile -ExecutionPolicy Bypass -STA -WindowStyle Hidden -File \"" + script + "\"";
            start.WorkingDirectory = folder;
            start.UseShellExecute = false;
            start.CreateNoWindow = true;
            Process.Start(start);
        }
        catch (Exception ex)
        {
            ShowError("The launcher could not start Windows PowerShell.\r\n\r\n" + ex.Message);
        }
    }

    private static void ShowError(string message)
    {
        MessageBox.Show(message, "StrongholdHD - CmdPause", MessageBoxButtons.OK, MessageBoxIcon.Error);
    }
}
