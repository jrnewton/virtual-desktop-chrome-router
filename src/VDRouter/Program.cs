namespace VDRouter;

static class Program
{
    private static Mutex? _mutex;

    [STAThread]
    static void Main(string[] args)
    {
        // Handle --register flag (used by install script)
        if (args.Length > 0 && args[0] == "--register")
        {
            BrowserRegistration.Register(Application.ExecutablePath);
            return;
        }

        // Handle --unregister flag
        if (args.Length > 0 && args[0] == "--unregister")
        {
            BrowserRegistration.Unregister();
            return;
        }

        // Single instance enforcement
        const string mutexName = "Global\\VDRouter_SingleInstance";
        _mutex = new Mutex(true, mutexName, out bool createdNew);

        // If a URL was passed and another instance is running, handle the URL directly and exit
        if (!createdNew)
        {
            if (args.Length > 0 && IsUrl(args[0]))
            {
                UrlHandler.HandleUrl(args[0]);
            }
            return;
        }

        try
        {
            // If launched with a URL argument, handle it before starting the tray
            if (args.Length > 0 && IsUrl(args[0]))
            {
                UrlHandler.HandleUrl(args[0]);
            }

            ApplicationConfiguration.Initialize();
            Application.Run(new TrayApplicationContext());
        }
        finally
        {
            _mutex?.ReleaseMutex();
            _mutex?.Dispose();
        }
    }

    private static bool IsUrl(string arg)
    {
        return arg.StartsWith("http://", StringComparison.OrdinalIgnoreCase) ||
               arg.StartsWith("https://", StringComparison.OrdinalIgnoreCase) ||
               arg.StartsWith("file://", StringComparison.OrdinalIgnoreCase) ||
               arg.Contains("://");
    }
}
