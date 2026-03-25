namespace VDRouter;

internal static class UrlHandler
{
    public static void HandleUrl(string url)
    {
        using var vdHelper = new VirtualDesktopHelper();
        ChromeLauncher.OpenUrlInChrome(url, vdHelper);
    }
}
