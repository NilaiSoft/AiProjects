using System;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Security;
using System.Text;
using System.Threading.Tasks;

namespace AiProjects
{
    /// <summary>
    /// Puts an alarm into Windows itself: a task of the Windows Task Scheduler (folder "AiProjects") that
    /// runs at the alarm time and shows a message with a sound. It works even when this program is closed,
    /// wakes the computer from sleep, and runs late (when the computer is back) if it was off.
    /// It uses only schtasks.exe and PowerShell, which are part of Windows; no administrator rights are needed
    /// (the task runs for the current user, while the user is logged on). You can see and delete the tasks in
    /// "Task Scheduler" (taskschd.msc) under "Task Scheduler Library \ AiProjects".
    /// </summary>
    public static class WindowsAlarmScheduler
    {
        private const string Folder = "AiProjects";

        public static bool Enabled
        {
            get
            {
                return Environment.OSVersion.Platform == PlatformID.Win32NT &&
                       LlmSettings.GetGeneralSetting("WindowsAlarm", "1") != "0";
            }
        }

        public static string TaskName(long id)
        {
            return Folder + "\\Alarm_" + id.ToString(CultureInfo.InvariantCulture);
        }

        /// <summary>Creates (or replaces) the task of an alarm.</summary>
        public static bool Register(long id, DateTime due, string message, out string error)
        {
            error = null;

            if (due <= DateTime.Now.AddSeconds(10))
            {
                error = "زمان آلارم گذشته است.";
                return false;
            }

            string xmlPath = Path.Combine(Path.GetTempPath(),
                "AiProjectsAlarm_" + id.ToString(CultureInfo.InvariantCulture) + "_" + Guid.NewGuid().ToString("N") + ".xml");

            try
            {
                // UTF-16 with a byte-order mark: the format Task Scheduler expects.
                File.WriteAllText(xmlPath, BuildXml(due, message), Encoding.Unicode);

                string output;

                bool ok = Run("/Create /TN \"" + TaskName(id) + "\" /XML \"" + xmlPath + "\" /F", out output);

                if (!ok) error = Shorten(output);

                return ok;
            }
            catch (Exception ex)
            {
                error = ex.Message;
                return false;
            }
            finally
            {
                try { File.Delete(xmlPath); } catch (Exception) { }
            }
        }

        /// <summary>Removes the task of an alarm (nothing happens if there is none).</summary>
        public static bool Unregister(long id)
        {
            try
            {
                string output;

                return Run("/Delete /TN \"" + TaskName(id) + "\" /F", out output);
            }
            catch (Exception)
            {
                return false;
            }
        }

        private static string BuildXml(DateTime due, string message)
        {
            const string timeFormat = "yyyy-MM-dd'T'HH:mm:ss";

            string start = due.ToString(timeFormat, CultureInfo.InvariantCulture);
            string end = due.AddDays(1).ToString(timeFormat, CultureInfo.InvariantCulture);

            string text = Clean(message);

            var sb = new StringBuilder();

            sb.AppendLine("<?xml version=\"1.0\" encoding=\"UTF-16\"?>");
            sb.AppendLine("<Task version=\"1.2\" xmlns=\"http://schemas.microsoft.com/windows/2004/02/mit/task\">");
            sb.AppendLine("  <RegistrationInfo><Description>" + SecurityElement.Escape("AiProjects alarm: " + text) + "</Description></RegistrationInfo>");
            sb.AppendLine("  <Triggers><TimeTrigger>");
            sb.AppendLine("    <StartBoundary>" + start + "</StartBoundary>");
            sb.AppendLine("    <EndBoundary>" + end + "</EndBoundary>");
            sb.AppendLine("    <Enabled>true</Enabled>");
            sb.AppendLine("  </TimeTrigger></Triggers>");
            sb.AppendLine("  <Principals><Principal id=\"Author\"><LogonType>InteractiveToken</LogonType><RunLevel>LeastPrivilege</RunLevel></Principal></Principals>");
            sb.AppendLine("  <Settings>");
            sb.AppendLine("    <MultipleInstancesPolicy>Parallel</MultipleInstancesPolicy>");
            sb.AppendLine("    <DisallowStartIfOnBatteries>false</DisallowStartIfOnBatteries>");
            sb.AppendLine("    <StopIfGoingOnBatteries>false</StopIfGoingOnBatteries>");
            sb.AppendLine("    <AllowHardTerminate>true</AllowHardTerminate>");
            sb.AppendLine("    <StartWhenAvailable>true</StartWhenAvailable>");
            sb.AppendLine("    <RunOnlyIfNetworkAvailable>false</RunOnlyIfNetworkAvailable>");
            sb.AppendLine("    <AllowStartOnDemand>true</AllowStartOnDemand>");
            sb.AppendLine("    <Enabled>true</Enabled>");
            sb.AppendLine("    <Hidden>false</Hidden>");
            sb.AppendLine("    <WakeToRun>true</WakeToRun>");
            sb.AppendLine("    <ExecutionTimeLimit>PT30M</ExecutionTimeLimit>");
            sb.AppendLine("    <DeleteExpiredTaskAfter>P1D</DeleteExpiredTaskAfter>");
            sb.AppendLine("  </Settings>");
            sb.AppendLine("  <Actions Context=\"Author\"><Exec>");
            sb.AppendLine("    <Command>powershell.exe</Command>");
            sb.AppendLine("    <Arguments>-NoProfile -ExecutionPolicy Bypass -WindowStyle Hidden -EncodedCommand " + EncodedScript(due, text) + "</Arguments>");
            sb.AppendLine("  </Exec></Actions>");
            sb.AppendLine("</Task>");

            return sb.ToString();
        }

