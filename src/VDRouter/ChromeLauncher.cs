using System.Diagnostics;
using VDRouter.Interop;

namespace VDRouter;

internal static class ChromeLauncher
{
    public static void OpenUrlInChrome(string url, VirtualDesktopHelper vdHelper)
    {
        string? chromePath = ChromeFinder.FindChromeExePath();

        if (chromePath == null)
        {
            ShowChromeNotFoundError(url);
            return;
        }

        try
        {
            // Find Chrome windows on current desktop
            var chromeWindows = ChromeFinder.FindChromeWindowsOnCurrentDesktop(vdHelper);

            if (chromeWindows.Count > 0)
            {
                // Chrome exists on current desktop — open URL in existing window
                // Use --new-tab to open in the most recently focused Chrome window
                OpenUrlInExistingChrome(chromePath, url, chromeWindows[0]);
            }
            else
            {
                // No Chrome on current desktop — open a new window
                OpenUrlInNewChromeWindow(chromePath, url);
            }
        }
        catch (Exception ex)
        {
            // Fallback: just launch Chrome with the URL
            FallbackLaunch(chromePath, url, ex);
        }
    }

    private static void OpenUrlInExistingChrome(string chromePath, string url, IntPtr hWnd)
    {
        // Launch Chrome with the URL — it will open in an existing instance
        var escapedUrl = EscapeUrl(url);
        Process.Start(new ProcessStartInfo
        {
            FileName = chromePath,
            Arguments = $"--no-default-browser-check --new-tab \"{escapedUrl}\"",
            UseShellExecute = false,
        });

        // Bring the Chrome window to the foreground
        BringWindowToFront(hWnd);
    }

    private static void OpenUrlInNewChromeWindow(string chromePath, string url)
    {
        var escapedUrl = EscapeUrl(url);
        Process.Start(new ProcessStartInfo
        {
            FileName = chromePath,
            Arguments = $"--no-default-browser-check --new-window \"{escapedUrl}\"",
            UseShellExecute = false,
        });
    }

    private static void BringWindowToFront(IntPtr hWnd)
    {
        // Use GetLastActivePopup to find the right window to activate
        IntPtr popup = NativeMethods.GetLastActivePopup(hWnd);
        IntPtr target = popup != IntPtr.Zero ? popup : hWnd;

        if (NativeMethods.IsIconic(target))
        {
            NativeMethods.ShowWindow(target, NativeMethods.SW_RESTORE);
        }

        NativeMethods.SetForegroundWindow(target);
    }

    private static void ShowChromeNotFoundError(string url)
    {
        // Show notification and fall back to shell execute
        try
        {
            Process.Start(new ProcessStartInfo
            {
                FileName = url,
                UseShellExecute = true,
            });
        }
        catch
        {
            MessageBox.Show(
                "Chrome was not found and the URL could not be opened.\n\n" + url,
                "VDRouter",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);
        }
    }

    private static void FallbackLaunch(string chromePath, string url, Exception ex)
    {
        try
        {
            var escapedUrl = EscapeUrl(url);
            Process.Start(new ProcessStartInfo
            {
                FileName = chromePath,
                Arguments = $"--no-default-browser-check \"{escapedUrl}\"",
                UseShellExecute = false,
            });
        }
        catch
        {
            MessageBox.Show(
                $"Failed to open URL: {ex.Message}\n\n{url}",
                "VDRouter",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);
        }
    }

    private static string EscapeUrl(string url)
    {
        // Escape characters that could break command-line argument parsing
        return url.Replace("\"", "%22");
    }
}
