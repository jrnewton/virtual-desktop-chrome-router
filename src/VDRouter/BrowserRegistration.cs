using Microsoft.Win32;

namespace VDRouter;

internal static class BrowserRegistration
{
    private const string AppId = "VDRouter";
    private const string AppName = "Virtual Desktop Chrome Router";
    private const string AppDescription = "Routes URLs to Chrome on the current virtual desktop";

    public static void Register(string exePath)
    {
        // Register under HKCU\Software\Clients\StartMenuInternet
        using var clientKey = Registry.CurrentUser.CreateSubKey($@"Software\Clients\StartMenuInternet\{AppId}");
        clientKey?.SetValue(null, AppName);

        using var capsKey = clientKey?.CreateSubKey("Capabilities");
        capsKey?.SetValue("ApplicationName", AppName);
        capsKey?.SetValue("ApplicationDescription", AppDescription);
        capsKey?.SetValue("ApplicationIcon", $"\"{exePath}\",0");

        using var urlAssoc = capsKey?.CreateSubKey("URLAssociations");
        urlAssoc?.SetValue("http", $"{AppId}URL");
        urlAssoc?.SetValue("https", $"{AppId}URL");

        using var fileAssoc = capsKey?.CreateSubKey("FileAssociations");
        fileAssoc?.SetValue(".htm", $"{AppId}HTML");
        fileAssoc?.SetValue(".html", $"{AppId}HTML");

        // Register the app in RegisteredApplications
        using var regApps = Registry.CurrentUser.CreateSubKey(@"Software\RegisteredApplications");
        regApps?.SetValue(AppId, $@"Software\Clients\StartMenuInternet\{AppId}\Capabilities");

        // Register URL handler for http/https
        RegisterUrlProtocol("http", exePath);
        RegisterUrlProtocol("https", exePath);

        // Register HTML file handler
        RegisterHtmlHandler(exePath);

        // Register the ProgID for URL handling
        RegisterProgId($"{AppId}URL", "VDRouter URL", exePath);
        RegisterProgId($"{AppId}HTML", "VDRouter HTML Document", exePath);

        // Shell\Open\Command for the client entry
        using var shellKey = clientKey?.CreateSubKey(@"shell\open\command");
        shellKey?.SetValue(null, $"\"{exePath}\" \"%1\"");

        // DefaultIcon
        using var iconKey = clientKey?.CreateSubKey("DefaultIcon");
        iconKey?.SetValue(null, $"\"{exePath}\",0");
    }

    public static void Unregister()
    {
        try
        {
            Registry.CurrentUser.DeleteSubKeyTree($@"Software\Clients\StartMenuInternet\{AppId}", false);

            using var regApps = Registry.CurrentUser.OpenSubKey(@"Software\RegisteredApplications", true);
            regApps?.DeleteValue(AppId, false);

            Registry.CurrentUser.DeleteSubKeyTree($@"Software\Classes\{AppId}URL", false);
            Registry.CurrentUser.DeleteSubKeyTree($@"Software\Classes\{AppId}HTML", false);
        }
        catch { }
    }

    public static bool IsRegistered()
    {
        try
        {
            using var key = Registry.CurrentUser.OpenSubKey($@"Software\Clients\StartMenuInternet\{AppId}");
            return key != null;
        }
        catch
        {
            return false;
        }
    }

    public static bool IsDefaultBrowser()
    {
        try
        {
            using var key = Registry.CurrentUser.OpenSubKey(
                @"Software\Microsoft\Windows\Shell\Associations\UrlAssociations\https\UserChoice");
            var progId = key?.GetValue("ProgId") as string;
            return progId != null && progId.StartsWith(AppId, StringComparison.OrdinalIgnoreCase);
        }
        catch
        {
            return false;
        }
    }

    public static void OpenDefaultBrowserSettings()
    {
        System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo
        {
            FileName = "ms-settings:defaultapps",
            UseShellExecute = true,
        });
    }

    private static void RegisterUrlProtocol(string protocol, string exePath)
    {
        using var key = Registry.CurrentUser.CreateSubKey($@"Software\Classes\{AppId}URL");
        key?.SetValue(null, $"VDRouter {protocol.ToUpper()} Protocol");
        key?.SetValue("URL Protocol", "");

        using var iconKey = key?.CreateSubKey("DefaultIcon");
        iconKey?.SetValue(null, $"\"{exePath}\",0");

        using var cmdKey = key?.CreateSubKey(@"shell\open\command");
        cmdKey?.SetValue(null, $"\"{exePath}\" \"%1\"");
    }

    private static void RegisterHtmlHandler(string exePath)
    {
        using var key = Registry.CurrentUser.CreateSubKey($@"Software\Classes\{AppId}HTML");
        key?.SetValue(null, "VDRouter HTML Document");

        using var iconKey = key?.CreateSubKey("DefaultIcon");
        iconKey?.SetValue(null, $"\"{exePath}\",0");

        using var cmdKey = key?.CreateSubKey(@"shell\open\command");
        cmdKey?.SetValue(null, $"\"{exePath}\" \"%1\"");
    }

    private static void RegisterProgId(string progId, string description, string exePath)
    {
        using var key = Registry.CurrentUser.CreateSubKey($@"Software\Classes\{progId}");
        key?.SetValue(null, description);

        using var cmdKey = key?.CreateSubKey(@"shell\open\command");
        cmdKey?.SetValue(null, $"\"{exePath}\" \"%1\"");

        using var iconKey = key?.CreateSubKey("DefaultIcon");
        iconKey?.SetValue(null, $"\"{exePath}\",0");
    }
}