        /// <summary>
        /// The PowerShell that rings: a looping alarm sound and a message box on top of all windows.
        /// The text is placed inside single quotes with the quote doubled, and the whole script is sent as
        /// -EncodedCommand, so no character of the alarm title can change the command.
        /// </summary>
        private static string EncodedScript(DateTime due, string text)
        {
            string body = text.Replace("'", "''");
            string time = due.ToString("HH:mm", CultureInfo.InvariantCulture);

            string script =
                "$ErrorActionPreference = 'SilentlyContinue'\r\n" +
                "$player = $null\r\n" +
                "$wav = Join-Path $env:windir 'Media\\Alarm01.wav'\r\n" +
                "if (Test-Path $wav) { $player = New-Object System.Media.SoundPlayer $wav; $player.PlayLooping() } else { [System.Media.SystemSounds]::Exclamation.Play() }\r\n" +
                "Add-Type -AssemblyName PresentationFramework\r\n" +
                "$owner = New-Object System.Windows.Window\r\n" +
                "$owner.Topmost = $true; $owner.WindowStyle = 'None'; $owner.ShowInTaskbar = $false; $owner.Width = 0; $owner.Height = 0\r\n" +
                "$owner.Show()\r\n" +
                "$options = [System.Windows.MessageBoxOptions]'RightAlign,RtlReading'\r\n" +
                "[void][System.Windows.MessageBox]::Show($owner, '" + body + "' + \"`r`n`r`n\" + 'ساعت " + time + "', '⏰ آلارم', 'OK', 'Information', 'OK', $options)\r\n" +
                "if ($player) { $player.Stop() }\r\n" +
                "$owner.Close()\r\n";

            return Convert.ToBase64String(Encoding.Unicode.GetBytes(script));
        }

        /// <summary>One line, no control characters, at most 200 characters.</summary>
        private static string Clean(string message)
        {
            var sb = new StringBuilder();

            foreach (char c in message ?? string.Empty)
                sb.Append(char.IsControl(c) ? ' ' : c);

            string text = sb.ToString().Trim();

            if (text.Length == 0) text = "آلارم";

            return text.Length > 200 ? text.Substring(0, 200) : text;
        }

        private static bool Run(string arguments, out string output)
        {
            var info = new ProcessStartInfo("schtasks.exe", arguments)
            {
                UseShellExecute = false,
                CreateNoWindow = true,
                RedirectStandardOutput = true,
                RedirectStandardError = true
            };

            using (Process process = Process.Start(info))
            {
                Task<string> standard = process.StandardOutput.ReadToEndAsync();
                Task<string> errors = process.StandardError.ReadToEndAsync();

                if (!process.WaitForExit(15000))
                {
                    try { process.Kill(); } catch (Exception) { }

                    output = "schtasks پاسخ نداد.";
                    return false;
                }

                output = (standard.Result + " " + errors.Result).Trim();

                return process.ExitCode == 0;
            }
        }

        private static string Shorten(string text)
        {
            text = (text ?? string.Empty).Trim();

            return text.Length > 200 ? text.Substring(0, 200) + "…" : text;
        }
    }
}
