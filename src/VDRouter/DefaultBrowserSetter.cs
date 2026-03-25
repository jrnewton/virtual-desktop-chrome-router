using System.Diagnostics;
using System.Runtime.InteropServices;

namespace VDRouter;

internal static class DefaultBrowserSetter
{
    public static bool SetAsDefault()
    {
        // Ensure we're registered first
        BrowserRegistration.Register(System.Windows.Forms.Application.ExecutablePath);

        // Windows 10 1803+ / Windows 11 blocks all programmatic ways to set the default
        // browser via kernel-level registry protection. The only option is to open the
        // Settings page and let the user click once.
        Console.WriteLine("Opening Default Apps settings - please select VDRouter as the default browser.");
        Process.Start(new ProcessStartInfo
        {
            FileName = "ms-settings:defaultapps",
            UseShellExecute = true,
        });

        return true;
    }
}

internal static class NativeShell
{
    [DllImport("shell32.dll")]
    public static extern void SHChangeNotify(int wEventId, int uFlags, IntPtr dwItem1, IntPtr dwItem2);
}
