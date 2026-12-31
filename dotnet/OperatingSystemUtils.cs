namespace LancachePrefill.Common
{
    public static class OperatingSystemUtils
    {
        /// <summary>
        /// Detects if the user has double-clicked the prefill .exe from Windows explorer,  and launches a new
        /// Powershell session with the executable name prefilled.  So that all they need to do is hit enter.
        /// Since this is a command line app it will give them the correct way of running it,
        /// rather than it silently closing with no output or feedback.
        ///
        /// Only checks on Windows, ignores other operating systems.
        /// </summary>
        public static void DetectDoubleClickOnWindows()
        {
#if OS_WINDOWS
            var currentProcess = Process.GetCurrentProcess();
            var parentProcess = ParentProcessUtilities.GetParentProcess(currentProcess.Id);

            if (parentProcess.ProcessName != "explorer")
            {
                return;
            }

            var startInfo = new ProcessStartInfo
            {
                FileName = "wt.exe",
                UseShellExecute = true,
                WorkingDirectory = Directory.GetCurrentDirectory(),
                ArgumentList =
                {
                    "powershell.exe",
                    "-NoExit",
                    "-Command"
                }
            };

            var command = $".\\{Path.GetFileName(Environment.ProcessPath)}";
            // This will register an event with Powershell that will only trigger when Powershell registers as idle,  which in
            // our case is when it has finished launching.
            // Once launched it will then enter .\Prefill.exe so that all the user needs to do is just press enter to run the application.
            string script = "$null = Register-EngineEvent -SourceIdentifier PowerShell.OnIdle -MaxTriggerCount 1 -Action " +
                            "{ [Microsoft.PowerShell.PSConsoleReadLine]::Insert('" + command + "') }";
            startInfo.ArgumentList.Add(script);

            Process.Start(startInfo);
#endif
        }
    }
}