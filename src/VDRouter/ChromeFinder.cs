using System.Diagnostics;
using System.Text;
using VDRouter.Interop;

namespace VDRouter;

internal static class ChromeFinder
{
    public static string? FindChromeExePath()
    {
        // Check common Chrome installation paths
        string[] candidates =
        [
            Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ProgramFiles),
                "Google", "Chrome", "Application", "chrome.exe"),
            Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ProgramFilesX86),
                "Google", "Chrome", "Application", "chrome.exe"),
            Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
                "Google", "Chrome", "Application", "chrome.exe"),
        ];

        foreach (var path in candidates)
        {
            if (File.Exists(path)) return path;
        }

        // Try registry
        try
        {
            using var key = Microsoft.Win32.Registry.LocalMachine.OpenSubKey(
                @"SOFTWARE\Microsoft\Windows\CurrentVersion\App Paths\chrome.exe");
            var val = key?.GetValue(null) as string;
            if (!string.IsNullOrEmpty(val) && File.Exists(val)) return val;
        }
        catch { }

        return null;
    }

    /// <summary>
    /// Find Chrome windows on the current virtual desktop, ordered by Z-order (topmost first).
    /// </summary>
    public static List<IntPtr> FindChromeWindowsOnCurrentDesktop(VirtualDesktopHelper vdHelper)
    {
        var chromeWindows = new List<IntPtr>();
        var chromeProcessIds = new HashSet<uint>();

        // Get all Chrome process IDs
        foreach (var proc in Process.GetProcessesByName("chrome"))
        {
            chromeProcessIds.Add((uint)proc.Id);
            proc.Dispose();
        }

        if (chromeProcessIds.Count == 0)
            return chromeWindows;

        NativeMethods.EnumWindows((hWnd, _) =>
        {
            if (!NativeMethods.IsWindowVisible(hWnd))
                return true;

            NativeMethods.GetWindowThreadProcessId(hWnd, out uint pid);
            if (!chromeProcessIds.Contains(pid))
                return true;

            // Check if it's a real Chrome window (has a title)
            int titleLen = NativeMethods.GetWindowTextLength(hWnd);
            if (titleLen == 0)
                return true;

            var sb = new StringBuilder(titleLen + 1);
            NativeMethods.GetWindowText(hWnd, sb, sb.Capacity);
            string title = sb.ToString();

            // Skip Chrome background/utility windows
            if (string.IsNullOrWhiteSpace(title))
                return true;

            // Check if on current virtual desktop
            if (vdHelper.IsWindowOnCurrentDesktop(hWnd))
            {
                chromeWindows.Add(hWnd);
            }

            return true;
        }, IntPtr.Zero);

        return chromeWindows;
    }
}
